using System;
using System.Collections.Generic;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using Postive.SimpleSoundAssetManager.Runtime.Persistence;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    /// <summary>Owns voices, channel gains, suppressions, and exclusive tracks. Driven by Tick.</summary>
    public sealed class SoundSystem : IDisposable
    {
        private readonly SoundSystemSettings _settings;
        private readonly ISoundLibrary _library;
        private readonly ISoundSettingsStore _store;
        private readonly Func<AudioSource, bool> _isSourcePlaying;
        private readonly VoicePool _pool;
        private readonly VoiceLimiter _limiter = new VoiceLimiter();
        private readonly SuppressStack<SoundChannel> _suppress = new SuppressStack<SoundChannel>();
        private readonly Dictionary<SoundChannel, ChannelGainState> _gains = new Dictionary<SoundChannel, ChannelGainState>();
        private readonly Dictionary<SoundChannel, float> _appliedDecibels = new Dictionary<SoundChannel, float>();
        private readonly Dictionary<SoundChannel, ExclusiveTrack> _tracks = new Dictionary<SoundChannel, ExclusiveTrack>();
        private readonly Dictionary<int, SoundVoice> _voices = new Dictionary<int, SoundVoice>();
        private readonly List<int> _idBuffer = new List<int>();
        private readonly List<SoundHandle> _tickBuffer = new List<SoundHandle>();
        private readonly List<SoundVoice> _stopBuffer = new List<SoundVoice>();
        private readonly List<SuppressChange<SoundChannel>> _changeBuffer = new List<SuppressChange<SoundChannel>>();
        private float _now;
        private bool _applicationPaused;
        private bool _disposed;

        public SoundSystem(SoundSystemSettings settings, ISoundLibrary library, ISoundSettingsStore store,
            Transform root, Func<AudioSource, bool> isSourcePlaying = null)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _library = library ?? throw new ArgumentNullException(nameof(library));
            _store = store;
            _isSourcePlaying = isSourcePlaying ?? (source => source.isPlaying);
            _pool = new VoicePool(root, settings.PoolPrewarm, settings.PoolMax);
            for (var i = 0; i < settings.Channels.Count; i++) GetGain(settings.Channels[i]);
            GetGain(settings.MasterChannel);
            GetGain(settings.DefaultChannel);
        }

        public SoundChannel MasterChannel => _settings.MasterChannel;
        public int ActiveVoiceCount => _pool.Active.Count;

        /// <summary>Fires once at source start, after the sound's OnPlay effects and any start delay.</summary>
        public event Action<SoundHandle> Played;

        public SoundHandle Play(string key, PlayParams parameters = default) => PlayInternal(key, parameters, 0f);

        public void StopChannel(SoundChannel channel, float fadeOut = 0f)
        {
            if (channel == null) return;
            _stopBuffer.Clear();
            foreach (var voice in _pool.Active)
            {
                if (voice.Channel == channel) _stopBuffer.Add(voice);
            }
            foreach (var voice in _stopBuffer) StopVoice(voice, fadeOut);
        }

        public void StopAll(float fadeOut = 0f)
        {
            _stopBuffer.Clear();
            _stopBuffer.AddRange(_pool.Active);
            foreach (var voice in _stopBuffer) StopVoice(voice, fadeOut);
        }

        public void SetVolume(SoundChannel channel, float volume)
        {
            var state = GetGain(channel);
            if (state == null) return;
            state.SetUserVolume(volume);
            if (ShouldPersist(channel)) _store.SaveVolume(channel.Id, state.UserVolume);
        }

        public float GetVolume(SoundChannel channel) => GetGain(channel)?.UserVolume ?? 1f;

        public void SetMuted(SoundChannel channel, bool muted, float fade = 0f)
        {
            var state = GetGain(channel);
            if (state == null) return;
            state.SetUserMuted(muted, fade);
            if (ShouldPersist(channel)) _store.SaveMuted(channel.Id, muted);
        }

        public bool IsMuted(SoundChannel channel) => GetGain(channel)?.IsMuted ?? false;

        public float GetChannelGain(SoundChannel channel) => GetGain(channel)?.Gain ?? 1f;

        public IDisposable PushSystemMute(SoundChannel channel, float fade = 0f)
        {
            var state = GetGain(channel);
            if (state == null) return null;
            state.PushSystemMute(fade);
            return new ActionDisposable(() => state.PopSystemMute(fade));
        }

        public IDisposable Suppress(SuppressPreset preset)
        {
            if (preset == null) return null;
            var targets = new List<SuppressTarget<SoundChannel>>();
            foreach (var entry in preset.Targets)
            {
                if (entry.Channel != null) targets.Add(new SuppressTarget<SoundChannel>(entry.Channel, entry.TargetGain));
            }
            if (targets.Count == 0) return null;
            _changeBuffer.Clear();
            var fade = new SuppressFade(preset.FadeOut, preset.FadeIn, preset.Curve, preset.CustomCurve);
            var token = _suppress.Push(targets, fade, _changeBuffer);
            ApplySuppressChanges();
            return new ActionDisposable(() =>
            {
                _changeBuffer.Clear();
                if (_suppress.Release(token, _changeBuffer)) ApplySuppressChanges();
            });
        }

        public void Tick(float unscaledDeltaTime, float scaledDeltaTime)
        {
            if (_disposed) return;
            _now += Mathf.Max(0f, unscaledDeltaTime);
            foreach (var state in _gains.Values) state.Tick(unscaledDeltaTime);
            ApplyMixerGains();

            foreach (var track in _tracks.Values)
            {
                _idBuffer.Clear();
                track.Tick(unscaledDeltaTime, scaledDeltaTime, _idBuffer);
                ReleaseIds(_idBuffer);
            }

            _tickBuffer.Clear();
            // A start callback can stop another voice and immediately reuse its pool slot.
            for (var i = 0; i < _pool.Active.Count; i++)
                _tickBuffer.Add(new SoundHandle(this, _pool.Active[i]));
            foreach (var handle in _tickBuffer)
            {
                var voice = handle.Voice;
                if (voice == null) continue;
                var fadeFraction = 1f;
                if (voice.State == VoiceState.Waiting)
                {
                    var delta = voice.DelayUsesScaledTime ? scaledDeltaTime : unscaledDeltaTime;
                    if (voice.AdvanceDelay(delta))
                    {
                        // Only the part of this frame after the delay belongs to the fade.
                        fadeFraction = delta > 0f ? Mathf.Clamp01(-voice.Delay / delta) : 0f;
                        StartSource(handle);
                        if (!handle.IsValid) continue;
                    }
                }
                if (voice.State != VoiceState.Waiting)
                    voice.Fade.Tick(unscaledDeltaTime * fadeFraction, scaledDeltaTime * fadeFraction);
                voice.HandleGain.Tick(unscaledDeltaTime, scaledDeltaTime);
                if (voice.Exclusive && voice.Channel != null && _tracks.TryGetValue(voice.Channel, out var track))
                {
                    voice.TrackGain = track.GetGain(voice.Id);
                    if (track.IsFadingOut(voice.Id)) voice.MarkFadingOut();
                }
                if (voice.State == VoiceState.FadingOut && !voice.Exclusive && !voice.Fade.IsActive)
                {
                    ReleaseVoice(voice);
                    continue;
                }
                if (voice.State == VoiceState.Playing && !_applicationPaused && !AudioListener.pause &&
                    !_isSourcePlaying(voice.Source))
                {
                    ReleaseVoice(voice);
                    continue;
                }
                UpdateVoiceGain(voice);
            }
        }

        public void LateTick()
        {
            foreach (var voice in _pool.Active) voice.UpdateFollow();
        }

        public void SetApplicationPaused(bool paused)
        {
            _applicationPaused = paused;
            if (paused) Flush();
        }

        public void Flush() => _store?.Flush();

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Flush();
            Played = null;
            StopAll();
            _pool.Dispose();
            _voices.Clear();
            _tracks.Clear();
        }

        internal void StopVoice(SoundVoice voice, float fadeOut)
        {
            if (voice.State == VoiceState.Idle) return;
            if (voice.State == VoiceState.Waiting || fadeOut <= 0f)
            {
                ReleaseVoice(voice);
                return;
            }
            if (voice.Exclusive && voice.Channel != null && _tracks.TryGetValue(voice.Channel, out var track))
            {
                track.FadeOutVoice(voice.Id, fadeOut, FadeCurveType.EqualPower);
                voice.MarkFadingOut();
                return;
            }
            voice.Fade = FadeTween.Start(voice.Fade.Value, 0f, fadeOut, FadeCurveType.Linear);
            voice.MarkFadingOut();
        }

        internal void SetVoiceVolume(SoundVoice voice, float volume, float fade)
        {
            voice.HandleGain = FadeTween.Start(voice.HandleGain.Value, Mathf.Clamp01(volume), fade, FadeCurveType.Linear);
            UpdateVoiceGain(voice);
        }

        internal SoundHandle CrossFade(SoundVoice from, string key, CrossFadeOptions? options)
        {
            if (from.Exclusive) return PlayInternal(key, new PlayParams { CrossFade = options }, 0f);

            var resolved = options ?? CrossFadeOptions.Default;
            var duration = Mathf.Max(0f, resolved.Duration);
            var extraDelay = resolved.Mode == CrossFadeMode.OutThenIn ? duration + Mathf.Max(0f, resolved.Gap) : 0f;
            var generation = from.Generation;
            var parameters = new PlayParams { Position = from.Source.transform.position, Follow = from.Follow };
            FadeTween? fadeIn = duration > 0f
                ? FadeTween.Start(0f, 1f, duration, resolved.Curve, resolved.CustomCurve, resolved.UseScaledTime)
                : (FadeTween?)null;
            var handle = PlayInternal(key, parameters, extraDelay, fadeIn);
            if (!handle.IsValid) return handle;
            var fromAlive = from.Generation == generation && from.State != VoiceState.Idle;

            if (duration <= 0f)
            {
                if (fromAlive) StopVoice(from, 0f);
                return handle;
            }
            if (fromAlive)
            {
                from.Fade = FadeTween.Start(from.Fade.Value, 0f, duration, resolved.Curve, resolved.CustomCurve, resolved.UseScaledTime);
                from.MarkFadingOut();
            }
            return handle;
        }

        private SoundHandle PlayInternal(string key, PlayParams parameters, float extraDelay, FadeTween? fadeIn = null)
        {
            if (_disposed) return SoundHandle.None;
            var data = _library.Find(key);
            if (data == null) return SoundHandle.None;
            var clip = data.Clip;
            if (clip == null) return SoundHandle.None;

            var channel = data.Channel != null ? data.Channel : _settings.DefaultChannel;
            var exclusive = channel != null && channel.Exclusive;
            var options = ResolveCrossFade(data, channel, parameters.CrossFade);
            ExclusiveTrack track = null;
            if (exclusive)
            {
                track = GetTrack(channel);
                if (!track.ShouldStart(key, options) && _voices.TryGetValue(track.Current.VoiceId, out var current))
                    return new SoundHandle(this, current);
            }
            else if (_limiter.IsCoolingDown(key, data.Cooldown, _now))
            {
                return SoundHandle.None;
            }

            var voice = RentVoice();
            if (voice == null) return SoundHandle.None;

            var start = new VoiceStartParams { Clip = clip, Pitch = data.BasePitch, Volume = data.BaseVolume };
            try
            {
                voice.PrepareEffects(data.Effects, ref start);
                if (start.Clip == null)
                {
                    _pool.Return(voice);
                    return SoundHandle.None;
                }
                ConfigureSource(voice.Source, data, start, channel, parameters);
                voice.ApplyEffects();
            }
            catch
            {
                _pool.Return(voice);
                throw;
            }

            var volumeScale = Mathf.Max(0f, parameters.VolumeScale ?? 1f);
            voice.Begin(key, data, channel, exclusive, Mathf.Clamp01(start.Volume) * volumeScale, _now, parameters.Follow);
            _voices[voice.Id] = voice;

            var delay = Mathf.Max(0f, start.Delay) + Mathf.Max(0f, extraDelay);
            if (exclusive)
            {
                if (options.StartTime == CrossFadeStart.SyncPosition && track.Current != null &&
                    _voices.TryGetValue(track.Current.VoiceId, out var previous) && previous.Source.clip != null)
                {
                    start.StartTime = ExclusiveTrack.SyncedStartTime(previous.Source.time, start.Clip.length);
                }
                _idBuffer.Clear();
                delay += track.Start(voice.Id, key, options, _idBuffer);
                ReleaseIds(_idBuffer);
                voice.TrackGain = track.GetGain(voice.Id);
            }
            else
            {
                var max = data.MaxInstances > 0 ? data.MaxInstances : channel != null ? channel.DefaultMaxInstances : 0;
                var victim = _limiter.Register(key, voice.Id, max, _now);
                if (victim >= 0 && _voices.TryGetValue(victim, out var victimVoice)) ReleaseVoice(victimVoice);
            }

            if (fadeIn.HasValue) voice.Fade = fadeIn.Value;
            else if (start.FadeIn > 0f) voice.Fade = FadeTween.Start(0f, 1f, start.FadeIn, start.FadeInCurve);
            voice.Schedule(delay, start.StartTime, fadeIn?.UseScaledTime ?? (exclusive && options.UseScaledTime));
            voice.OnPlay = parameters.OnPlay;
            var handle = new SoundHandle(this, voice);
            if (delay <= 0f) StartSource(handle);
            else UpdateVoiceGain(voice);
            return handle;
        }

        private SoundVoice RentVoice()
        {
            var voice = _pool.Rent();
            if (voice != null) return voice;
            var victim = _pool.FindOldestStealable();
            if (victim == null) return null;
            ReleaseVoice(victim);
            return _pool.Rent();
        }

        private static void ConfigureSource(AudioSource source, SoundData data, in VoiceStartParams start, SoundChannel channel,
            PlayParams parameters)
        {
            source.clip = start.Clip;
            source.pitch = Mathf.Clamp(start.Pitch, -3f, 3f);
            source.loop = data.Loop;
            source.outputAudioMixerGroup = data.Mixer != null ? data.Mixer : channel != null ? channel.MixerGroup : null;
            source.spatialBlend = data.SpacialBlend;
            if (data.SpacialBlend > 0f)
            {
                var spatial = data.SpatialSetting;
                source.minDistance = spatial.MinDistance;
                source.maxDistance = spatial.MaxDistance;
                source.dopplerLevel = spatial.DopplerLevel;
                source.rolloffMode = AudioRolloffMode.Custom;
                source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, spatial.VolumeRolloff);
                source.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix, spatial.ReverbZoneMix);
                source.SetCustomCurve(AudioSourceCurveType.SpatialBlend, spatial.SpatialBlend);
                source.SetCustomCurve(AudioSourceCurveType.Spread, spatial.Spread);
            }
            source.transform.position = parameters.Follow != null
                ? parameters.Follow.position
                : parameters.Position ?? Vector3.zero;
            source.gameObject.name = $"Audio Clip : {data.Name}";
        }

        private void StartSource(SoundHandle handle)
        {
            var voice = handle.Voice;
            var source = voice.Source;
            if (voice.PendingStartTime > 0f && source.clip != null)
                source.time = Mathf.Min(voice.PendingStartTime, Mathf.Max(0f, source.clip.length - 0.01f));
            UpdateVoiceGain(voice);
            source.Play();
            voice.MarkPlaying();
            var onPlay = voice.OnPlay;
            voice.OnPlay = null;
            for (var i = 0; handle.IsValid && i < voice.ActiveEffects.Count; i++)
            {
                try { voice.ActiveEffects[i].OnPlay(handle); }
                catch (Exception exception) { Debug.LogException(exception); }
            }
            if (!handle.IsValid) return;
            try { onPlay?.Invoke(handle); }
            catch (Exception exception) { Debug.LogException(exception); }
            if (!handle.IsValid) return;
            try { Played?.Invoke(handle); }
            catch (Exception exception) { Debug.LogException(exception); }
        }

        private CrossFadeOptions ResolveCrossFade(SoundData data, SoundChannel channel, CrossFadeOptions? explicitOptions)
        {
            if (explicitOptions.HasValue) return explicitOptions.Value;
            if (data.TryGetCrossFadeOverride(out var options)) return options;
            return channel != null ? channel.DefaultCrossFade : CrossFadeOptions.Default;
        }

        private ExclusiveTrack GetTrack(SoundChannel channel)
        {
            if (_tracks.TryGetValue(channel, out var track)) return track;
            track = new ExclusiveTrack();
            _tracks[channel] = track;
            return track;
        }

        private ChannelGainState GetGain(SoundChannel channel)
        {
            if (channel == null) return null;
            if (_gains.TryGetValue(channel, out var state)) return state;
            state = new ChannelGainState();
            _gains[channel] = state;
            if (ShouldPersist(channel))
            {
                if (_store.TryLoadVolume(channel.Id, out var volume)) state.SetUserVolume(volume > 1f ? 1f : volume);
                if (_store.TryLoadMuted(channel.Id, out var muted)) state.SetUserMuted(muted, 0f);
            }
            return state;
        }

        private bool ShouldPersist(SoundChannel channel)
        {
            return _settings.PersistSettings && _store != null && channel != null && !string.IsNullOrEmpty(channel.Id);
        }

        private bool RoutesThroughMixer(SoundChannel channel)
        {
            return _settings.Mixer != null && !string.IsNullOrEmpty(channel.VolumeParameter);
        }

        private float NonMixerGain(SoundChannel channel)
        {
            if (channel == null) return 1f;
            var state = GetGain(channel);
            return RoutesThroughMixer(channel) ? 1f : state.Gain;
        }

        private void UpdateVoiceGain(SoundVoice voice)
        {
            var external = NonMixerGain(voice.Channel);
            var master = _settings.MasterChannel;
            if (master != null && voice.Channel != master) external *= NonMixerGain(master);
            voice.ExternalGain = external;
            voice.ApplyVolume();
        }

        private void ApplyMixerGains()
        {
            if (_settings.Mixer == null) return;
            foreach (var pair in _gains)
            {
                if (!RoutesThroughMixer(pair.Key)) continue;
                var decibels = ChannelGainState.ToDecibels(pair.Value.Gain);
                if (_appliedDecibels.TryGetValue(pair.Key, out var last) && Mathf.Approximately(last, decibels)) continue;
                if (_settings.Mixer.SetFloat(pair.Key.VolumeParameter, decibels)) _appliedDecibels[pair.Key] = decibels;
            }
        }

        private void ApplySuppressChanges()
        {
            foreach (var change in _changeBuffer)
            {
                GetGain(change.Channel)?.SetSuppressTarget(change.Target, change.Duration, change.Curve, change.CustomCurve);
            }
        }

        private void ReleaseIds(List<int> ids)
        {
            for (var i = 0; i < ids.Count; i++)
            {
                if (_voices.TryGetValue(ids[i], out var voice)) ReleaseVoice(voice);
            }
        }

        private void ReleaseVoice(SoundVoice voice)
        {
            if (voice.State == VoiceState.Idle) return;
            _voices.Remove(voice.Id);
            if (voice.Exclusive)
            {
                if (voice.Channel != null && _tracks.TryGetValue(voice.Channel, out var track)) track.Remove(voice.Id);
            }
            else if (voice.Key != null)
            {
                _limiter.Unregister(voice.Key, voice.Id);
            }
            _pool.Return(voice);
        }
    }
}

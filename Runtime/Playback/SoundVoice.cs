using System.Collections.Generic;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    public enum VoiceState
    {
        Idle = 0,
        Waiting = 1,
        Playing = 2,
        FadingOut = 3
    }

    /// <summary>One pooled AudioSource and its playback state. Never parented outside the pool root.</summary>
    public sealed class SoundVoice
    {
        private static int _nextId = 1;
        private Transform _follow;
        private bool _hasFollow;
        // Keep the effect references used by this play, even if the asset is edited during a delay.
        internal readonly List<SoundEffect> ActiveEffects = new List<SoundEffect>();
        internal System.Action<SoundHandle> OnPlay;
        private int _appliedEffects;

        public FadeTween Fade;
        public FadeTween HandleGain;
        public float TrackGain;
        public float ExternalGain;

        public SoundVoice(Transform root)
        {
            Id = _nextId++;
            var go = new GameObject("Voice");
            go.transform.SetParent(root, false);
            Source = go.AddComponent<AudioSource>();
            Source.playOnAwake = false;
            go.SetActive(false);
            ResetGains();
        }

        public int Id { get; }
        public int Generation { get; private set; }
        public AudioSource Source { get; }
        public VoiceState State { get; private set; }
        public string Key { get; private set; }
        public SoundData Data { get; private set; }
        public SoundChannel Channel { get; private set; }
        public bool Exclusive { get; private set; }
        public float BaseVolume { get; private set; }
        public float StartedAt { get; private set; }
        public Transform Follow => _follow;
        public float Delay { get; private set; }
        public float PendingStartTime { get; private set; }
        public bool DelayUsesScaledTime { get; private set; }

        internal void PrepareEffects(IReadOnlyList<SoundEffect> effects, ref VoiceStartParams start)
        {
            for (var i = 0; i < effects.Count; i++)
            {
                var effect = effects[i];
                if (effect == null || !effect.Enabled) continue;
                ActiveEffects.Add(effect);
                effect.OnBeforePlay(ref start);
            }
        }

        internal void ApplyEffects()
        {
            while (_appliedEffects < ActiveEffects.Count)
                ActiveEffects[_appliedEffects++].Apply(Source);
        }

        public void Begin(string key, SoundData data, SoundChannel channel, bool exclusive, float baseVolume,
            float now, Transform follow)
        {
            Key = key;
            Data = data;
            Channel = channel;
            Exclusive = exclusive;
            BaseVolume = baseVolume;
            StartedAt = now;
            _follow = follow;
            _hasFollow = follow != null;
            State = VoiceState.Waiting;
        }

        public void Schedule(float delay, float startTime, bool useScaledTime)
        {
            Delay = Mathf.Max(0f, delay);
            PendingStartTime = Mathf.Max(0f, startTime);
            DelayUsesScaledTime = useScaledTime;
        }

        /// <summary>Advances the start delay. Returns true when the voice should start now.</summary>
        public bool AdvanceDelay(float deltaTime)
        {
            if (State != VoiceState.Waiting) return false;
            Delay -= Mathf.Max(0f, deltaTime);
            return Delay <= 0f;
        }

        public void MarkPlaying()
        {
            if (State == VoiceState.Waiting) State = VoiceState.Playing;
        }

        public void MarkFadingOut()
        {
            if (State != VoiceState.Idle) State = VoiceState.FadingOut;
        }

        public void UpdateFollow()
        {
            if (!_hasFollow) return;
            if (_follow == null)
            {
                _hasFollow = false;
                return;
            }
            Source.transform.position = _follow.position;
        }

        public void ApplyVolume()
        {
            Source.volume = Mathf.Clamp01(BaseVolume * Fade.Value * HandleGain.Value * TrackGain * ExternalGain);
        }

        public void Reset(Transform root)
        {
            // Unwind in reverse order so stacked effects can restore the previous state.
            while (_appliedEffects > 0)
            {
                try { ActiveEffects[--_appliedEffects].Reset(Source); }
                catch (System.Exception exception) { Debug.LogException(exception); }
            }
            ActiveEffects.Clear();
            OnPlay = null;
            Source.Stop();
            Source.clip = null;
            Source.volume = 1f;
            Source.pitch = 1f;
            Source.loop = false;
            Source.outputAudioMixerGroup = null;
            Source.spatialBlend = 0f;
            Source.rolloffMode = AudioRolloffMode.Logarithmic;
            Source.spread = 0f;
            Source.reverbZoneMix = 1f;
            var transform = Source.transform;
            transform.SetParent(root, false);
            transform.localPosition = Vector3.zero;
            Source.gameObject.name = "Voice";
            Source.gameObject.SetActive(false);
            Key = null;
            Data = null;
            Channel = null;
            Exclusive = false;
            BaseVolume = 0f;
            _follow = null;
            _hasFollow = false;
            Delay = 0f;
            PendingStartTime = 0f;
            DelayUsesScaledTime = false;
            ResetGains();
            State = VoiceState.Idle;
            Generation++;
        }

        private void ResetGains()
        {
            Fade = FadeTween.Hold(1f);
            HandleGain = FadeTween.Hold(1f);
            TrackGain = 1f;
            ExternalGain = 1f;
        }
    }
}

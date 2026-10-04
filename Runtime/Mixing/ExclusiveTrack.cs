using System.Collections.Generic;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    /// <summary>Cross-fade state of one exclusive channel. Voices are identified by id only.</summary>
    public sealed class ExclusiveTrack
    {
        public const int MaxTracks = 3;

        public sealed class Entry
        {
            public int VoiceId;
            public string Key;
            public FadeTween Fade;
            public bool FadingOut;
            public float Delay;
            public bool UseScaledTime;
        }

        private readonly List<Entry> _entries = new List<Entry>();

        public IReadOnlyList<Entry> Entries => _entries;
        public Entry Current { get; private set; }

        public bool IsPlaying(string key) => Current != null && Current.Key == key;

        public bool ShouldStart(string key, in CrossFadeOptions options) => options.RestartIfSame || !IsPlaying(key);

        /// <summary>
        /// Makes newVoiceId the current track. Returns the delay before the new voice should start.
        /// Voice ids that must stop immediately are appended to stopNow.
        /// </summary>
        public float Start(int newVoiceId, string key, in CrossFadeOptions options, List<int> stopNow)
        {
            var duration = Mathf.Max(0f, options.Duration);
            var hadAudible = false;
            for (var i = _entries.Count - 1; i >= 0; i--)
            {
                var entry = _entries[i];
                if (entry.Delay > 0f)
                {
                    // Never started: there is nothing to fade out.
                    stopNow.Add(entry.VoiceId);
                    _entries.RemoveAt(i);
                    continue;
                }
                hadAudible = true;
                if (duration <= 0f)
                {
                    stopNow.Add(entry.VoiceId);
                    _entries.RemoveAt(i);
                    continue;
                }
                if (!entry.FadingOut) BeginFadeOut(entry, duration, options.Curve, options.CustomCurve, options.UseScaledTime);
            }

            var delay = options.Mode == CrossFadeMode.OutThenIn && hadAudible && duration > 0f
                ? duration + Mathf.Max(0f, options.Gap)
                : 0f;
            var incoming = new Entry
            {
                VoiceId = newVoiceId,
                Key = key,
                Delay = delay,
                UseScaledTime = options.UseScaledTime,
                Fade = duration > 0f
                    ? FadeTween.Start(0f, 1f, duration, options.Curve, options.CustomCurve, options.UseScaledTime)
                    : FadeTween.Hold(1f)
            };
            _entries.Add(incoming);
            Current = incoming;

            while (_entries.Count > MaxTracks)
            {
                Entry weakest = null;
                for (var i = 0; i < _entries.Count; i++)
                {
                    var entry = _entries[i];
                    if (entry == incoming) continue;
                    if (weakest == null || entry.Fade.Value < weakest.Fade.Value) weakest = entry;
                }
                stopNow.Add(weakest.VoiceId);
                _entries.Remove(weakest);
            }
            return delay;
        }

        public bool FadeOutVoice(int voiceId, float duration, FadeCurveType curve)
        {
            var entry = Find(voiceId);
            if (entry == null) return false;
            if (!entry.FadingOut) BeginFadeOut(entry, duration, curve, null, entry.UseScaledTime);
            if (Current == entry) Current = null;
            return true;
        }

        public void FadeOutAll(float duration, FadeCurveType curve, List<int> stopNow)
        {
            Current = null;
            for (var i = _entries.Count - 1; i >= 0; i--)
            {
                var entry = _entries[i];
                if (duration <= 0f || entry.Delay > 0f)
                {
                    stopNow.Add(entry.VoiceId);
                    _entries.RemoveAt(i);
                    continue;
                }
                if (!entry.FadingOut) BeginFadeOut(entry, duration, curve, null, entry.UseScaledTime);
            }
        }

        public void Remove(int voiceId)
        {
            var entry = Find(voiceId);
            if (entry == null) return;
            _entries.Remove(entry);
            if (Current == entry) Current = null;
        }

        public float GetGain(int voiceId)
        {
            var entry = Find(voiceId);
            if (entry == null || entry.Delay > 0f) return 0f;
            return entry.Fade.Value;
        }

        public bool IsFadingOut(int voiceId) => Find(voiceId)?.FadingOut ?? false;

        public void Tick(float unscaledDeltaTime, float scaledDeltaTime, List<int> finished)
        {
            for (var i = _entries.Count - 1; i >= 0; i--)
            {
                var entry = _entries[i];
                if (entry.Delay > 0f)
                {
                    entry.Delay -= Mathf.Max(0f, entry.UseScaledTime ? scaledDeltaTime : unscaledDeltaTime);
                    if (entry.Delay > 0f) continue;
                    var overflow = -entry.Delay;
                    entry.Delay = 0f;
                    entry.Fade.Tick(overflow, overflow);
                    continue;
                }
                entry.Fade.Tick(unscaledDeltaTime, scaledDeltaTime);
                if (!entry.FadingOut || entry.Fade.IsActive) continue;
                finished.Add(entry.VoiceId);
                _entries.RemoveAt(i);
            }
        }

        public static float SyncedStartTime(float previousTime, float newClipLength)
        {
            if (newClipLength <= 0f) return 0f;
            return Mathf.Repeat(Mathf.Max(0f, previousTime), newClipLength);
        }

        private Entry Find(int voiceId)
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].VoiceId == voiceId) return _entries[i];
            }
            return null;
        }

        private static void BeginFadeOut(Entry entry, float duration, FadeCurveType curve, AnimationCurve custom, bool scaled)
        {
            entry.FadingOut = true;
            entry.Fade = FadeTween.Start(entry.Fade.Value, 0f, duration, curve, custom, scaled);
        }
    }
}

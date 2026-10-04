using System.Collections.Generic;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    public readonly struct SuppressTarget<TChannel>
    {
        public readonly TChannel Channel;
        public readonly float Gain;

        public SuppressTarget(TChannel channel, float gain)
        {
            Channel = channel;
            Gain = gain;
        }
    }

    public readonly struct SuppressFade
    {
        public readonly float FadeOut;
        public readonly float FadeIn;
        public readonly FadeCurveType Curve;
        public readonly AnimationCurve CustomCurve;

        public SuppressFade(float fadeOut, float fadeIn, FadeCurveType curve, AnimationCurve customCurve)
        {
            FadeOut = fadeOut;
            FadeIn = fadeIn;
            Curve = curve;
            CustomCurve = customCurve;
        }
    }

    public readonly struct SuppressChange<TChannel>
    {
        public readonly TChannel Channel;
        public readonly float Target;
        public readonly float Duration;
        public readonly FadeCurveType Curve;
        public readonly AnimationCurve CustomCurve;

        public SuppressChange(TChannel channel, float target, float duration, FadeCurveType curve, AnimationCurve customCurve)
        {
            Channel = channel;
            Target = target;
            Duration = duration;
            Curve = curve;
            CustomCurve = customCurve;
        }
    }

    /// <summary>
    /// Tracks active suppressions. The effective target of a channel is the minimum target among active entries.
    /// Push reports lowered channels with the pushed fade-out; Release reports raised channels with the released fade-in.
    /// </summary>
    public sealed class SuppressStack<TChannel>
    {
        private sealed class Entry
        {
            public int Token;
            public SuppressTarget<TChannel>[] Targets;
            public SuppressFade Fade;
        }

        private readonly List<Entry> _entries = new List<Entry>();
        private readonly List<TChannel> _channelBuffer = new List<TChannel>();
        private readonly List<float> _beforeBuffer = new List<float>();
        private readonly EqualityComparer<TChannel> _comparer = EqualityComparer<TChannel>.Default;
        private int _nextToken = 1;

        public int ActiveCount => _entries.Count;

        public float GetTarget(TChannel channel)
        {
            var result = 1f;
            for (var i = 0; i < _entries.Count; i++)
            {
                var targets = _entries[i].Targets;
                for (var j = 0; j < targets.Length; j++)
                {
                    if (_comparer.Equals(targets[j].Channel, channel))
                        result = Mathf.Min(result, Mathf.Clamp01(targets[j].Gain));
                }
            }
            return result;
        }

        public int Push(IReadOnlyList<SuppressTarget<TChannel>> targets, SuppressFade fade,
            List<SuppressChange<TChannel>> changes)
        {
            var copy = new SuppressTarget<TChannel>[targets.Count];
            for (var i = 0; i < copy.Length; i++) copy[i] = targets[i];
            CaptureBefore(copy);
            var entry = new Entry { Token = _nextToken++, Targets = copy, Fade = fade };
            _entries.Add(entry);
            ReportChanges(fade.FadeOut, fade, changes);
            return entry.Token;
        }

        public bool Release(int token, List<SuppressChange<TChannel>> changes)
        {
            var index = _entries.FindIndex(e => e.Token == token);
            if (index < 0) return false;
            var entry = _entries[index];
            CaptureBefore(entry.Targets);
            _entries.RemoveAt(index);
            ReportChanges(entry.Fade.FadeIn, entry.Fade, changes);
            return true;
        }

        private void CaptureBefore(SuppressTarget<TChannel>[] targets)
        {
            _channelBuffer.Clear();
            _beforeBuffer.Clear();
            for (var i = 0; i < targets.Length; i++)
            {
                if (_channelBuffer.Contains(targets[i].Channel)) continue;
                _channelBuffer.Add(targets[i].Channel);
                _beforeBuffer.Add(GetTarget(targets[i].Channel));
            }
        }

        private void ReportChanges(float duration, SuppressFade fade, List<SuppressChange<TChannel>> changes)
        {
            for (var i = 0; i < _channelBuffer.Count; i++)
            {
                var after = GetTarget(_channelBuffer[i]);
                if (Mathf.Approximately(after, _beforeBuffer[i])) continue;
                changes.Add(new SuppressChange<TChannel>(_channelBuffer[i], after, duration, fade.Curve, fade.CustomCurve));
            }
        }
    }
}

using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    /// <summary>Gain of one channel: user volume × mute × suppress.</summary>
    public sealed class ChannelGainState
    {
        private FadeTween _mute = FadeTween.Hold(1f);
        private FadeTween _suppress = FadeTween.Hold(1f);
        private int _systemMuteCount;

        public float UserVolume { get; private set; } = 1f;
        public bool UserMuted { get; private set; }
        public bool SystemMuted => _systemMuteCount > 0;
        public bool IsMuted => UserMuted || SystemMuted;
        public float MuteGain => _mute.Value;
        public float SuppressGain => _suppress.Value;
        public float Gain => UserVolume * MuteGain * SuppressGain;

        public void SetUserVolume(float volume)
        {
            UserVolume = float.IsNaN(volume) ? 1f : Mathf.Clamp01(volume);
        }

        public void SetUserMuted(bool muted, float fade)
        {
            UserMuted = muted;
            RetargetMute(fade);
        }

        public void PushSystemMute(float fade)
        {
            _systemMuteCount++;
            RetargetMute(fade);
        }

        public void PopSystemMute(float fade)
        {
            if (_systemMuteCount == 0) return;
            _systemMuteCount--;
            RetargetMute(fade);
        }

        public void SetSuppressTarget(float target, float duration, FadeCurveType curve, AnimationCurve custom)
        {
            _suppress = FadeTween.Start(_suppress.Value, Mathf.Clamp01(target), duration, curve, custom);
        }

        public void Tick(float unscaledDeltaTime)
        {
            _mute.Tick(unscaledDeltaTime, unscaledDeltaTime);
            _suppress.Tick(unscaledDeltaTime, unscaledDeltaTime);
        }

        public static float ToDecibels(float gain)
        {
            return gain <= 0.0001f ? -80f : 20f * Mathf.Log10(gain);
        }

        private void RetargetMute(float fade)
        {
            var target = IsMuted ? 0f : 1f;
            if (Mathf.Approximately(_mute.To, target)) return;
            _mute = FadeTween.Start(_mute.Value, target, fade, FadeCurveType.Linear);
        }
    }
}

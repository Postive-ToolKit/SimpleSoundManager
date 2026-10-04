using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class StartOffsetEffect : SoundEffect
    {
        [Tooltip("Seconds, or a 0-1 ratio of the clip length when Normalized is on.")]
        [Min(0f)] [SerializeField] private float _offset;
        [SerializeField] private bool _normalized;

        public StartOffsetEffect() { }

        public StartOffsetEffect(float offset, bool normalized)
        {
            _offset = offset;
            _normalized = normalized;
        }

        public override void OnBeforePlay(ref VoiceStartParams parameters)
        {
            var length = parameters.Clip != null ? parameters.Clip.length : 0f;
            if (length <= 0f) return;
            var time = _normalized ? length * Mathf.Clamp01(_offset) : Mathf.Max(0f, _offset);
            parameters.StartTime = Mathf.Min(time, Mathf.Max(0f, length - 0.01f));
        }
    }
}

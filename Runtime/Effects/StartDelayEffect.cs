using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class StartDelayEffect : SoundEffect
    {
        [Min(0f)] [SerializeField] private float _seconds = 0.1f;

        public StartDelayEffect() { }

        public StartDelayEffect(float seconds) => _seconds = seconds;

        public override void OnBeforePlay(ref VoiceStartParams parameters)
        {
            parameters.Delay += Mathf.Max(0f, _seconds);
        }
    }
}

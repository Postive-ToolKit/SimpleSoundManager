using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class DistortionEffect : FilterEffect<AudioDistortionFilter>
    {
        [Range(0f, 1f)] [SerializeField] private float _level = 0.5f;

        public DistortionEffect() { }

        public DistortionEffect(float level) => _level = level;

        protected override void Configure(AudioDistortionFilter filter) => filter.distortionLevel = _level;
    }
}

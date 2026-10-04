using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class HighPassEffect : FilterEffect<AudioHighPassFilter>
    {
        [Range(10f, 22000f)] [SerializeField] private float _cutoffFrequency = 500f;
        [Range(1f, 10f)] [SerializeField] private float _resonanceQ = 1f;

        public HighPassEffect() { }

        public HighPassEffect(float cutoffFrequency, float resonanceQ)
        {
            _cutoffFrequency = cutoffFrequency;
            _resonanceQ = resonanceQ;
        }

        protected override void Configure(AudioHighPassFilter filter)
        {
            filter.cutoffFrequency = _cutoffFrequency;
            filter.highpassResonanceQ = _resonanceQ;
        }
    }
}

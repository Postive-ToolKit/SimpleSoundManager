using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class LowPassEffect : FilterEffect<AudioLowPassFilter>
    {
        [Range(10f, 22000f)] [SerializeField] private float _cutoffFrequency = 5000f;
        [Range(1f, 10f)] [SerializeField] private float _resonanceQ = 1f;

        public LowPassEffect() { }

        public LowPassEffect(float cutoffFrequency, float resonanceQ)
        {
            _cutoffFrequency = cutoffFrequency;
            _resonanceQ = resonanceQ;
        }

        protected override void Configure(AudioLowPassFilter filter)
        {
            filter.cutoffFrequency = _cutoffFrequency;
            filter.lowpassResonanceQ = _resonanceQ;
        }
    }
}

using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class ChorusEffect : FilterEffect<AudioChorusFilter>
    {
        [Range(0f, 1f)] [SerializeField] private float _dryMix = 0.5f;
        [Range(0f, 1f)] [SerializeField] private float _wetMix = 0.5f;
        [Range(0.1f, 100f)] [SerializeField] private float _delay = 40f;
        [Range(0f, 20f)] [SerializeField] private float _rate = 0.8f;
        [Range(0f, 1f)] [SerializeField] private float _depth = 0.03f;

        public ChorusEffect() { }

        public ChorusEffect(float dryMix, float wetMix, float delay, float rate, float depth)
        {
            _dryMix = dryMix;
            _wetMix = wetMix;
            _delay = delay;
            _rate = rate;
            _depth = depth;
        }

        protected override void Configure(AudioChorusFilter filter)
        {
            filter.dryMix = _dryMix;
            filter.wetMix1 = _wetMix;
            filter.delay = _delay;
            filter.rate = _rate;
            filter.depth = _depth;
        }
    }
}

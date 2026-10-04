using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class EchoEffect : FilterEffect<AudioEchoFilter>
    {
        [Range(10f, 5000f)] [SerializeField] private float _delay = 500f;
        [Range(0f, 1f)] [SerializeField] private float _decayRatio = 0.5f;
        [Range(0f, 1f)] [SerializeField] private float _wetMix = 1f;
        [Range(0f, 1f)] [SerializeField] private float _dryMix = 1f;

        public EchoEffect() { }

        public EchoEffect(float delay, float decayRatio, float wetMix, float dryMix)
        {
            _delay = delay;
            _decayRatio = decayRatio;
            _wetMix = wetMix;
            _dryMix = dryMix;
        }

        protected override void Configure(AudioEchoFilter filter)
        {
            filter.delay = _delay;
            filter.decayRatio = _decayRatio;
            filter.wetMix = _wetMix;
            filter.dryMix = _dryMix;
        }
    }
}

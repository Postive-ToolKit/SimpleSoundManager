using System;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class FadeInEffect : SoundEffect
    {
        [Min(0f)] [SerializeField] private float _duration = 0.25f;
        [SerializeField] private FadeCurveType _curve = FadeCurveType.Linear;

        public FadeInEffect() { }

        public FadeInEffect(float duration, FadeCurveType curve)
        {
            _duration = duration;
            _curve = curve;
        }

        public override void OnBeforePlay(ref VoiceStartParams parameters)
        {
            if (_duration <= parameters.FadeIn) return;
            parameters.FadeIn = _duration;
            parameters.FadeInCurve = _curve;
        }
    }
}

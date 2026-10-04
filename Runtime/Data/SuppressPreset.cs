using System;
using System.Collections.Generic;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Data
{
    [Serializable]
    public struct SuppressEntry
    {
        public SoundChannel Channel;
        [Range(0f, 1f)] public float TargetGain;
    }

    [CreateAssetMenu(fileName = "SuppressPreset", menuName = "Data/Sound Suppress Preset")]
    public sealed class SuppressPreset : ScriptableObject
    {
        [SerializeField] private List<SuppressEntry> _targets = new List<SuppressEntry>();
        [Min(0f)] [SerializeField] private float _fadeOut = 0.25f;
        [Min(0f)] [SerializeField] private float _fadeIn = 0.5f;
        [SerializeField] private FadeCurveType _curve = FadeCurveType.EqualPower;
        [SerializeField] private AnimationCurve _customCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        public IReadOnlyList<SuppressEntry> Targets => _targets;
        public float FadeOut => _fadeOut;
        public float FadeIn => _fadeIn;
        public FadeCurveType Curve => _curve;
        public AnimationCurve CustomCurve => _customCurve;
    }
}

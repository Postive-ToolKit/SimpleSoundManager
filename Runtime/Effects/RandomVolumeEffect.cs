using System;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    public enum RandomVolumeMode
    {
        Relative = 0,
        Decibels = 1
    }

    [Serializable]
    public sealed class RandomVolumeEffect : SoundEffect
    {
        [SerializeField] private RandomVolumeMode _mode;
        [Tooltip("Fraction of the incoming volume. At volume 0.5, 0.2 gives 0.4 to 0.6.")]
        [SerializeField, Range(0f, 1f)] private float _variance = 0.1f;
        [Tooltip("Uniform gain offset in decibels, clamped to the AudioSource volume range.")]
        [SerializeField, Range(0f, 24f)] private float _decibels = 1.5f;

        public RandomVolumeEffect() { }

        public RandomVolumeEffect(RandomVolumeMode mode, float amount)
        {
            _mode = mode;
            if (mode == RandomVolumeMode.Decibels) _decibels = Mathf.Clamp(amount, 0f, 24f);
            else _variance = Mathf.Clamp01(amount);
        }

        public RandomVolumeMode Mode => _mode;
        public float Amount => _mode == RandomVolumeMode.Decibels ? _decibels : _variance;

        public float Sample(float volume, float random01) => _mode == RandomVolumeMode.Decibels
            ? RandomizedValues.VolumeDecibels(volume, _decibels, random01)
            : RandomizedValues.Volume(volume, _variance, random01);

        public override void OnBeforePlay(ref VoiceStartParams parameters)
        {
            parameters.Volume = Sample(parameters.Volume, UnityEngine.Random.value);
        }
    }
}

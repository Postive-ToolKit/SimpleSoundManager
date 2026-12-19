using System;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    public enum RandomPitchMode
    {
        Pitch = 0,
        Semitones = 1
    }

    [Serializable]
    public sealed class RandomPitchEffect : SoundEffect
    {
        [SerializeField] private RandomPitchMode _mode;
        [Tooltip("Uniform offset in AudioSource.pitch units. At pitch 1, 0.2 gives 0.8 to 1.2.")]
        [SerializeField, Range(0f, 3f)] private float _pitchAmount = 0.2f;
        [Tooltip("Uniform offset in semitones. Twelve semitones is one octave.")]
        [SerializeField, Range(0f, 12f)] private float _semitones = 1f;

        public RandomPitchEffect() { }

        public RandomPitchEffect(RandomPitchMode mode, float amount)
        {
            _mode = mode;
            if (mode == RandomPitchMode.Semitones) _semitones = Mathf.Clamp(amount, 0f, 12f);
            else _pitchAmount = Mathf.Clamp(amount, 0f, 3f);
        }

        public RandomPitchMode Mode => _mode;
        public float Amount => _mode == RandomPitchMode.Semitones ? _semitones : _pitchAmount;

        public float Sample(float pitch, float random01) => _mode == RandomPitchMode.Semitones
            ? RandomizedValues.Pitch(pitch, _semitones, random01)
            : RandomizedValues.LinearPitch(pitch, _pitchAmount, random01);

        public override void OnBeforePlay(ref VoiceStartParams parameters)
        {
            parameters.Pitch = Sample(parameters.Pitch, UnityEngine.Random.value);
        }
    }
}

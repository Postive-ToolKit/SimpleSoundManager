using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    [Serializable]
    public sealed class ReverbEffect : FilterEffect<AudioReverbFilter>
    {
        [SerializeField] private AudioReverbPreset _preset = AudioReverbPreset.Room;

        public ReverbEffect() { }

        public ReverbEffect(AudioReverbPreset preset) => _preset = preset;

        protected override void Configure(AudioReverbFilter filter) => filter.reverbPreset = _preset;
    }
}

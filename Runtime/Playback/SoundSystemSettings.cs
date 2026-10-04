using System.Collections.Generic;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEngine;
using UnityEngine.Audio;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    public sealed class SoundSystemSettings
    {
        public SoundSystemSettings(AudioMixer mixer, IReadOnlyList<SoundChannel> channels, SoundChannel masterChannel,
            SoundChannel defaultChannel, int poolPrewarm, int poolMax, bool persistSettings)
        {
            Mixer = mixer;
            Channels = channels ?? new SoundChannel[0];
            MasterChannel = masterChannel;
            DefaultChannel = defaultChannel;
            PoolMax = Mathf.Max(1, poolMax);
            PoolPrewarm = Mathf.Clamp(poolPrewarm, 0, PoolMax);
            PersistSettings = persistSettings;
        }

        public AudioMixer Mixer { get; }
        public IReadOnlyList<SoundChannel> Channels { get; }
        public SoundChannel MasterChannel { get; }
        public SoundChannel DefaultChannel { get; }
        public int PoolPrewarm { get; }
        public int PoolMax { get; }
        public bool PersistSettings { get; }
    }
}

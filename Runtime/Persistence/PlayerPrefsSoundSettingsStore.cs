using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Persistence
{
    public sealed class PlayerPrefsSoundSettingsStore : ISoundSettingsStore
    {
        public const string VolumePrefix = "ssm.vol.";
        public const string MutePrefix = "ssm.mute.";

        public bool TryLoadVolume(string channelId, out float volume)
        {
            var key = VolumePrefix + channelId;
            volume = PlayerPrefs.GetFloat(key, 1f);
            return PlayerPrefs.HasKey(key);
        }

        public bool TryLoadMuted(string channelId, out bool muted)
        {
            var key = MutePrefix + channelId;
            muted = PlayerPrefs.GetInt(key, 0) != 0;
            return PlayerPrefs.HasKey(key);
        }

        public void SaveVolume(string channelId, float volume) => PlayerPrefs.SetFloat(VolumePrefix + channelId, volume);

        public void SaveMuted(string channelId, bool muted) => PlayerPrefs.SetInt(MutePrefix + channelId, muted ? 1 : 0);

        public void Flush() => PlayerPrefs.Save();
    }
}

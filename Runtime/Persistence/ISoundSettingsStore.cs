namespace Postive.SimpleSoundAssetManager.Runtime.Persistence
{
    public interface ISoundSettingsStore
    {
        bool TryLoadVolume(string channelId, out float volume);
        bool TryLoadMuted(string channelId, out bool muted);
        void SaveVolume(string channelId, float volume);
        void SaveMuted(string channelId, bool muted);
        void Flush();
    }
}

using Postive.SimpleSoundAssetManager.Runtime.Data;

namespace Postive.SimpleSoundAssetManager.Runtime
{
    public interface ISoundLibrary
    {
        /// <summary>Returns the sound for a SoundDB GUID, or null for unknown/empty keys.</summary>
        SoundData Find(string key);
    }
}

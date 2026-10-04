namespace Postive.SimpleSoundAssetManager.Runtime
{
    public static class SoundKeys
    {
        public const string None = "NONE";

        public static bool IsEmpty(string key) => string.IsNullOrEmpty(key) || key == None;
    }
}

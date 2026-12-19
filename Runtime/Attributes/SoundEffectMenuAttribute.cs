using System;

namespace Postive.SimpleSoundAssetManager.Runtime.Attributes
{
    /// <summary>Optional path in SoundData's Add Effect dropdown, for example "Combat/Impact".</summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class SoundEffectMenuAttribute : Attribute
    {
        public SoundEffectMenuAttribute(string path) => Path = path;
        public string Path { get; }
    }
}

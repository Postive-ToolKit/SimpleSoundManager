using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    public struct PlayParams
    {
        public Vector3? Position;
        public Transform Follow;
        public CrossFadeOptions? CrossFade;
        public float? VolumeScale;
        /// <summary>Called for this request only, once the new source starts after any delay.</summary>
        public System.Action<SoundHandle> OnPlay;
    }
}

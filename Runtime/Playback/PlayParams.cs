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
    }
}

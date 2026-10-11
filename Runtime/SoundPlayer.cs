using System;
using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime
{
    [Serializable]
    public class SoundPlayer
    {
        public string SoundName {
            get => _soundName;
            set => _soundName = value;
        }
        [SoundSelector]
        [SerializeField] private string _soundName = SoundKeys.None;

        public SoundHandle PlaySound() => SoundManager.Play(_soundName);

        public SoundHandle PlaySound(Vector3 position) => SoundManager.Play(_soundName, new PlayParams { Position = position });

        public SoundHandle PlaySound(Transform transform) => SoundManager.Play(_soundName, new PlayParams { Follow = transform });
    }
}

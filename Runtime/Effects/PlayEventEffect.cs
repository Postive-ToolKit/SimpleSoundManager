using System;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;
using UnityEngine.Events;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    /// <summary>Inspector-configurable start event. The source belongs to the voice pool.</summary>
    [Serializable]
    public sealed class PlayEventEffect : SoundEffect
    {
        [SerializeField] private UnityEvent<AudioSource> _onPlay = new UnityEvent<AudioSource>();

        public UnityEvent<AudioSource> Started => _onPlay;

        public override void OnPlay(SoundHandle handle) => _onPlay.Invoke(handle.Source);
    }
}

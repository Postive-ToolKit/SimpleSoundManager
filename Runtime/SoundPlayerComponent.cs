using System;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;
using UnityEngine.Events;

namespace Postive.SimpleSoundAssetManager.Runtime
{
    public class SoundPlayerComponent : MonoBehaviour
    {
        [SerializeField] private SoundPlayer _soundPlayer = new SoundPlayer();
        [SerializeField] private UnityEvent<AudioSource> _onPlay = new UnityEvent<AudioSource>();
        private Action<SoundHandle> _notify;

        /// <summary>Scene listeners for playback started by this component.</summary>
        public UnityEvent<AudioSource> OnPlay => _onPlay;

        public void PlaySound() => Play(new PlayParams { Position = transform.position });

        public void PlaySoundAtTransform() => Play(new PlayParams { Follow = transform });

        public void PlaySoundByName(string soundName)
        {
            _soundPlayer.SoundName = soundName;
            PlaySound();
        }

        public void PlaySoundByNameAnim(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight < 0.1f) return;
            PlaySoundByName(animationEvent.stringParameter);
        }

        private void Play(PlayParams parameters)
        {
            parameters.OnPlay = _notify ??= Notify;
            SoundManager.Play(_soundPlayer.SoundName, parameters);
        }

        private void Notify(SoundHandle handle)
        {
            if (this) _onPlay.Invoke(handle.Source);
        }
    }
}

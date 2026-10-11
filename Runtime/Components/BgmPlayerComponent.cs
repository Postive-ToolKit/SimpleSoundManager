using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Components
{
    /// <summary>Plays a track on enable (cross-fading on exclusive channels) and fades it out on disable.</summary>
    public sealed class BgmPlayerComponent : MonoBehaviour
    {
        [SoundSelector] [SerializeField] private string _sound = SoundKeys.None;
        [SerializeField] private bool _playOnEnable = true;
        [SerializeField] private bool _stopOnDisable = true;
        [Min(0f)] [SerializeField] private float _stopFadeOut = 1f;
        [SerializeField] private bool _overrideCrossFade;
        [SerializeField] private CrossFadeOptions _crossFade = CrossFadeOptions.Default;

        private SoundHandle _handle;

        public SoundHandle Handle => _handle;

        private void OnEnable()
        {
            if (_playOnEnable) Play();
        }

        private void OnDisable()
        {
            if (_stopOnDisable && SoundManager.HasInstance) Stop();
        }

        public void Play()
        {
            _handle = SoundManager.Play(_sound, new PlayParams
            {
                CrossFade = _overrideCrossFade ? _crossFade : (CrossFadeOptions?)null
            });
        }

        public void Stop()
        {
            _handle.FadeOut(_stopFadeOut);
            _handle = SoundHandle.None;
        }
    }
}

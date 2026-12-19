using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    /// <summary>Reference to a playing voice. Becomes invalid once the voice is recycled.</summary>
    public readonly struct SoundHandle
    {
        private readonly SoundSystem _system;
        private readonly SoundVoice _voice;
        private readonly int _generation;

        internal SoundHandle(SoundSystem system, SoundVoice voice)
        {
            _system = system;
            _voice = voice;
            _generation = voice.Generation;
        }

        public static SoundHandle None => default;

        public bool IsValid => _voice != null && _voice.Generation == _generation && _voice.State != VoiceState.Idle;
        public bool IsPlaying => IsValid && _voice.State != VoiceState.FadingOut;
        public VoiceState State => IsValid ? _voice.State : VoiceState.Idle;
        public string Key => IsValid ? _voice.Key : null;
        public SoundData Data => IsValid ? _voice.Data : null;
        public SoundChannel Channel => IsValid ? _voice.Channel : null;
        public AudioSource Source => IsValid ? _voice.Source : null;
        internal SoundVoice Voice => IsValid ? _voice : null;

        public void Stop()
        {
            if (IsValid) _system.StopVoice(_voice, 0f);
        }

        public void FadeOut(float duration)
        {
            if (IsValid) _system.StopVoice(_voice, duration);
        }

        public void SetVolume(float volume, float fade = 0f)
        {
            if (IsValid) _system.SetVoiceVolume(_voice, volume, fade);
        }

        public SoundHandle CrossFadeTo(string key, CrossFadeOptions? options = null)
        {
            if (IsValid) return _system.CrossFade(_voice, key, options);
            return _system != null ? _system.Play(key, new PlayParams { CrossFade = options }) : None;
        }
    }
}

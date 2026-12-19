using System;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    /// <summary>Per-sound effect. Subclass and add to SoundData.Effects to extend.</summary>
    [Serializable]
    public abstract class SoundEffect
    {
        [SerializeField, HideInInspector] private bool _enabled = true;

        /// <summary>Changes affect subsequent plays. Instances are shared by concurrent voices.</summary>
        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        /// <summary>Adjusts the per-play values once, before setting up the source and its delay.</summary>
        public virtual void OnBeforePlay(ref VoiceStartParams parameters) { }

        /// <summary>Applies state (for example a filter component) to the voice's AudioSource.</summary>
        public virtual void Apply(AudioSource source) { }

        /// <summary>Called once when AudioSource.Play runs, after any delay. Cancelled starts are skipped.</summary>
        public virtual void OnPlay(SoundHandle handle) { }

        /// <summary>Reverts what Apply changed when the voice returns to the pool.</summary>
        public virtual void Reset(AudioSource source) { }
    }
}

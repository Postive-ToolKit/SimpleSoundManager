using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    /// <summary>Per-sound effect. Subclass and add to SoundData.Effects to extend.</summary>
    [Serializable]
    public abstract class SoundEffect
    {
        /// <summary>Called once before playback to adjust delay, start time, or initial fade.</summary>
        public virtual void OnBeforePlay(ref VoiceStartParams parameters) { }

        /// <summary>Applies state (for example a filter component) to the voice's AudioSource.</summary>
        public virtual void Apply(AudioSource source) { }

        /// <summary>Reverts what Apply changed when the voice returns to the pool.</summary>
        public virtual void Reset(AudioSource source) { }
    }
}

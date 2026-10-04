using System;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Effects
{
    /// <summary>Base for effects backed by a Unity audio filter component on the voice GameObject.</summary>
    [Serializable]
    public abstract class FilterEffect<TFilter> : SoundEffect where TFilter : Behaviour
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        private static bool _warned;
#endif

        public sealed override void Apply(AudioSource source)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (_warned) return;
            _warned = true;
            Debug.LogWarning($"[SimpleSoundManager] {typeof(TFilter).Name} is not supported on WebGL and was skipped.");
#else
            var filter = source.GetComponent<TFilter>();
            if (filter == null) filter = source.gameObject.AddComponent<TFilter>();
            filter.enabled = true;
            Configure(filter);
#endif
        }

        public sealed override void Reset(AudioSource source)
        {
            var filter = source.GetComponent<TFilter>();
            if (filter != null) filter.enabled = false;
        }

        protected abstract void Configure(TFilter filter);
    }
}

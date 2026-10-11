using System;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Components
{
    /// <summary>Suppresses channels between Begin() and End(), or while enabled. Hook Begin/End to UnityEvents.</summary>
    public sealed class SoundSuppressorComponent : MonoBehaviour
    {
        [SerializeField] private SuppressPreset _preset;
        [SerializeField] private bool _suppressWhileEnabled;

        private IDisposable _active;

        public bool IsSuppressing => _active != null;

        private void OnEnable()
        {
            if (_suppressWhileEnabled) Begin();
        }

        private void OnDisable() => End();

        public void Begin()
        {
            if (_active != null || _preset == null) return;
            _active = SoundManager.Suppress(_preset);
        }

        public void End()
        {
            var active = _active;
            _active = null;
            active?.Dispose();
        }
    }
}

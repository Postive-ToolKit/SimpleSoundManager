using System;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Persistence;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime
{
    /// <summary>Hosts the SoundSystem and exposes the static API.</summary>
    public sealed class SoundManager : MonoBehaviour
    {
        private static SoundManager _instance;
        private static bool _warnedMissingDatabase;

        public static SoundManager Instance
        {
            get
            {
                if (_instance) return _instance;
#if UNITY_2022_2_OR_NEWER
                _instance = FindFirstObjectByType<SoundManager>();
#else
                _instance = FindObjectOfType<SoundManager>();
#endif
                if (!_instance)
                {
                    var go = new GameObject("SoundManager");
                    _instance = go.AddComponent<SoundManager>();
                }
                if (_instance.System == null) _instance.Initialize(SoundDB.Instance);
                return _instance;
            }
        }

        public static bool HasInstance => _instance != null;

        public SoundSystem System { get; private set; }

        public void Initialize(SoundDB db)
        {
            if (db == null)
            {
                System?.Dispose();
                System = null;
                return;
            }
            Initialize(db.CreateSettings(), db, new PlayerPrefsSoundSettingsStore());
        }

        public void Initialize(SoundSystemSettings settings, ISoundLibrary library, ISoundSettingsStore store)
        {
            System?.Dispose();
            System = new SoundSystem(settings, library, store, transform);
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            if (Application.isPlaying) DontDestroyOnLoad(gameObject);
            if (System == null) Initialize(SoundDB.Instance);
        }

        private void Update() => System?.Tick(Time.unscaledDeltaTime, Time.deltaTime);

        private void LateUpdate() => System?.LateTick();

        private void OnApplicationPause(bool paused) => System?.SetApplicationPaused(paused);

        private void OnApplicationQuit() => System?.Flush();

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
            System?.Dispose();
            System = null;
        }

        private static SoundSystem Current
        {
            get
            {
                var system = Instance.System;
                if (system == null && !_warnedMissingDatabase)
                {
                    _warnedMissingDatabase = true;
                    Debug.LogWarning("[SimpleSoundManager] Resources/SoundDB was not found. Sound requests are ignored.");
                }
                return system;
            }
        }

        public static SoundChannel MasterChannel => Current?.MasterChannel;

        public static SoundHandle Play(string key, PlayParams parameters = default)
            => Current?.Play(key, parameters) ?? SoundHandle.None;

        public static void StopChannel(SoundChannel channel, float fadeOut = 0f) => Current?.StopChannel(channel, fadeOut);

        public static void StopAll(float fadeOut = 0f) => Current?.StopAll(fadeOut);

        public static void SetVolume(SoundChannel channel, float volume) => Current?.SetVolume(channel, volume);

        public static float GetVolume(SoundChannel channel) => Current?.GetVolume(channel) ?? 1f;

        public static void SetMuted(SoundChannel channel, bool muted, float fade = 0f) => Current?.SetMuted(channel, muted, fade);

        public static bool IsMuted(SoundChannel channel) => Current?.IsMuted(channel) ?? false;

        public static IDisposable PushSystemMute(SoundChannel channel, float fade = 0f) => Current?.PushSystemMute(channel, fade);

        public static IDisposable Suppress(SuppressPreset preset) => Current?.Suppress(preset);

        /// <summary>v1 API. The returned AudioSource is pooled; do not keep it.</summary>
        public static AudioSource PlaySound(string key, Vector3 position = new Vector3())
            => Play(key, new PlayParams { Position = position }).Source;

        /// <summary>v1 API. The returned AudioSource is pooled; do not keep it.</summary>
        public static AudioSource PlaySound(string key, Transform transform)
            => Play(key, new PlayParams { Follow = transform }).Source;
    }
}

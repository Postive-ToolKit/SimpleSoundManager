using System.Collections.Generic;
using Postive.CategorizedDB.Runtime.Categories;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using UnityEngine;
using UnityEngine.Audio;

namespace Postive.SimpleSoundAssetManager.Runtime.Data
{
    public sealed class SoundData : CategoryElement, ISerializationCallbackReceiver
    {
        [SerializeField] private AudioClip[] _clips;
        [SerializeField] private SoundChannel _channel;
        [Tooltip("Optional override of the channel mixer group.")]
        [SerializeField] private AudioMixerGroup _mixer;
        [Tooltip("If spatial blend is 0, the sound will be 2D, if it is 1, the sound will be 3D")]
        [Range(0f, 1f)] [SerializeField] private float _spacialBlend = 0f;
        [Range(0f, 1f)] [SerializeField] private float _volume = 1f;
        [Range(-3f, 3f)] [SerializeField] private float _pitch = 1f;
        [SerializeField] private bool _loop;
        [Tooltip("0 uses the channel default.")]
        [Min(0)] [SerializeField] private int _maxInstances;
        [Tooltip("Minimum seconds between plays of this sound.")]
        [Min(0f)] [SerializeField] private float _cooldown;
        [SerializeField] private bool _overrideCrossFade;
        [SerializeField] private CrossFadeOptions _crossFade = CrossFadeOptions.Default;
        [SerializeReference] private List<SoundEffect> _effects = new List<SoundEffect>();
        public SpatialSetting SpatialSetting = new SpatialSetting();

        // Serialized names are retained for older assets. Only migration reads these values.
        [HideInInspector] [SerializeField] private float _volumeVariance;
        [HideInInspector] [SerializeField] private float _pitchVarianceSemitones;
        [HideInInspector] [SerializeField] private bool _useRandomVolume;
        [HideInInspector] [SerializeField] private Vector2 _volumeRange = new Vector2(0.75f, 1f);
        [HideInInspector] [SerializeField] private bool _useRandomPitch;
        [HideInInspector] [SerializeField] private Vector2 _pitchRange = new Vector2(0.9f, 1.1f);
        [HideInInspector] [SerializeField] private int _dataVersion;

        [System.NonSerialized] private bool _migratedOnLoad;

        public AudioClip Clip
        {
            get
            {
                var count = ClipCount;
                if (count == 0) return null;
                var pick = Random.Range(0, count);
                for (var i = 0; i < _clips.Length; i++)
                {
                    if (_clips[i] == null) continue;
                    if (pick-- == 0) return _clips[i];
                }
                return null;
            }
        }

        public int ClipCount
        {
            get
            {
                if (_clips == null) return 0;
                var count = 0;
                for (var i = 0; i < _clips.Length; i++)
                {
                    if (_clips[i] != null) count++;
                }
                return count;
            }
        }

        public bool IsEmpty => ClipCount == 0;
        public SoundChannel Channel => _channel;
        public AudioMixerGroup Mixer => _mixer;
        public float SpacialBlend => _spacialBlend;
        // Compatibility samplers for callers reading individual properties. Playback starts
        // with the base values and evaluates all enabled effects together in list order.
        public float Volume
        {
            get
            {
                var value = _volume;
                for (var i = 0; i < Effects.Count; i++)
                    if (Effects[i] is RandomVolumeEffect effect && effect.Enabled)
                        value = effect.Sample(value, Random.value);
                return value;
            }
        }

        public float Pitch
        {
            get
            {
                var value = _pitch;
                for (var i = 0; i < Effects.Count; i++)
                    if (Effects[i] is RandomPitchEffect effect && effect.Enabled)
                        value = effect.Sample(value, Random.value);
                return value;
            }
        }

        public float BaseVolume => _volume;
        public float VolumeVariance
        {
            get
            {
                for (var i = 0; i < Effects.Count; i++)
                    if (Effects[i] is RandomVolumeEffect effect && effect.Enabled && effect.Mode == RandomVolumeMode.Relative)
                        return effect.Amount;
                return 0f;
            }
        }

        public float BasePitch => _pitch;
        public float PitchVarianceSemitones
        {
            get
            {
                for (var i = 0; i < Effects.Count; i++)
                    if (Effects[i] is RandomPitchEffect effect && effect.Enabled && effect.Mode == RandomPitchMode.Semitones)
                        return effect.Amount;
                return 0f;
            }
        }
        public bool Loop => _loop;
        public int MaxInstances => _maxInstances;
        public float Cooldown => _cooldown;
        public IReadOnlyList<SoundEffect> Effects => _effects ??= new List<SoundEffect>();
        public int DataVersion => _dataVersion;
        public bool MigratedOnLoad => _migratedOnLoad;

        public bool TryGetCrossFadeOverride(out CrossFadeOptions options)
        {
            options = _crossFade;
            return _overrideCrossFade;
        }

        public void ClearMigrationFlag() => _migratedOnLoad = false;

        public void OnBeforeSerialize() { }

        public void OnAfterDeserialize()
        {
            if (_dataVersion >= SoundDataMigration.CurrentVersion) return;
            var mode = RandomPitchMode.Semitones;
            var amount = _pitchVarianceSemitones;
            if (_dataVersion < 2)
            {
                if (_useRandomVolume)
                    SoundDataMigration.VolumeFromV1(true, _volume, _volumeRange, out _volume, out _volumeVariance);
                if (_useRandomPitch)
                {
                    // v1 stored absolute endpoints. A linear offset preserves both, even across zero.
                    _pitch = (_pitchRange.x + _pitchRange.y) * 0.5f;
                    amount = Mathf.Abs(_pitchRange.y - _pitchRange.x) * 0.5f;
                    mode = RandomPitchMode.Pitch;
                }
            }

            _effects ??= new List<SoundEffect>();
            if (_volumeVariance > 0f)
                _effects.Insert(0, new RandomVolumeEffect(RandomVolumeMode.Relative, _volumeVariance));
            if (amount > 0f)
                _effects.Insert(0, new RandomPitchEffect(mode, amount));
            _volumeVariance = 0f;
            _pitchVarianceSemitones = 0f;
            _useRandomVolume = false;
            _useRandomPitch = false;
            _dataVersion = SoundDataMigration.CurrentVersion;
            _migratedOnLoad = true;
        }
    }
}

using System.Collections.Generic;
using Postive.CategorizedDB.Runtime.Categories;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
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
        [Tooltip("Final volume = Volume × (1 ± variance).")]
        [Range(0f, 1f)] [SerializeField] private float _volumeVariance;
        [Range(-3f, 3f)] [SerializeField] private float _pitch = 1f;
        [Tooltip("Final pitch = Pitch × 2^(±semitones / 12).")]
        [Range(0f, 12f)] [SerializeField] private float _pitchVarianceSemitones;
        [SerializeField] private bool _loop;
        [Tooltip("0 uses the channel default.")]
        [Min(0)] [SerializeField] private int _maxInstances;
        [Tooltip("Minimum seconds between plays of this sound.")]
        [Min(0f)] [SerializeField] private float _cooldown;
        [SerializeField] private bool _overrideCrossFade;
        [SerializeField] private CrossFadeOptions _crossFade = CrossFadeOptions.Default;
        [SerializeReference] private List<SoundEffect> _effects = new List<SoundEffect>();
        public SpatialSetting SpatialSetting = new SpatialSetting();

        // v1 fields, read only by the migration.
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
        public float Volume => RandomizedValues.Volume(_volume, _volumeVariance, Random.value);
        public float Pitch => RandomizedValues.Pitch(_pitch, _pitchVarianceSemitones, Random.value);
        public float BaseVolume => _volume;
        public float VolumeVariance => _volumeVariance;
        public float BasePitch => _pitch;
        public float PitchVarianceSemitones => _pitchVarianceSemitones;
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
            SoundDataMigration.VolumeFromV1(_useRandomVolume, _volume, _volumeRange, out _volume, out _volumeVariance);
            SoundDataMigration.PitchFromV1(_useRandomPitch, _pitch, _pitchRange, out _pitch, out _pitchVarianceSemitones);
            _useRandomVolume = false;
            _useRandomPitch = false;
            _dataVersion = SoundDataMigration.CurrentVersion;
            _migratedOnLoad = true;
        }
    }
}

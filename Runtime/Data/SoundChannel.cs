using UnityEngine;
using UnityEngine.Audio;

namespace Postive.SimpleSoundAssetManager.Runtime.Data
{
    [CreateAssetMenu(fileName = "SoundChannel", menuName = "Data/Sound Channel")]
    public sealed class SoundChannel : ScriptableObject
    {
        [Tooltip("Stable id used for persisted volume and mute keys.")]
        [SerializeField] private string _id;
        [SerializeField] private AudioMixerGroup _mixerGroup;
        [Tooltip("Exposed mixer parameter controlling this channel's volume. Leave empty to apply gain to voices directly.")]
        [SerializeField] private string _volumeParameter;
        [Tooltip("Plays one track at a time and cross-fades automatically.")]
        [SerializeField] private bool _exclusive;
        [SerializeField] private CrossFadeOptions _defaultCrossFade = CrossFadeOptions.Default;
        [Tooltip("Concurrent cap for sounds whose MaxInstances is 0. 0 means unlimited.")]
        [Min(0)] [SerializeField] private int _defaultMaxInstances;

        public string Id => _id;
        public AudioMixerGroup MixerGroup => _mixerGroup;
        public string VolumeParameter => _volumeParameter;
        public bool Exclusive => _exclusive;
        public CrossFadeOptions DefaultCrossFade => _defaultCrossFade;
        public int DefaultMaxInstances => _defaultMaxInstances;
    }
}

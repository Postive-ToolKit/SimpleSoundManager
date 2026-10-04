using System.Collections.Generic;
using Postive.CategorizedDB.Runtime.Categories;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Playback;
using UnityEngine;
using UnityEngine.Audio;

namespace Postive.SimpleSoundAssetManager.Runtime
{
    [CreateAssetMenu(fileName = "SoundDB", menuName = "Data/SoundDB")]
    public class SoundDB : GenericCategorisedDB<SoundData>, ISoundLibrary
    {
        public static SoundDB Instance {
            get {
                if (_instance == null) {
                    _instance = Resources.Load<SoundDB>("SoundDB");
                }
                return _instance;
            }
        }
        private static SoundDB _instance = null;

        [Header("Playback")]
        [SerializeField] private AudioMixer _mixer;
        [SerializeField] private List<SoundChannel> _channels = new List<SoundChannel>();
        [SerializeField] private SoundChannel _masterChannel;
        [SerializeField] private SoundChannel _defaultChannel;
        [Min(0)] [SerializeField] private int _poolPrewarm = 16;
        [Min(1)] [SerializeField] private int _poolMax = 32;
        [SerializeField] private bool _persistSettings = true;

        public SoundData Find(string key) => SoundKeys.IsEmpty(key) ? null : Get(key);

        public SoundSystemSettings CreateSettings()
        {
            return new SoundSystemSettings(_mixer, _channels, _masterChannel, _defaultChannel,
                _poolPrewarm, _poolMax, _persistSettings);
        }
    }
}

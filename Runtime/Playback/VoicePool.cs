using System.Collections.Generic;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Runtime.Playback
{
    public sealed class VoicePool
    {
        private readonly Transform _root;
        private readonly int _max;
        private readonly Stack<SoundVoice> _free = new Stack<SoundVoice>();
        private readonly List<SoundVoice> _active = new List<SoundVoice>();

        public VoicePool(Transform root, int prewarm, int max)
        {
            _root = root;
            _max = Mathf.Max(1, max);
            var count = Mathf.Clamp(prewarm, 0, _max);
            for (var i = 0; i < count; i++)
            {
                _free.Push(new SoundVoice(_root));
                CreatedCount++;
            }
        }

        public int CreatedCount { get; private set; }
        public IReadOnlyList<SoundVoice> Active => _active;

        /// <summary>Returns a free voice, or null when the pool is at its maximum.</summary>
        public SoundVoice Rent()
        {
            SoundVoice voice = null;
            while (_free.Count > 0 && voice == null)
            {
                var candidate = _free.Pop();
                if (candidate.Source != null) voice = candidate;
                else CreatedCount--;
            }
            if (voice == null)
            {
                if (CreatedCount >= _max) return null;
                voice = new SoundVoice(_root);
                CreatedCount++;
            }
            voice.Source.gameObject.SetActive(true);
            _active.Add(voice);
            return voice;
        }

        public void Return(SoundVoice voice)
        {
            if (!_active.Remove(voice)) return;
            if (voice.Source == null)
            {
                CreatedCount--;
                return;
            }
            voice.Reset(_root);
            _free.Push(voice);
        }

        public SoundVoice FindOldestStealable()
        {
            SoundVoice oldest = null;
            for (var i = 0; i < _active.Count; i++)
            {
                var voice = _active[i];
                if (voice.Exclusive) continue;
                if (oldest == null || voice.StartedAt < oldest.StartedAt) oldest = voice;
            }
            return oldest;
        }

        public void Dispose()
        {
            foreach (var voice in _active) Destroy(voice);
            foreach (var voice in _free) Destroy(voice);
            _active.Clear();
            _free.Clear();
            CreatedCount = 0;
        }

        private static void Destroy(SoundVoice voice)
        {
            if (voice.Source == null) return;
            if (Application.isPlaying) Object.Destroy(voice.Source.gameObject);
            else Object.DestroyImmediate(voice.Source.gameObject);
        }
    }
}

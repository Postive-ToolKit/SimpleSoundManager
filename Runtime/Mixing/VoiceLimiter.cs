using System.Collections.Generic;

namespace Postive.SimpleSoundAssetManager.Runtime.Mixing
{
    /// <summary>Per-key MaxInstances and Cooldown bookkeeping.</summary>
    public sealed class VoiceLimiter
    {
        private readonly Dictionary<string, List<int>> _voices = new Dictionary<string, List<int>>();
        private readonly Dictionary<string, float> _lastPlay = new Dictionary<string, float>();

        public bool IsCoolingDown(string key, float cooldown, float now)
        {
            return cooldown > 0f && _lastPlay.TryGetValue(key, out var last) && now - last < cooldown;
        }

        /// <summary>Records a play. Returns the oldest voice id to stop when maxInstances is exceeded, otherwise -1.</summary>
        public int Register(string key, int voiceId, int maxInstances, float now)
        {
            _lastPlay[key] = now;
            if (!_voices.TryGetValue(key, out var list))
            {
                list = new List<int>();
                _voices[key] = list;
            }
            list.Add(voiceId);
            if (maxInstances <= 0 || list.Count <= maxInstances) return -1;
            var oldest = list[0];
            list.RemoveAt(0);
            return oldest;
        }

        public void Unregister(string key, int voiceId)
        {
            if (_voices.TryGetValue(key, out var list)) list.Remove(voiceId);
        }

        public int Count(string key) => _voices.TryGetValue(key, out var list) ? list.Count : 0;
    }
}

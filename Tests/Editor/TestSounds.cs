using System.Collections.Generic;
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using Postive.SimpleSoundAssetManager.Runtime.Persistence;
using UnityEditor;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    internal sealed class MemoryStore : ISoundSettingsStore
    {
        public readonly Dictionary<string, float> Volumes = new Dictionary<string, float>();
        public readonly Dictionary<string, bool> Mutes = new Dictionary<string, bool>();
        public int FlushCount;

        public bool TryLoadVolume(string channelId, out float volume) => Volumes.TryGetValue(channelId, out volume);
        public bool TryLoadMuted(string channelId, out bool muted) => Mutes.TryGetValue(channelId, out muted);
        public void SaveVolume(string channelId, float volume) => Volumes[channelId] = volume;
        public void SaveMuted(string channelId, bool muted) => Mutes[channelId] = muted;
        public void Flush() => FlushCount++;
    }

    internal sealed class TestLibrary : ISoundLibrary
    {
        private readonly Dictionary<string, SoundData> _sounds = new Dictionary<string, SoundData>();

        public SoundData Add(SoundData data)
        {
            _sounds[data.name] = data;
            return data;
        }

        public SoundData Find(string key) => key != null && _sounds.TryGetValue(key, out var data) ? data : null;
    }

    internal static class TestSounds
    {
        public static SoundChannel Channel(string id, bool exclusive = false, int defaultMaxInstances = 0,
            CrossFadeOptions? crossFade = null)
        {
            var channel = ScriptableObject.CreateInstance<SoundChannel>();
            channel.name = id;
            var so = new SerializedObject(channel);
            so.FindProperty("_id").stringValue = id;
            so.FindProperty("_exclusive").boolValue = exclusive;
            so.FindProperty("_defaultMaxInstances").intValue = defaultMaxInstances;
            WriteCrossFade(so.FindProperty("_defaultCrossFade"), crossFade ?? CrossFadeOptions.Default);
            so.ApplyModifiedPropertiesWithoutUndo();
            return channel;
        }

        public static SoundData Sound(string key, SoundChannel channel = null, float volume = 1f,
            float volumeVariance = 0f, bool loop = false, int maxInstances = 0, float cooldown = 0f,
            float lengthSeconds = 1f, CrossFadeOptions? overrideCrossFade = null, params SoundEffect[] effects)
        {
            var data = ScriptableObject.CreateInstance<SoundData>();
            data.name = key;
            var so = new SerializedObject(data);
            so.FindProperty("_name").stringValue = key;
            var clips = so.FindProperty("_clips");
            clips.arraySize = 1;
            clips.GetArrayElementAtIndex(0).objectReferenceValue =
                AudioClip.Create(key, Mathf.Max(1, (int)(44100 * lengthSeconds)), 1, 44100, false);
            so.FindProperty("_channel").objectReferenceValue = channel;
            so.FindProperty("_volume").floatValue = volume;
            so.FindProperty("_volumeVariance").floatValue = volumeVariance;
            so.FindProperty("_loop").boolValue = loop;
            so.FindProperty("_maxInstances").intValue = maxInstances;
            so.FindProperty("_cooldown").floatValue = cooldown;
            so.FindProperty("_overrideCrossFade").boolValue = overrideCrossFade.HasValue;
            if (overrideCrossFade.HasValue) WriteCrossFade(so.FindProperty("_crossFade"), overrideCrossFade.Value);
            var list = so.FindProperty("_effects");
            list.arraySize = effects.Length;
            for (var i = 0; i < effects.Length; i++) list.GetArrayElementAtIndex(i).managedReferenceValue = effects[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return data;
        }

        public static SuppressPreset Preset(SoundChannel channel, float target, float fadeOut, float fadeIn)
        {
            var preset = ScriptableObject.CreateInstance<SuppressPreset>();
            var so = new SerializedObject(preset);
            var targets = so.FindProperty("_targets");
            targets.arraySize = 1;
            targets.GetArrayElementAtIndex(0).FindPropertyRelative("Channel").objectReferenceValue = channel;
            targets.GetArrayElementAtIndex(0).FindPropertyRelative("TargetGain").floatValue = target;
            so.FindProperty("_fadeOut").floatValue = fadeOut;
            so.FindProperty("_fadeIn").floatValue = fadeIn;
            so.FindProperty("_curve").enumValueIndex = (int)FadeCurveType.Linear;
            so.ApplyModifiedPropertiesWithoutUndo();
            return preset;
        }

        private static void WriteCrossFade(SerializedProperty property, CrossFadeOptions options)
        {
            property.FindPropertyRelative("Duration").floatValue = options.Duration;
            property.FindPropertyRelative("Curve").enumValueIndex = (int)options.Curve;
            property.FindPropertyRelative("Mode").enumValueIndex = (int)options.Mode;
            property.FindPropertyRelative("Gap").floatValue = options.Gap;
            property.FindPropertyRelative("StartTime").enumValueIndex = (int)options.StartTime;
            property.FindPropertyRelative("RestartIfSame").boolValue = options.RestartIfSame;
            property.FindPropertyRelative("UseScaledTime").boolValue = options.UseScaledTime;
        }
    }
}

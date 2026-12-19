using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using UnityEditor;
using UnityEngine;

namespace Postive.SimpleSoundAssetManager.Tests
{
    public sealed class SoundDataTests
    {
        [Test]
        public void Migration_ConvertsV1RandomVolumeOnLoad()
        {
            var data = ScriptableObject.CreateInstance<SoundData>();
            data.ClearMigrationFlag();
            JsonUtility.FromJsonOverwrite(
                "{\"_volume\":1,\"_useRandomVolume\":true,\"_volumeRange\":{\"x\":0.6,\"y\":1.0},\"_dataVersion\":0}", data);
            Assert.That(data.BaseVolume, Is.EqualTo(0.8f).Within(0.0001f));
            Assert.That(data.VolumeVariance, Is.EqualTo(0.25f).Within(0.0001f));
            Assert.That(data.DataVersion, Is.EqualTo(SoundDataMigration.CurrentVersion));
            Assert.That(data.MigratedOnLoad, Is.True);
            Object.DestroyImmediate(data);
        }

        [Test]
        public void Migration_PreservesBothV1PitchEndpoints()
        {
            var data = ScriptableObject.CreateInstance<SoundData>();
            JsonUtility.FromJsonOverwrite(
                "{\"_dataVersion\":1,\"_useRandomPitch\":true,\"_pitchRange\":{\"x\":1.3,\"y\":0.5}}", data);
            Assert.That(data.Effects.Count, Is.EqualTo(1));
            var effect = (RandomPitchEffect)data.Effects[0];
            Assert.That(effect.Mode, Is.EqualTo(RandomPitchMode.Pitch));
            Assert.That(effect.Sample(data.BasePitch, 0f), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(effect.Sample(data.BasePitch, 1f), Is.EqualTo(1.3f).Within(0.0001f));
            Object.DestroyImmediate(data);
        }

        [Test]
        public void Migration_V2PrependsRandomEffectsOnceAndKeepsExistingEffects()
        {
            var data = TestSounds.Sound("old", effects: new SoundEffect[] { new StartDelayEffect(0.3f) });
            JsonUtility.FromJsonOverwrite(
                "{\"_dataVersion\":2,\"_pitch\":1.1,\"_pitchVarianceSemitones\":2.5,\"_volume\":0.6,\"_volumeVariance\":0.2}", data);
            data.OnAfterDeserialize();
            Assert.That(data.Effects.Count, Is.EqualTo(3));
            Assert.That(((RandomPitchEffect)data.Effects[0]).Mode, Is.EqualTo(RandomPitchMode.Semitones));
            Assert.That(((RandomVolumeEffect)data.Effects[1]).Mode, Is.EqualTo(RandomVolumeMode.Relative));
            Assert.That(data.Effects[2], Is.TypeOf<StartDelayEffect>());
            Assert.That(data.PitchVarianceSemitones, Is.EqualTo(2.5f));
            Assert.That(data.VolumeVariance, Is.EqualTo(0.2f));
            Assert.That(data.BasePitch, Is.EqualTo(1.1f));
            Assert.That(data.BaseVolume, Is.EqualTo(0.6f));
            using var so = new SerializedObject(data);
            Assert.That(so.FindProperty("_pitchVarianceSemitones").floatValue, Is.Zero);
            Assert.That(so.FindProperty("_volumeVariance").floatValue, Is.Zero);
            so.FindProperty("_effects").DeleteArrayElementAtIndex(0);
            so.ApplyModifiedPropertiesWithoutUndo();
            data.OnAfterDeserialize();
            Assert.That(data.PitchVarianceSemitones, Is.Zero);
            Assert.That(data.Pitch, Is.EqualTo(1.1f));
            Assert.That(data.Effects.Count, Is.EqualTo(2));
            Object.DestroyImmediate(data);
        }

        [Test]
        public void Migration_SkipsCurrentVersion()
        {
            var data = ScriptableObject.CreateInstance<SoundData>();
            data.ClearMigrationFlag();
            JsonUtility.FromJsonOverwrite(
                "{\"_volume\":0.3,\"_useRandomVolume\":true,\"_volumeRange\":{\"x\":0.6,\"y\":1.0},\"_dataVersion\":" +
                SoundDataMigration.CurrentVersion + "}", data);
            Assert.That(data.BaseVolume, Is.EqualTo(0.3f).Within(0.0001f));
            Assert.That(data.MigratedOnLoad, Is.False);
            Object.DestroyImmediate(data);
        }

        [Test]
        public void Clip_SkipsNullSlots()
        {
            var data = TestSounds.Sound("a");
            var so = new SerializedObject(data);
            var clips = so.FindProperty("_clips");
            var clip = clips.GetArrayElementAtIndex(0).objectReferenceValue;
            clips.arraySize = 3;
            clips.GetArrayElementAtIndex(0).objectReferenceValue = null;
            clips.GetArrayElementAtIndex(1).objectReferenceValue = clip;
            clips.GetArrayElementAtIndex(2).objectReferenceValue = null;
            so.ApplyModifiedPropertiesWithoutUndo();
            for (var i = 0; i < 20; i++) Assert.That(data.Clip, Is.SameAs(clip));
            Assert.That(data.ClipCount, Is.EqualTo(1));

            clips.GetArrayElementAtIndex(1).objectReferenceValue = null;
            so.ApplyModifiedPropertiesWithoutUndo();
            Assert.That(data.IsEmpty, Is.True);
            Assert.That(data.Clip, Is.Null);
        }

        [Test]
        public void Volume_UsesBaseAndVariance()
        {
            var data = TestSounds.Sound("a", volume: 0.5f, effects: new SoundEffect[]
                { new RandomVolumeEffect(RandomVolumeMode.Relative, 0.2f) });
            for (var i = 0; i < 50; i++) Assert.That(data.Volume, Is.InRange(0.4f, 0.6f));
        }

        [Test]
        public void CrossFadeOverride_IsReportedOnlyWhenEnabled()
        {
            var plain = TestSounds.Sound("a");
            Assert.That(plain.TryGetCrossFadeOverride(out _), Is.False);
            var custom = TestSounds.Sound("b", overrideCrossFade: new CrossFadeOptions { Duration = 0.3f });
            Assert.That(custom.TryGetCrossFadeOverride(out var options), Is.True);
            Assert.That(options.Duration, Is.EqualTo(0.3f));
        }

        [Test]
        public void SoundKeys_TreatNoneAndEmptyAsEmpty()
        {
            Assert.That(SoundKeys.IsEmpty(null), Is.True);
            Assert.That(SoundKeys.IsEmpty(""), Is.True);
            Assert.That(SoundKeys.IsEmpty(SoundKeys.None), Is.True);
            Assert.That(SoundKeys.IsEmpty("abc"), Is.False);
        }
    }
}

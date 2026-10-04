using NUnit.Framework;
using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Data;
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
        public void Migration_SkipsCurrentVersion()
        {
            var data = ScriptableObject.CreateInstance<SoundData>();
            data.ClearMigrationFlag();
            JsonUtility.FromJsonOverwrite(
                "{\"_volume\":0.3,\"_useRandomVolume\":true,\"_volumeRange\":{\"x\":0.6,\"y\":1.0},\"_dataVersion\":2}", data);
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
            var data = TestSounds.Sound("a", volume: 0.5f, volumeVariance: 0.2f);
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

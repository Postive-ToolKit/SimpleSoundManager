using Postive.SimpleSoundAssetManager.Runtime;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace Postive.SimpleSoundManager.Editor
{
    /// <summary>Saves SoundData entries that were converted from v1 while loading.</summary>
    [InitializeOnLoad]
    internal static class SoundDataMigrationSaver
    {
        static SoundDataMigrationSaver()
        {
            EditorApplication.delayCall += SaveMigratedData;
        }

        private static void SaveMigratedData()
        {
            var saved = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:SoundDB"))
            {
                var db = AssetDatabase.LoadAssetAtPath<SoundDB>(AssetDatabase.GUIDToAssetPath(guid));
                if (db == null) continue;
                foreach (var element in db.Elements)
                {
                    if (!(element is SoundData data) || !data.MigratedOnLoad) continue;
                    EditorUtility.SetDirty(data);
                    data.ClearMigrationFlag();
                    saved++;
                }
            }
            if (saved == 0) return;
            AssetDatabase.SaveAssets();
            Debug.Log($"[SimpleSoundManager] Saved {saved} SoundData entries migrated to data version {SoundDataMigration.CurrentVersion}.");
        }
    }
}

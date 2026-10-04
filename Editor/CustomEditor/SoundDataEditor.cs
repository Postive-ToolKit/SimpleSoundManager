using Postive.CategorizedDB.Editor.CustomEditors;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using UnityEditor;
using UnityEngine;

namespace Postive.SimpleSoundManager.Editor.CustomEditor
{
    [UnityEditor.CustomEditor(typeof(SoundData))]
    public class SoundDataEditor : CategoryScriptableObjectEditor
    {
        public override void ShowOtherProperties()
        {
            serializedObject.Update();
            var property = serializedObject.GetIterator();
            property.NextVisible(true);
            while (property.NextVisible(false))
            {
                if (property.name == "m_Script" || property.name == "_parentGUID" || property.name == "_name" || property.name == "_path") continue;
                EditorGUILayout.PropertyField(property, true);
            }
            serializedObject.ApplyModifiedProperties();
        }
    }
}

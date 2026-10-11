using System;
using Postive.CategorizedDB.Editor.CustomEditors;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using UnityEditor;
using UnityEngine;

namespace Postive.SimpleSoundManager.Editor.CustomEditor
{
    [UnityEditor.CustomEditor(typeof(SoundData))]
    public class SoundDataEditor : CategoryScriptableObjectEditor
    {
        private static readonly string[] Fields =
        {
            "_channel", "_mixer", "_clips", "_spacialBlend", "_volume", "_volumeVariance", "_pitch",
            "_pitchVarianceSemitones", "_loop", "_maxInstances", "_cooldown", "_overrideCrossFade"
        };

        public override void ShowOtherProperties()
        {
            EditorGUILayout.LabelField("Sound Settings", EditorStyles.boldLabel);
            var rect = EditorGUILayout.GetControlRect(false, 1);
            rect.height = 1;
            EditorGUI.DrawRect(rect, new Color(0.5f, 0.5f, 0.5f, 1));
            serializedObject.Update();
            foreach (var field in Fields) EditorGUILayout.PropertyField(serializedObject.FindProperty(field), true);
            if (serializedObject.FindProperty("_overrideCrossFade").boolValue)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("_crossFade"), true);
            if (serializedObject.FindProperty("_spacialBlend").floatValue > 0f)
                EditorGUILayout.PropertyField(serializedObject.FindProperty("SpatialSetting"), true);
            DrawEffects(serializedObject.FindProperty("_effects"));
            serializedObject.ApplyModifiedProperties();
        }

        private static void DrawEffects(SerializedProperty effects)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Effects", EditorStyles.boldLabel);
            for (var i = 0; i < effects.arraySize; i++)
            {
                var element = effects.GetArrayElementAtIndex(i);
                var title = element.managedReferenceValue != null
                    ? ObjectNames.NicifyVariableName(element.managedReferenceValue.GetType().Name)
                    : "(Missing type)";
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField(title, EditorStyles.miniBoldLabel);
                var remove = GUILayout.Button("Remove", GUILayout.Width(70));
                EditorGUILayout.EndHorizontal();
                if (remove)
                {
                    effects.DeleteArrayElementAtIndex(i);
                    break;
                }
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(element, GUIContent.none, true);
                EditorGUI.indentLevel--;
            }
            if (GUILayout.Button("Add Effect")) ShowAddMenu(effects.serializedObject, effects.propertyPath);
        }

        private static void ShowAddMenu(SerializedObject serializedObject, string path)
        {
            var menu = new GenericMenu();
            foreach (var type in TypeCache.GetTypesDerivedFrom<SoundEffect>())
            {
                if (type.IsAbstract || type.IsGenericTypeDefinition || type.GetConstructor(Type.EmptyTypes) == null) continue;
                var captured = type;
                menu.AddItem(new GUIContent(ObjectNames.NicifyVariableName(type.Name)), false, () =>
                {
                    serializedObject.Update();
                    var list = serializedObject.FindProperty(path);
                    var index = list.arraySize;
                    list.arraySize++;
                    list.GetArrayElementAtIndex(index).managedReferenceValue = Activator.CreateInstance(captured);
                    serializedObject.ApplyModifiedProperties();
                });
            }
            menu.ShowAsContext();
        }
    }
}

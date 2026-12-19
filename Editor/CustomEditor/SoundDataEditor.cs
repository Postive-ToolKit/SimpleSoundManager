using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Postive.CategorizedDB.Editor.CustomEditors;
using Postive.SimpleSoundAssetManager.Runtime.Attributes;
using Postive.SimpleSoundAssetManager.Runtime.Data;
using Postive.SimpleSoundAssetManager.Runtime.Effects;
using Postive.SimpleSoundAssetManager.Runtime.Mixing;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace Postive.SimpleSoundManager.Editor.CustomEditor
{
    [UnityEditor.CustomEditor(typeof(SoundData))]
    public class SoundDataEditor : CategoryScriptableObjectEditor
    {
        private static readonly string[] Fields =
        {
            "_channel", "_mixer", "_clips", "_spacialBlend", "_volume", "_pitch",
            "_loop", "_maxInstances", "_cooldown", "_overrideCrossFade"
        };

        public override void ShowOtherProperties()
        {
            EditorGUILayout.LabelField("Sound Settings", EditorStyles.boldLabel);
            var rect = EditorGUILayout.GetControlRect(false, 1);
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
                var effect = element.managedReferenceValue as SoundEffect;
                var enabled = element.FindPropertyRelative("_enabled");
                var title = effect == null ? "(Missing type)" : EffectName(effect.GetType());
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    var move = 0;
                    bool remove;
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (enabled != null)
                            enabled.boolValue = EditorGUILayout.Toggle(enabled.boolValue, GUILayout.Width(17));
                        GUILayout.Space(12);
                        element.isExpanded = EditorGUILayout.Foldout(element.isExpanded, title, true);
                        using (new EditorGUI.DisabledScope(i == 0))
                            if (GUILayout.Button("Up", EditorStyles.miniButtonLeft, GUILayout.Width(30))) move = -1;
                        using (new EditorGUI.DisabledScope(i == effects.arraySize - 1))
                            if (GUILayout.Button("Down", EditorStyles.miniButtonRight, GUILayout.Width(42))) move = 1;
                        remove = GUILayout.Button("Remove", EditorStyles.miniButton, GUILayout.Width(58));
                    }

                    if (remove || move != 0)
                    {
                        if (remove) effects.DeleteArrayElementAtIndex(i);
                        else effects.MoveArrayElement(i, i + move);
                        break;
                    }

                    if (element.isExpanded && effect != null)
                    {
                        using (new EditorGUI.DisabledScope(enabled != null && !enabled.boolValue))
                        using (new EditorGUI.IndentLevelScope())
                        {
                            if (effect is RandomPitchEffect) DrawPitch(element);
                            else if (effect is RandomVolumeEffect) DrawVolume(element);
                            else DrawFields(element);
                        }
                    }
                }
            }

            var button = EditorGUILayout.GetControlRect();
            if (EditorGUI.DropdownButton(button, new GUIContent("Add Effect"), FocusType.Keyboard))
                BuildMenu(effects.serializedObject.targetObject).DropDown(button);
        }

        private static void DrawPitch(SerializedProperty element)
        {
            var mode = element.FindPropertyRelative("_mode");
            EditorGUILayout.PropertyField(mode);
            var semitones = mode.intValue == (int)RandomPitchMode.Semitones;
            var amount = element.FindPropertyRelative(semitones ? "_semitones" : "_pitchAmount");
            EditorGUILayout.PropertyField(amount, new GUIContent(semitones ? "± Semitones" : "± Pitch", amount.tooltip));
            var pitch = element.serializedObject.FindProperty("_pitch").floatValue;
            float Sample(float t) => semitones
                ? RandomizedValues.Pitch(pitch, amount.floatValue, t)
                : RandomizedValues.LinearPitch(pitch, amount.floatValue, t);
            ShowRange(pitch, Sample(0f), Sample(1f));
        }

        private static void DrawVolume(SerializedProperty element)
        {
            var mode = element.FindPropertyRelative("_mode");
            EditorGUILayout.PropertyField(mode);
            var decibels = mode.intValue == (int)RandomVolumeMode.Decibels;
            var amount = element.FindPropertyRelative(decibels ? "_decibels" : "_variance");
            EditorGUILayout.PropertyField(amount, new GUIContent(decibels ? "± dB" : "± Fraction", amount.tooltip));
            var volume = element.serializedObject.FindProperty("_volume").floatValue;
            float Sample(float t) => decibels
                ? RandomizedValues.VolumeDecibels(volume, amount.floatValue, t)
                : RandomizedValues.Volume(volume, amount.floatValue, t);
            ShowRange(volume, Sample(0f), Sample(1f));
        }

        private static void ShowRange(float basis, float a, float b)
        {
            EditorGUILayout.LabelField($"At base {basis:0.###}    {Mathf.Min(a, b):0.###} – {Mathf.Max(a, b):0.###}",
                EditorStyles.miniLabel);
        }

        private static void DrawFields(SerializedProperty element)
        {
            var field = element.Copy();
            var end = field.GetEndProperty();
            if (!field.NextVisible(true)) return;
            while (!SerializedProperty.EqualContents(field, end) && field.depth > element.depth)
            {
                EditorGUILayout.PropertyField(field, true);
                if (!field.NextVisible(false)) break;
            }
        }

        private static string EffectName(Type type)
        {
            const string suffix = "Effect";
            var name = type.Name;
            if (name.EndsWith(suffix, StringComparison.Ordinal) && name.Length > suffix.Length)
                name = name.Substring(0, name.Length - suffix.Length);
            return ObjectNames.NicifyVariableName(name);
        }

        private static string MenuPath(Type type)
        {
            var path = type.GetCustomAttribute<SoundEffectMenuAttribute>()?.Path;
            return string.IsNullOrWhiteSpace(path) ? EffectName(type) : path;
        }

        private static GenericMenu BuildMenu(UnityEngine.Object owner)
        {
            var menu = new GenericMenu();
            var editorOnly = new HashSet<string>(CompilationPipeline.GetAssemblies(AssembliesType.Editor)
                .Where(a => (a.flags & UnityEditor.Compilation.AssemblyFlags.EditorAssembly) != 0)
                .Select(a => a.name));
            var groups = TypeCache.GetTypesDerivedFrom<SoundEffect>()
                .Where(t => !t.IsAbstract && !t.IsGenericType && t.IsDefined(typeof(SerializableAttribute), false)
                    && t.GetConstructor(Type.EmptyTypes) != null && !editorOnly.Contains(t.Assembly.GetName().Name))
                .GroupBy(MenuPath).OrderBy(g => g.Key, StringComparer.Ordinal);
            foreach (var group in groups)
            {
                foreach (var type in group.OrderBy(t => t.FullName, StringComparer.Ordinal))
                {
                    var label = group.Count() == 1 ? group.Key : $"{group.Key} ({type.FullName})";
                    menu.AddItem(new GUIContent(label), false, () => AddEffect(owner, type));
                }
            }
            return menu;
        }

        private static void AddEffect(UnityEngine.Object owner, Type type)
        {
            if (!owner) return;
            var effect = (SoundEffect)Activator.CreateInstance(type);
            using var serialized = new SerializedObject(owner);
            var list = serialized.FindProperty("_effects");
            var index = list.arraySize;
            list.arraySize++;
            var element = list.GetArrayElementAtIndex(index);
            element.managedReferenceValue = effect;
            element.isExpanded = true;
            serialized.ApplyModifiedProperties();
        }
    }
}

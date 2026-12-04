/* Author:          ezhex1991@outlook.com
 * CreateTime:      2020-04-16 14:28:07
 * Organization:    #ORGANIZATION#
 * Description:     
 */
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Presets;
using UnityEditorInternal;
using UnityEngine;

namespace EZhex1991.EZProjectSettings
{
    [CustomEditor(typeof(EZPresetManager))]
    public class EZPresetManagerInspector : Editor
    {
        private SerializedProperty m_ModelImporterPresetRules;
        private SerializedProperty m_TextureImporterPresetRules;
        private SerializedProperty m_AudioImporterPresetRules;

        private ReorderableList modelImporterPresetRuleList;
        private ReorderableList textureImporterPresetRuleList;
        private ReorderableList audioImporterPresetRuleList;

        private static readonly float subfoldersToggleWidth = 70f;

        private static readonly float applyButtonWidth = 60f;
        private static readonly float margin = 5f;

        private void OnEnable()
        {
            m_ModelImporterPresetRules = serializedObject.FindProperty("m_ModelImporterPresetRules");
            modelImporterPresetRuleList = new ReorderableList(serializedObject, m_ModelImporterPresetRules, true, true, true, true)
            {
                drawHeaderCallback = (rect) => DrawPresetRuleListHeader(rect, modelImporterPresetRuleList),
                drawElementCallback = (rect, index, isActive, isFocused) => DrawPresetRuleListElement(rect, index, modelImporterPresetRuleList, "UnityEditor.FBXImporter"),
            };

            m_TextureImporterPresetRules = serializedObject.FindProperty("m_TextureImporterPresetRules");
            textureImporterPresetRuleList = new ReorderableList(serializedObject, m_TextureImporterPresetRules, true, true, true, true)
            {
                drawHeaderCallback = (rect) => DrawPresetRuleListHeader(rect, textureImporterPresetRuleList),
                drawElementCallback = (rect, index, isActive, isFocused) => DrawPresetRuleListElement(rect, index, textureImporterPresetRuleList, typeof(TextureImporter).FullName),
            };
            m_AudioImporterPresetRules = serializedObject.FindProperty("m_AudioImporterPresetRules");
            audioImporterPresetRuleList = new ReorderableList(serializedObject, m_AudioImporterPresetRules, true, true, true, true)
            {
                drawHeaderCallback = (rect) => DrawPresetRuleListHeader(rect, audioImporterPresetRuleList),
                drawElementCallback = (rect, index, isActive, isFocused) => DrawPresetRuleListElement(rect, index, audioImporterPresetRuleList, typeof(AudioImporter).FullName),
            };
        }
        public override void OnInspectorGUI()
        {
            EZEditorGUIUtility.ScriptableObjectTitle(target as ScriptableObject, false);
            serializedObject.Update();

            EditorGUILayout.Space();
            // High risk: applies import settings and reimports all matching assets.
            // DrawApplyAllButton(m_ModelImporterPresetRules, "Model", "UnityEditor.FBXImporter");
            EZEditorGUIUtility.DoLayoutReorderableList(modelImporterPresetRuleList, "Model Import Rules");

            EditorGUILayout.Space();
            // High risk: applies import settings and reimports all matching assets.
            // DrawApplyAllButton(m_TextureImporterPresetRules, "Texture", typeof(TextureImporter).FullName);
            EZEditorGUIUtility.DoLayoutReorderableList(textureImporterPresetRuleList, "Texture Import Rules");

            EditorGUILayout.Space();
            // High risk: applies import settings and reimports all matching assets.
            // DrawApplyAllButton(m_AudioImporterPresetRules, "Audio", typeof(AudioImporter).FullName);
            EZEditorGUIUtility.DoLayoutReorderableList(audioImporterPresetRuleList, "Audio Import Rules");

            serializedObject.ApplyModifiedProperties();
        }

        private struct PendingRule
        {
            public Preset preset;
            public string folder;
            public bool includeSubfolders;
        }

        private static void DrawApplyAllButton(SerializedProperty rules, string label, string targetTypeName)
        {
            if (!GUILayout.Button($"Apply All {label} Import Rules")) return;
            var pending = new List<PendingRule>();
            for (int i = 0; i < rules.arraySize; i++)
            {
                SerializedProperty rule = rules.GetArrayElementAtIndex(i);
                Preset preset = rule.FindPropertyRelative("m_Preset").objectReferenceValue as Preset;
                string folder = AssetDatabase.GetAssetPath(rule.FindPropertyRelative("m_Folder").objectReferenceValue);
                if (preset == null || preset.GetTargetFullTypeName() != targetTypeName || !AssetDatabase.IsValidFolder(folder) ||
                    !(folder == "Assets" || folder.StartsWith("Assets/", StringComparison.Ordinal))) continue;
                pending.Add(new PendingRule { preset = preset, folder = folder,
                    includeSubfolders = rule.FindPropertyRelative("m_IncludeSubfolders").boolValue });
            }
            EditorApplication.delayCall += () => ApplyAllRules(pending, label, targetTypeName);
        }

        private static void ApplyAllRules(List<PendingRule> rules, string label, string targetTypeName)
        {
            var assignments = new Dictionary<string, Preset>(StringComparer.OrdinalIgnoreCase);
            foreach (PendingRule rule in rules)
            {
                if (rule.preset == null || !AssetDatabase.IsValidFolder(rule.folder)) continue;
                foreach (string guid in AssetDatabase.FindAssets("", new[] { rule.folder }))
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (assignments.ContainsKey(path) || AssetDatabase.IsValidFolder(path)) continue;
                    string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
                    if (!rule.includeSubfolders && !string.Equals(parent, rule.folder, StringComparison.OrdinalIgnoreCase)) continue;
                    AssetImporter importer = AssetImporter.GetAtPath(path);
                    bool matchesType = targetTypeName == "UnityEditor.FBXImporter" ? importer is ModelImporter :
                        targetTypeName == typeof(TextureImporter).FullName ? importer is TextureImporter : importer is AudioImporter;
                    if (matchesType) assignments.Add(path, rule.preset);
                }
            }

            if (assignments.Count == 0)
            {
                EditorUtility.DisplayDialog("Apply Import Rules", "No matching assets were found for valid rules.", "OK");
                return;
            }
            if (!EditorUtility.DisplayDialog("Apply Import Rules",
                $"Apply {label} import rules to {assignments.Count} existing asset(s) and reimport them? Import settings will be modified.",
                "Apply", "Cancel")) return;

            int queued = 0;
            int failed = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var assignment in assignments)
                {
                    EditorUtility.DisplayProgressBar("Apply Import Rules", assignment.Key, (float)(queued + failed) / assignments.Count);
                    try
                    {
                        AssetImporter importer = AssetImporter.GetAtPath(assignment.Key);
                        if (importer == null || assignment.Value == null || !assignment.Value.CanBeAppliedTo(importer) || !assignment.Value.ApplyTo(importer))
                        {
                            failed++;
                            Debug.LogWarning($"Could not apply preset to '{assignment.Key}'.");
                            continue;
                        }
                        AssetDatabase.WriteImportSettingsIfDirty(assignment.Key);
                        AssetDatabase.ImportAsset(assignment.Key, ImportAssetOptions.ForceUpdate);
                        queued++;
                    }
                    catch (Exception exception)
                    {
                        failed++;
                        Debug.LogError($"Failed to apply preset to '{assignment.Key}': {exception}");
                    }
                }
            }
            finally
            {
                try { AssetDatabase.StopAssetEditing(); }
                finally { EditorUtility.ClearProgressBar(); }
            }
            EditorUtility.DisplayDialog("Apply Import Rules", $"Settings applied and reimport requested: {queued}\nFailed to apply or request reimport: {failed}", "OK");
        }

        private static void DrawPresetRuleListHeader(Rect rect, ReorderableList list)
        {
            rect.y += 1;
            rect = EZEditorGUIUtility.CalcReorderableListHeaderRect(rect, list);
            float width = (rect.width - subfoldersToggleWidth - applyButtonWidth) * 0.5f;
            rect.width = width;
            EditorGUI.LabelField(rect, "Preset");
            rect.x += width;
            EditorGUI.LabelField(rect, "Folder");
            rect.x += width;
            rect.width = subfoldersToggleWidth;
            EditorGUI.LabelField(rect, "Subfolders");
        }
        private static void DrawPresetRuleListElement(Rect rect, int index, ReorderableList list, string targetTypeName)
        {
            SerializedProperty rule = list.serializedProperty.GetArrayElementAtIndex(index);
            SerializedProperty presetProperty = rule.FindPropertyRelative("m_Preset");
            SerializedProperty folderProperty = rule.FindPropertyRelative("m_Folder");
            SerializedProperty includeSubfoldersProperty = rule.FindPropertyRelative("m_IncludeSubfolders");

            rect.y += 1;
            rect.height = EditorGUIUtility.singleLineHeight;
            rect = EZEditorGUIUtility.DrawReorderableListIndex(rect, index, list);
            float width = (rect.width - subfoldersToggleWidth - applyButtonWidth) * 0.5f;
            rect.width = width - margin;

            Color guiColor = GUI.color;
            if (presetProperty.objectReferenceValue != null && (presetProperty.objectReferenceValue as Preset).GetTargetFullTypeName() != targetTypeName)
            {
                GUI.color = Color.red;
            }
            EditorGUI.PropertyField(rect, presetProperty, GUIContent.none);
            GUI.color = guiColor;

            rect.x += width;
            EditorGUI.PropertyField(rect, folderProperty, GUIContent.none);
            float toggleIndent = subfoldersToggleWidth * 0.5f - 7f;
            rect.x += width + toggleIndent;
            rect.width = subfoldersToggleWidth - toggleIndent;
            EditorGUI.PropertyField(rect, includeSubfoldersProperty, GUIContent.none);
            rect.x += rect.width;
            rect.width = applyButtonWidth;
            rect.y -= 2;
            rect.height += 4;
            Preset preset = presetProperty.objectReferenceValue as Preset;
            string folder = AssetDatabase.GetAssetPath(folderProperty.objectReferenceValue);
            bool valid = preset != null && preset.GetTargetFullTypeName() == targetTypeName && AssetDatabase.IsValidFolder(folder)
                && (folder == "Assets" || folder.StartsWith("Assets/", StringComparison.Ordinal));
            using (new EditorGUI.DisabledScope(!valid))
            {
                if (GUI.Button(rect, "Apply"))
                {
                    bool includeSubfolders = includeSubfoldersProperty.boolValue;
                    EditorApplication.delayCall += () => ApplyPresetToExistingAssets(preset, folder, includeSubfolders, targetTypeName);
                }
            }
        }

        private static void ApplyPresetToExistingAssets(Preset preset, string folder, bool includeSubfolders, string targetTypeName)
        {
            if (preset == null || !AssetDatabase.IsValidFolder(folder)) return;
            var paths = new List<string>();
            foreach (string guid in AssetDatabase.FindAssets("", new[] { folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path)) continue;
                string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
                if (!includeSubfolders && !string.Equals(parent, folder, StringComparison.OrdinalIgnoreCase)) continue;
                AssetImporter importer = AssetImporter.GetAtPath(path);
                bool matchesType = targetTypeName == "UnityEditor.FBXImporter" ? importer is ModelImporter :
                    targetTypeName == typeof(TextureImporter).FullName ? importer is TextureImporter : importer is AudioImporter;
                if (matchesType && preset.CanBeAppliedTo(importer)) paths.Add(path);
            }

            if (paths.Count == 0)
            {
                EditorUtility.DisplayDialog("Apply Importer Preset", "No matching assets were found in the selected folder.", "OK");
                return;
            }
            if (!EditorUtility.DisplayDialog("Apply Importer Preset",
                $"Apply '{preset.name}' to {paths.Count} existing asset(s) in '{folder}' and reimport them? Import settings will be modified.",
                "Apply", "Cancel")) return;

            int queued = 0;
            int failed = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                for (int i = 0; i < paths.Count; i++)
                {
                    string path = paths[i];
                    EditorUtility.DisplayProgressBar("Apply Importer Preset", path, (float)i / paths.Count);
                    try
                    {
                        AssetImporter importer = AssetImporter.GetAtPath(path);
                        if (importer == null || !preset.ApplyTo(importer))
                        {
                            failed++;
                            Debug.LogWarning($"Could not apply preset to '{path}'.");
                            continue;
                        }
                        AssetDatabase.WriteImportSettingsIfDirty(path);
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                        queued++;
                    }
                    catch (Exception exception)
                    {
                        failed++;
                        Debug.LogError($"Failed to apply preset to '{path}': {exception}");
                    }
                }
            }
            finally
            {
                try
                {
                    AssetDatabase.StopAssetEditing();
                }
                finally
                {
                    EditorUtility.ClearProgressBar();
                }
            }
            EditorUtility.DisplayDialog("Apply Importer Preset", $"Settings applied and reimport requested: {queued}\nFailed to apply or request reimport: {failed}", "OK");
        }
    }
}

/* Author:          ezhex1991@outlook.com
 * CreateTime:      2017-07-17 14:15:07
 * Organization:    #ORGANIZATION#
 * Description:     
 */
using System.IO;
using System;
using UnityEditor;
using UnityEngine;

namespace EZhex1991.EZProjectSettings
{
    public class EZAssetPostprocessor : AssetPostprocessor
    {
        public EZPresetManager presetManager { get { return EZPresetManager.Instance; } }

        public string dirPath { get { return Path.GetDirectoryName(assetPath); } }
        public string dirName { get { return dirPath.Substring(dirPath.LastIndexOf("/") + 1); } }
        public string fileName { get { return Path.GetFileName(assetPath); } }
        public string assetName { get { return Path.GetFileNameWithoutExtension(assetPath); } }

        private static bool Match(EZPresetManager.PresetRule rule, string assetPath)
        {
            if (rule == null || rule.folder == null) return false;
            string folderPath = AssetDatabase.GetAssetPath(rule.folder);
            if (!AssetDatabase.IsValidFolder(folderPath)) return false;
            string directory = Path.GetDirectoryName(assetPath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(directory)) return false;
            return string.Equals(directory, folderPath, StringComparison.OrdinalIgnoreCase) ||
                (rule.includeSubfolders && directory.StartsWith(folderPath + "/", StringComparison.OrdinalIgnoreCase));
        }
        private bool MatchAndApply(EZPresetManager.PresetRule[] presetRules, string targetTypeName)
        {
            if (presetRules == null) return false;
            foreach (var rule in presetRules)
            {
                if (rule == null || rule.preset == null) continue;
                if (rule.preset.GetTargetFullTypeName() != targetTypeName)
                {
                    Debug.LogError("Importer type mismatch in EZPresetManager");
                    continue;
                }
                if (Match(rule, assetPath))
                {
                    return rule.preset.ApplyTo(assetImporter);
                }
            }
            return false;
        }

        private void OnPreprocessTexture()
        {
            if (assetImporter.importSettingsMissing)
            {
                MatchAndApply(presetManager.textureImporterPresetRules, typeof(TextureImporter).FullName);
            }
        }
        private void OnPreprocessModel()
        {
            if (assetImporter.importSettingsMissing)
            {
                MatchAndApply(presetManager.modelImporterPresetRules, "UnityEditor.FBXImporter");
            }
        }
        private void OnPreprocessAudio()
        {
            if (assetImporter.importSettingsMissing)
            {
                MatchAndApply(presetManager.audioImporterPresetRules, typeof(AudioImporter).FullName);
            }
        }
    }
}

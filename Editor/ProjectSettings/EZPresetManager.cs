/* Author:          ezhex1991@outlook.com
 * CreateTime:      2020-04-16 10:44:29
 * Organization:    #ORGANIZATION#
 * Description:     
 */
using System;
using UnityEditor;
using UnityEditor.Presets;
using UnityEngine;

namespace EZhex1991.EZProjectSettings
{
    public class EZPresetManager : EZProjectSettingsSingleton<EZPresetManager>
    {
        [Serializable]
        public class PresetRule
        {
            [SerializeField]
            private Preset m_Preset;
            public Preset preset { get { return m_Preset; } }
            [SerializeField]
            private DefaultAsset m_Folder;
            public DefaultAsset folder { get { return m_Folder; } }
            [SerializeField]
            private bool m_IncludeSubfolders;
            public bool includeSubfolders { get { return m_IncludeSubfolders; } }

        }

        [SerializeField]
        private PresetRule[] m_ModelImporterPresetRules;
        public PresetRule[] modelImporterPresetRules { get { return m_ModelImporterPresetRules; } }

        [SerializeField]
        private PresetRule[] m_TextureImporterPresetRules;
        public PresetRule[] textureImporterPresetRules { get { return m_TextureImporterPresetRules; } }

        [SerializeField]
        private PresetRule[] m_AudioImporterPresetRules;
        public PresetRule[] audioImporterPresetRules { get { return m_AudioImporterPresetRules; } }
    }
}

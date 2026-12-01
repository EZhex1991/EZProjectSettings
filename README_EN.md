# EZProjectSettings

[中文](README.md)

EZProjectSettings provides project settings extensions for the Unity Editor.

Minimum supported Unity version: `2020.3.x`.

Open the settings from `Edit > Project Settings > EZProjectSettings`.

## Settings

- `EZPresetManager`: Folder-based importer Preset rules with batch application to existing assets.
- `EZGraphicsSettings`: A convenient interface for managing Always Included Shaders in Graphics Settings.

### EZPresetManager

Configure Preset rules for Model, Texture, and Audio importers, including a folder and whether to include its subfolders. On the initial import of a new asset, the first matching rule in list order is applied. Each rule's `Apply` button can apply the Preset to matching existing assets in the folder and reimport them.

When upgrading from an older version, recreate the rules in `EZPresetManager`; the old settings are not migrated automatically.

### EZGraphicsSettings

Provides tools for managing Always Included Shaders, including searching project shaders and adding or removing them from the list.

![EZGraphicsSettings](Documentation~/Images/EZGraphicSettings.png)

## Directory Structure

```text
EZProjectSettings/
├── README.md — Chinese module documentation.
├── README_EN.md — English module documentation.
├── Documentation~/Images/ — README and sample images.
└── Editor/
    ├── EZProjectSettingsProviders.cs — Registers Project Settings providers.
    ├── EZhex1991.EZProjectSettings.Editor.asmdef — Defines the editor assembly.
    ├── Common/
    │   ├── EZEditorGUIUtility.cs — Common GUI helpers for settings inspectors.
    │   └── EZEditorUtility.cs — Editor resource query helpers for settings.
    └── ProjectSettings/
        ├── _EZProjectSettings.cs — Base implementation for loading and saving project settings singletons.
        ├── EZPresetManager.cs — Asset importer Preset rule configuration.
        ├── EZPresetManagerInspector.cs — Inspector for Preset rule configuration.
        ├── EZAssetPostprocessor.cs — Automatically applies asset importer Presets.
        └── EZGraphicsSettings.cs — Graphics settings in Project Settings.
```

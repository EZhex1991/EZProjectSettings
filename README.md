# EZProjectSettings

[English](README_EN.md)

EZProjectSettings 是 Unity 编辑器的项目设置扩展。

最低支持 Unity 版本：`2020.3.x`。

设置面板位于 `Edit > Project Settings > EZProjectSettings`。

## 设置

- `EZPresetManager`：按目录配置资源导入 Preset，并支持对已有资源批量应用。
- `EZGraphicsSettings`：提供更加方便的界面管理 Graphics Settings 中的 Always Included Shaders。

### EZPresetManager

为 Model、Texture 和 Audio Importer 分别配置 Preset、作用目录及是否包含子目录。新资源首次导入时，按列表顺序应用第一条匹配规则；列表中的 `Apply` 按钮可对该目录中已有的同类型资源批量应用 Preset 并重新导入。

从旧版升级时需要在 `EZPresetManager` 中重新配置规则；旧设置不会自动迁移。

### EZGraphicsSettings

提供管理 Always Included Shaders 的工具，可以从项目中搜索并添加 Shader，也可以移除已包含的 Shader。

![EZGraphicsSettings](Documentation~/Images/EZGraphicSettings.png)

## 目录结构

```text
EZProjectSettings/
├── README.md — 模块说明文档。
├── README_EN.md — English module documentation.
├── Documentation~/Images/ — README 和示例图片。
└── Editor/
    ├── EZProjectSettingsProviders.cs — 注册 Project Settings Providers。
    ├── EZhex1991.EZProjectSettings.Editor.asmdef — 定义编辑器程序集。
    ├── Common/
    │   ├── EZEditorGUIUtility.cs — 提供设置 Inspector 使用的通用 GUI 辅助方法。
    │   └── EZEditorUtility.cs — 提供设置 Inspector 使用的编辑器资源查询方法。
    └── ProjectSettings/
        ├── _EZProjectSettings.cs — 项目设置单例的加载和保存基础实现。
        ├── EZPresetManager.cs — 资源导入器 Preset 规则配置。
        ├── EZPresetManagerInspector.cs — Preset 规则配置 Inspector。
        ├── EZAssetPostprocessor.cs — 自动应用资源导入 Preset。
        └── EZGraphicsSettings.cs — Project Settings 中的 Graphics 设置。
```

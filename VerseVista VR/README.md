# VerseVista VR Client

`VerseVista VR` 是 VerseVista 的 Unity 客户端工程，负责场景、交互、内容展示和 VR 学习体验。

## 环境要求

- Unity `2022.3.27f1`
- Windows 开发环境
- 可访问 Unity Package Manager 依赖源

## 打开项目

1. 使用 Unity Hub 安装 `2022.3.27f1`
2. 通过 Unity Hub 打开 `VerseVista VR/`
3. 等待 HDRP 与 Tilia 相关依赖完成解析

## 公开版额外说明

- 公开版已移除原有本地绝对路径包依赖 `io.extendreality.tilia.unityui`
- 如果你需要完整还原原始 UI 交互，请手动安装兼容版本的 `Tilia.UnityUI`
- 由于公开版移除了部分授权不明的音频资源，相关场景可能出现缺失音频引用

## 关键目录

- `Assets/Scene/`：主场景与预加载场景
- `Assets/Poetry/`：诗词内容与交互脚本
- `Assets/Scripts/`：项目脚本
- `Packages/manifest.json`：Unity 包依赖
- `ProjectSettings/ProjectVersion.txt`：固定 Unity 版本

## 已知限制

- 本仓库不提供 Unity 自动构建工作流
- 若缺少可选私有或第三方依赖，项目可能需要手动补齐后才能完整运行

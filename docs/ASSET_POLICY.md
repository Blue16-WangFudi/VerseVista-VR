# Asset Policy

## 代码与资源的许可边界

- 根目录 `LICENSE` 仅适用于本仓库中由 VerseVista 团队贡献的代码与文档
- Unity 工程内的第三方模型、贴图、字体、音频和插件资源可能仍受其原始许可证约束
- 如果资源无法确认具备公开重分发权限，则不会被纳入公开基线

## 本次公开整理的处理原则

- 移除硬编码密钥与本地私有依赖
- 移除无法确认重分发权限的显式第三方音频资源
- 保留代码层面的资源引用说明，由使用者自行补齐合法资源
- 对已携带许可证文件的第三方内容，继续保留其原始许可证上下文

## 已从公开基线移除的内容

以下音频文件因文件名直接指向第三方分发平台，当前未附带可验证的公开重分发授权说明，已从公开版基线移除：

- `VerseVista VR/Assets/Audio/农庄3_ 夏日的午后(Farmstead 3_ Summer_爱给网_aigei_com.mp3`
- `VerseVista VR/Assets/Audio/清晨 山林吧_爱给网_aigei_com.mp3`
- `VerseVista VR/Assets/Audio/点击按钮-叮咚-游戏提示音_系统提示音(Button54)_爱给网_aigei_com.wav`
- `VerseVista VR/Assets/Audio/点击按钮-游戏ui(Button32)_爱给网_aigei_com.wav`
- `VerseVista VR/Assets/Audio/风草飘渺微风(Wind grass wispy breeze_爱给网_aigei_com.wav`

## Unity 依赖说明

`io.extendreality.tilia.unityui` 原先通过本地 `file:` 路径引用，不适合作为公开仓库基线。公开版已移除此绝对路径依赖，并将其改为文档化前置条件。

## 贡献建议

如果你准备提交新资源：

- 确认来源与授权
- 在 PR 描述中说明许可证或使用依据
- 避免提交来源不明的抓取资源、商用音频包或私有素材

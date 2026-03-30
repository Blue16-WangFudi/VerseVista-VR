# VerseVista

VerseVista is a monorepo for an immersive Chinese poetry learning experience built with a Unity VR client and a Flask-based AI voice backend.

本仓库整理为适合公开托管的开源项目形态，包含：

- `VerseVista VR/`：Unity 2022.3.27f1 客户端，负责 VR 场景、交互与内容呈现
- `VerseVistaServer/`：Flask 服务端，负责语音识别、文本生成、语音合成与用户识别流程编排

## 项目概览

VerseVista 面向中文古诗词学习场景，尝试将 VR 场景漫游、语音输入、LLM 对话和 TTS/ASR 能力结合到统一体验中。

当前公开版重点在于：

- 保留核心工程结构与源码
- 提供最小可复现的本地运行说明
- 去除硬编码凭证和本地绝对路径依赖
- 补齐 README、Issue/PR 模板、贡献规范与基础 CI

## 仓库结构

```text
.
|-- VerseVista VR/          # Unity VR client
|-- VerseVistaServer/       # Flask backend
|-- docs/                   # Open-source notes and asset policy
`-- .github/                # Community templates and CI workflows
```

## 技术栈

- Unity 2022.3.27f1
- HDRP
- VRTK / Tilia ecosystem
- Python 3.10
- Flask
- requests
- numpy
- scikit-learn
- websocket-client

## 快速开始

### 1. 服务端

```bash
cd VerseVistaServer
python -m venv .venv
.venv\Scripts\activate
pip install -r requirements.txt
copy .env.example .env
python app.py
```

需要配置以下环境变量：

- `VIVO_APP_ID`
- `VIVO_APP_KEY`

未配置真实密钥时，项目可以完成导入与基础静态检查，但调用外部 AI/语音接口会失败。

更详细说明见 [VerseVistaServer/README.md](./VerseVistaServer/README.md)。

### 2. Unity 客户端

1. 使用 Unity Hub 安装 `Unity 2022.3.27f1`
2. 打开 `VerseVista VR/`
3. 等待 Package Manager 解析依赖
4. 如需完整 UI 体验，按客户端说明手动补齐 `io.extendreality.tilia.unityui`

更详细说明见 [VerseVista VR/README.md](./VerseVista%20VR/README.md)。

## 开源版限制

- 代码遵循 MIT License
- 部分第三方资源不随代码一并按 MIT 授权
- 已移除明确无法确认公开重分发权的音频资源
- Unity 工程中原有本地 `file:` 包依赖已从公开基线移除，需要手动安装替代包
- 本仓库不包含 Unity 自动打包工作流，仅提供服务端与文档的基础 CI

资源与许可说明见 [docs/ASSET_POLICY.md](./docs/ASSET_POLICY.md)。

## 贡献

欢迎提交 issue、文档修正和代码改进。开始贡献前请先阅读：

- [CONTRIBUTING.md](./CONTRIBUTING.md)
- [CODE_OF_CONDUCT.md](./CODE_OF_CONDUCT.md)
- [SECURITY.md](./SECURITY.md)

## License

代码部分使用 MIT License，详见 [LICENSE](./LICENSE)。

Code in this repository is released under the MIT License. Third-party assets may remain subject to their original licenses or may be excluded from the public baseline when redistribution is unclear.

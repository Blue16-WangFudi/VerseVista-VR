# VerseVista Server

`VerseVistaServer` 是 VerseVista 的 Flask 服务端，负责语音识别、文本生成、文本向量计算、说话人识别和语音合成流程。

## 运行要求

- Python 3.10
- 可访问对应第三方 AI/语音服务
- 已配置环境变量：
  - `VIVO_APP_ID`
  - `VIVO_APP_KEY`

## 安装

```bash
python -m venv .venv
.venv\Scripts\activate
pip install -r requirements.txt
copy .env.example .env
```

## 启动

```bash
python app.py
```

默认使用 Flask 内建开发服务器启动。

## 主要接口

- `POST /api/voice/login`
- `POST /api/voice/transcription`
- `POST /api/chat/generate-response`
- `POST /api/voice/generate-response`
- `POST /api/voice/synthesize`

## 开发说明

- 凭证不再写死在源码中，统一通过环境变量读取
- `cache/` 用于本地运行时音频缓存，不纳入版本控制
- `app_old.py` 保留为历史实现参考，不作为当前入口

## 已知限制

- 未配置真实密钥时，导入与基础 smoke check 可以通过，但运行调用外部接口的请求会失败
- 该服务目前更接近演示型后端，尚未补充完整的生产级异常处理与部署配置

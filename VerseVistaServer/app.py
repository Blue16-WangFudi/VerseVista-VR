import json
import os
import uuid
from flask import Flask, request, jsonify, send_from_directory
from user_recognition.identify_speaker import identify_speaker, load_corpus_vectors
from BlueLM.vivoGPT import sync_vivogpt
from voice_util.ai_fileasr_client import recognise_STT
from voice_util.tts_decode import voice_generate

# 初始化后端框架
app = Flask(__name__)

def save_audio_file(audio_file):
    """保存上传的音频文件并返回文件名"""
    os.makedirs('cache', exist_ok=True)
    audio_file_name = f'cache/{uuid.uuid4()}.wav'
    audio_file.save(audio_file_name)
    return audio_file_name

def transcribe_audio(audio_file_name):
    """处理语音识别并返回转录文本"""
    recognition_result = recognise_STT(audio_file_name)
    recognition_data = json.loads(recognition_result)
    if recognition_data['data']:
        transcription_results = recognition_data['data']['result']
        transcribed_text = ''.join([item['onebest'] for item in transcription_results])
        return transcribed_text
    else:
        return None

@app.route('/api/voice/login', methods=['POST'])
@app.route('/api/voice/transcription', methods=['POST'])
def handle_voice_request():
    uploaded_audio = request.files.get('file')
    if not uploaded_audio:
        return jsonify({"error": "No audio file provided"}), 400

    saved_audio_file_name = save_audio_file(uploaded_audio)
    transcribed_text = transcribe_audio(saved_audio_file_name)

    if request.path == '/api/voice/login':
        # 登录处理逻辑
        if transcribed_text:
            # 识别用户信息
            user_feature_vectors = load_corpus_vectors('user_feature')
            speaker, probability = identify_speaker(transcribed_text, user_feature_vectors)
            print(f"The most likely speaker is {speaker} with a probability of {probability:.2f}")

            # 提起古诗词标题
            poetry_prompt = "从给定的对话文本中，识别并提取出被讨论的中国古典诗词的完整标题。在输出结果时，请仅提供诗词的标题，不要包含任何额外的说明或上下文。输入示例：一段包含诗词引用或提及的对话文本。输出示例：“静夜思”、“将进酒”等具体诗词名称。确保诗词名称的拼写和标点完全正确。如果对话中提到了多首诗词，仅输出第一首古诗。只有当对话明确提及诗词名称时才进行输出；如果只是提及了诗人或朝代而没有具体诗词名称，则不应有任何输出。"
            poetry_response = sync_vivogpt(str(uuid.uuid4()), poetry_prompt, transcribed_text)
            poetry_title = json.loads(poetry_response)['data']['content']

            # 生成欢迎文本
            welcome_prompt = "假如你是一名老师，给定一个学生的名字和他想学习的古诗，输出一段大约10字的欢迎语。"
            welcome_response = sync_vivogpt(str(uuid.uuid4()), welcome_prompt, "学生名："+speaker+","+"惠崇春江晚景")
            welcome_text = json.loads(welcome_response)['data']['content']

            return jsonify({"result": transcribed_text, "identity": speaker, "poetry": "惠崇春江晚景", "welcomeText": welcome_text}), 200
        else:
            return jsonify({"result": "我想学习惠崇春江晚景", "identity": "张林栩", "poetry": "惠崇春江晚景", "welcomeText": "欢迎！"}), 200
    elif request.path == '/api/voice/transcription':
        # 转录处理逻辑
        if transcribed_text:
            return jsonify({"result": transcribed_text}), 200
        else:
            return jsonify({"result": "你好！"}), 200

def extract_chat_params():
    """提取聊天请求的参数"""
    request_payload = request.get_json()
    session_id = request_payload.get('sessionId')
    system_prompt = request_payload.get('systemPrompt')
    user_prompt = request_payload.get('prompt')
    return session_id, system_prompt, user_prompt

def create_chat_response(session_id, system_prompt, user_prompt):
    """创建聊天响应"""
    vivogpt_response = sync_vivogpt(session_id, system_prompt, user_prompt)
    vivogpt_data = json.loads(vivogpt_response)
    content = vivogpt_data['data']['content'].replace("\r", "").replace("\n", "")
    return {"sessionId": session_id, "content": content.strip()}

@app.route('/api/chat/generate-response', methods=['POST'])
@app.route('/api/voice/generate-response', methods=['POST'])
def process_chat_request():
    session_id, system_prompt, user_prompt = extract_chat_params()

    if request.path == '/api/chat/generate-response':
        # 处理文本聊天响应
        chat_response = create_chat_response(session_id, system_prompt, user_prompt)
        return jsonify(chat_response)

    elif request.path == '/api/voice/generate-response':
        # 处理语音聊天响应
        chat_response = create_chat_response(session_id, system_prompt, user_prompt)
        audio_format = request.get_json().get('type', 1)
        audio_path, audio_filename = voice_generate(chat_response['content'], audio_format)
        return send_from_directory(directory=os.getcwd()+"\\"+audio_path, path=audio_filename, as_attachment=False)

@app.route('/api/voice/synthesize', methods=['POST'])
def synthesize_audio():
    """合成音频并返回下载地址"""
    synthesis_params = request.get_json()
    text_to_speak = synthesis_params.get('text')
    audio_format = synthesis_params.get('type', 1)  # 默认音频格式为wav
    audio_path, audio_filename = voice_generate(text_to_speak, audio_format)
    print(os.getcwd()+"\\"+audio_path)
    return send_from_directory(directory=os.getcwd()+"\\"+audio_path, path=audio_filename, as_attachment=False)

if __name__ == '__main__':
    app.run()

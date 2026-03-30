'''
旧版后端代码，请使用新版本。
'''

import json
import uuid
from flask import Flask, request, jsonify, send_from_directory
from user_recognition.identify_speaker import identify_speaker, load_corpus_vectors
from BlueLM.vivoGPT import sync_vivogpt
from voice_util.ai_fileasr_client import recognise_STT
from voice_util.tts_decode import voice_generate

app = Flask(__name__)
# 提交一个json，{file:文件binary}，这个接口是登录用的
@app.route('/api/voice/login', methods=['POST'])  #/api/voice_util/recognise
def voice_login():
    # 先获取音频文件
    file = request.files.get('file')
    file_name = 'cache/' + str(uuid.uuid4()) + ".wav"
    file.save(file_name)  # 将文件保存为1.jpg在服务器端
    res = recognise_STT(file_name)
    # 将JSON字符串转换为Python字典
    data_dict = json.loads(res)
    # 先判断一下报错没有（报错一般是识别结果为空）实验室调试不能发出声音，因此采用这个方式
    if (data_dict['data'] != ''):
        # 提取'data'字典中的'result'列表
        result_list = data_dict['data']['result']
        # 使用列表推导式和join方法拼接所有'onebest'字段
        transcribed_text = ''.join([item['onebest'] for item in result_list])
        corpus_vectors = load_corpus_vectors('user_feature')
        most_likely_speaker, probability = identify_speaker(transcribed_text, corpus_vectors)
        print(f"The most likely speaker is {most_likely_speaker} with a probability of {probability:.2f}")

        systemPrompt = "从给定的对话文本中，识别并提取出被讨论的中国古典诗词的完整标题。在输出结果时，请仅提供诗词的标题，不要包含任何额外的说明或上下文。输入示例：一段包含诗词引用或提及的对话文本。输出示例：“静夜思”、“将进酒”等具体诗词名称。确保诗词名称的拼写和标点完全正确。如果对话中提到了多首诗词，仅输出第一首古诗。只有当对话明确提及诗词名称时才进行输出；如果只是提及了诗人或朝代而没有具体诗词名称，则不应有任何输出。";
        # 确定用户信息后判断其对应的古诗词内容并返回
        response = sync_vivogpt(str(uuid.uuid4()), systemPrompt, transcribed_text)
        # 解析JSON字符串
        poetry_title = json.loads(response)['data']['content']

        systemPrompt = "假如你是一名老师，给定一个学生的名字和他想学习的古诗，输出一段大约10字的欢迎语。"
        # 确定用户信息后判断其对应的古诗词内容并返回
        response = sync_vivogpt(str(uuid.uuid4()), systemPrompt, transcribed_text)
        # 解析JSON字符串
        welcome_text = json.loads(response)['data']['content']
        poetry_title="惠崇春江晚景"
        return jsonify({"result": transcribed_text, "identity": most_likely_speaker,"poetry":poetry_title,"welcomeText":welcome_text}), 200
    else:
        return jsonify({"result": "我想学习惠崇春江晚景", "identity": "张林栩","poetry":"惠崇春江晚景","welcomeText":"欢迎！"}), 200


# 提交一个json，{file:文件binary}，这个接口是返回转换后的文字的，如果实时对话请采用WebSocket请求
@app.route('/api/voice/transcription', methods=['POST'])  # /api/voice_util/text
def voice_transcription():
    # 先获取音频文件
    file = request.files.get('file')
    file_name = 'cache/' + str(uuid.uuid4()) + ".wav"
    file.save(file_name)  # 将文件保存为1.jpg在服务器端
    res = recognise_STT(file_name)
    # 将JSON字符串转换为Python字典
    data_dict = json.loads(res)
    # 先判断一下报错没有（报错一般是识别结果为空）实验室调试不能发出声音，因此采用这个方式
    if (data_dict['data'] != ''):
        # 提取'data'字典中的'result'列表
        result_list = data_dict['data']['result']
        # 使用列表推导式和join方法拼接所有'onebest'字段
        transcribed_text = ''.join([item['onebest'] for item in result_list])
        return jsonify({"result": transcribed_text}), 200
    else:
        return jsonify({"result": "你好！"}), 200

@app.route('/api/chat/generate-response', methods=['POST'])  # /api/chat/vivoGPT
# 需要什么参数？systemPrompt（身份prompt）、对话(sessionId)，返回补全的语句
def chat_generate_response():
    # 解析前端发送的JSON数据
    data = request.get_json()
    # 访问JSON中的参数
    sessionId = data.get('sessionId')
    systemPrompt = data.get('systemPrompt')
    prompt = data.get('prompt')
    response = sync_vivogpt(sessionId, systemPrompt, prompt)
    # 解析JSON字符串
    result = json.loads(response)

    # 从原始数据中提取sessionId和content
    sessionId = result['data']['sessionId']
    content = result['data']['content']

    # 创建新的字典，包含sessionId和content
    new_data = {"sessionId": sessionId, "content": content.replace("\r", "").replace("\n", "")}

    # 将新字典转换为JSON字符串
    new_json_text = json.dumps(new_data)
    return new_json_text


# 给定text，合成音频同时返回下载地址
@app.route('/api/voice/synthesize', methods=['POST'])  # /api/voice_util/convertTextToSpeech
def voice_synthesize():
    # 解析前端发送的JSON数据
    data = request.get_json()
    # 访问JSON中的参数
    text = data.get('text')
    type = data.get('type')

    wav_file_path, wave_file_name = voice_generate(text, type)
    return send_from_directory(directory=wav_file_path, path=wave_file_name, as_attachment=False)

# 提交参数如正常的chat，但是这个接口能直接返回音频，用于加快对话速度
@app.route('/api/voice/generate-response', methods=['POST'])
def voice_generate_response():
    # 解析前端发送的JSON数据
    data = request.get_json()
    # 访问JSON中的参数
    sessionId = data.get('sessionId')
    systemPrompt = data.get('systemPrompt')
    prompt = data.get('prompt')
    type = data.get('type', 1)  # 默认类型为wav

    # 获取vivoGPT的响应
    response = sync_vivogpt(sessionId, systemPrompt, prompt)
    result = json.loads(response)

    # 从原始数据中提取sessionId和content
    sessionId = result['data']['sessionId']
    content = result['data']['content']

    # 创建新的字典，包含sessionId和content
    new_data = {"sessionId": sessionId, "content": content.replace("\r", "").replace("\n", "")}

    # 将新字典转换为JSON字符串
    new_json_text = json.dumps(new_data)

    # 使用vivoGPT返回的内容合成语音
    wav_file_path, wave_file_name = voice_generate(content, type)

    # 返回合成语音的文件
    return send_from_directory(directory=wav_file_path, path=wave_file_name, as_attachment=False)

if __name__ == '__main__':
    app.run()
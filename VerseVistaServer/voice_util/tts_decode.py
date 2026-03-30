# -*- coding: utf-8 -*-
import io
import os
import uuid
import wave

from config import require_vivo_credentials
from voice_util.tts_examples import AueType, TTS


class ShortTTS(object):
    vivoHelper = "vivoHelper"
    yunye = "yunye"
    wanqing = "wanqing"
    xiaofu = "xiaofu"
    yige_child = "yige_child"
    yige = "yige"
    yiyi = "yiyi"
    xiaoming = "xiaoming"


class LongTTS(object):
    x2_vivoHelper = "x2_vivoHelper"
    x2_yige = "x2_yige"
    x2_yige_news = "x2_yige_news"
    x2_yunye = "x2_yunye"
    x2_yunye_news = "x2_yunye_news"
    x2_M02 = "x2_M02"
    x2_M05 = "x2_M05"
    x2_M10 = "x2_M10"
    x2_F163 = "x2_F163"
    x2_F25 = "x2_F25"
    x2_F22 = "x2_F22"
    x2_F82 = "x2_F82"


def pcm2wav(pcmdata: bytes, channels=1, bits=16, sample_rate=24000):
    if bits % 8 != 0:
        raise ValueError("bits % 8 must == 0. now bits:" + str(bits))
    io_fd = io.BytesIO()
    wavfile = wave.open(io_fd, 'wb')
    wavfile.setnchannels(channels)
    wavfile.setsampwidth(bits // 8)
    wavfile.setframerate(sample_rate)
    wavfile.writeframes(pcmdata)
    wavfile.close()
    io_fd.seek(0)
    return io_fd


def voice_generate(text, type):
    app_id, app_key = require_vivo_credentials()
    os.makedirs('cache', exist_ok=True)
    input_params = {
        'app_id': app_id,
        'app_key': app_key,
        'engineid': 'short_audio_synthesis_jovi'
    }
    tts = TTS(**input_params)
    tts.open()
    pcm_buffer = tts.gen_radio(aue=AueType.PCM, vcn="yunye", text=text)
    wav_io = pcm2wav(pcm_buffer)
    file_name = str(uuid.uuid4()) + '.wav'
    file_path = 'cache/'
    with open(file_path + file_name, 'wb') as fd:
        fd.write(wav_io.read())
    return file_path, file_name

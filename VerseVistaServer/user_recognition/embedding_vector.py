#!/usr/bin/env python
# encoding: utf-8

import requests

from auth.auth_util import gen_sign_headers
from config import require_vivo_credentials

DOMAIN = 'api-ai.vivo.com.cn'
URI = '/embedding-model-api/predict/batch'
METHOD = 'POST'


def calc_text_vector(text):
    app_id, app_key = require_vivo_credentials()
    params = {}
    post_data = {
        "model_name": "m3e-base",
        "sentences": [text]
    }
    headers = gen_sign_headers(app_id, app_key, METHOD, URI, params)

    url = f'https://{DOMAIN}{URI}'
    response = requests.post(url, json=post_data, headers=headers)
    if response.status_code == 200:
        return response.json()

    print(response.status_code, response.text)
    return None

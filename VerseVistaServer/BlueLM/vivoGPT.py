# encoding: utf-8
import time
import uuid

import requests

from auth.auth_util import gen_sign_headers
from config import require_vivo_credentials

URI = '/vivogpt/completions'
DOMAIN = 'api-ai.vivo.com.cn'
METHOD = 'POST'


def sync_vivogpt(sessionId, system_prompt, prompt, temperature=0.95):
    app_id, app_key = require_vivo_credentials()
    params = {
        'requestId': str(uuid.uuid4())
    }
    print('requestId:', params['requestId'])

    data = {
        'prompt': prompt,
        'model': 'vivo-BlueLM-TB',
        'sessionId': sessionId,
        'systemPrompt': system_prompt,
        'extra': {
            'temperature': temperature
        }
    }
    headers = gen_sign_headers(app_id, app_key, METHOD, URI, params)
    headers['Content-Type'] = 'application/json'

    start_time = time.time()
    url = f'https://{DOMAIN}{URI}'
    response = requests.post(url, json=data, headers=headers, params=params)

    if response.status_code == 200:
        res_obj = response.json()
        print(f'response:{res_obj}')
        if res_obj['code'] == 0 and res_obj.get('data'):
            content = res_obj['data']['content']
            print(f'final content:\n{content}')
    else:
        print(response.status_code, response.text)
    end_time = time.time()
    timecost = end_time - start_time
    print('request time: %.2fs' % timecost)
    return response.text

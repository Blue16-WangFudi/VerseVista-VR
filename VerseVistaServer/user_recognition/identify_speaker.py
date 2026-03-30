import os
import numpy as np
from sklearn.metrics.pairwise import cosine_similarity
from user_recognition import embedding_vector


def load_corpus_vectors(directory):
    corpus_vectors = {}
    for filename in os.listdir(directory):
        if filename.endswith('.txt'):
            person_name = os.path.splitext(filename)[0]
            with open(os.path.join(directory, filename), 'r', encoding='utf-8') as file:
                text = file.read()
                text_vector = embedding_vector.calc_text_vector(text)['data']
                corpus_vectors[person_name] = np.array(text_vector)
    return corpus_vectors

def get_text_vector(text):
    return np.array(embedding_vector.calc_text_vector(text)['data'])

def identify_speaker(input_text, corpus_vectors):
    '''
    通过文本向量的方式判断用户信息
    :param input_text: 输入文本
    :param corpus_vectors: 所有用户文本向量
    :return: 最相似用户，相似置信度
    '''
    input_vector = get_text_vector(input_text)
    max_similarity = -1
    most_likely_speaker = None

    for person, vector in corpus_vectors.items():
        similarity = cosine_similarity(input_vector, vector)[0][0]
        if similarity > max_similarity:
            max_similarity = similarity
            most_likely_speaker = person

    return most_likely_speaker, max_similarity

if __name__ == '__main__':
    directory = '../user_feature'
    corpus_vectors = load_corpus_vectors(directory)
    input_text = "我想学习登高"
    most_likely_speaker, probability = identify_speaker(input_text, corpus_vectors)
    print(f"The most likely speaker is {most_likely_speaker} with a probability of {probability:.2f}")
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ChunButtonEvent : MonoBehaviour
{
    public AudioClip audioClip;
    public AudioSource audioSource;
    public ChatCompletion chatCompletion;
    public GameStateManager gameStateManager;
    public string identifyPrompt;
    public Text_To_Speech text_To_Speech;
    private string appreciatePrompt;
    public void PlayAgain()
    {
        audioSource.clip=audioClip;
        audioSource.Play();
    }
    public void Appreciate()
    {
        Guid uuid = Guid.NewGuid();
        appreciatePrompt = "诗词名字是" + gameStateManager.parameterLine;
        StartCoroutine(chatCompletion.SendChatRequest(uuid.ToString(), identifyPrompt, appreciatePrompt, (responseText) =>
        {
            if (responseText != null)
            {
                // 处理响应文本
                Debug.Log("AppreciateContent: " + responseText);
                StartCoroutine(text_To_Speech.TTS(responseText, 1, true));
            }
        }));

    }
}

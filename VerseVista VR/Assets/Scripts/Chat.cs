using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chat : MonoBehaviour
{
    public ChatCompletion completion;
    public Text_To_Speech text_To_Speech;
    public void run_chat(string sessionId,string systemPrompt,string prompt)
    {
        StartCoroutine(completion.SendChatRequest(sessionId, systemPrompt, prompt, (responseText) =>
        {
            if (responseText != null)
            {
                Debug.Log("Response: " + responseText);
                //·¢³öÉùÒô
                StartCoroutine(text_To_Speech.TTS(responseText, 1, true));
            }
        }));
    }
}

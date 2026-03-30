using System.Collections;
using UnityEngine;
using UnityEngine.Networking;


public class ChatCompletion : MonoBehaviour
{
    public GameStateManager gameStateManager;
    /*
    public void vivoChat(string sessionId,string systemPrompt,string prompt)
    {
        // StartCoroutine(SendRequest());
        //µ÷ÓÃÄ£°å
        /*
        StartCoroutine(SendChatRequest(sessionId, systemPrompt, prompt, (responseText) =>
        {
            if (responseText != null)
            {
             
                Debug.Log("Response: " + responseText);
                
            }
        }));
        
    }
    */

    public IEnumerator SendChatRequest(string sessionId, string systemPrompt, string prompt, System.Action<string> onResponseReceived)
    {


        string jsonData = "{\"sessionId\":\"" + sessionId + "\",\"systemPrompt\":\"" + systemPrompt + "\",\"prompt\":\"" + prompt + "\"}";
        Debug.Log(jsonData);
        UnityWebRequest www = UnityWebRequest.PostWwwForm("http://"+gameStateManager.hostName+ "/api/chat/generate-response", "application/json");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + www.error);
        }
        else
        {
            string responseText = www.downloadHandler.text;
            Debug.Log("Response: " + responseText);
            //Debug.Log(Utils.ExtractAndDecodeFieldFromJson(responseText, "content"));
            responseText = Utils.ExtractAndDecodeFieldFromJson(responseText, "content");
            onResponseReceived?.Invoke(responseText);
        }
    }
}

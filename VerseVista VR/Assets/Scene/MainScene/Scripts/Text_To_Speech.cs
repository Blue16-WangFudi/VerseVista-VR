using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class Text_To_Speech : MonoBehaviour
{
    public TextMeshProUGUI subtitleText;
    public AudioSource audioSource;
    public GameStateManager gameStateManager;
    
    private string subTitle;
    private bool showSubtitle;
    public IEnumerator TTS(string text, int type,bool subtitle)
    {
        // Create the JSON payload
        string jsonPayload = JsonUtility.ToJson(new VoiceRequest(text, type));

        // Send the POST request
        using (UnityWebRequest request = UnityWebRequest.PostWwwForm("http://" + gameStateManager.hostName + "/api/voice/synthesize", ""))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                // Save the WAV file
                string path = Path.Combine(Application.persistentDataPath, "output.wav");
                File.WriteAllBytes(path, request.downloadHandler.data);
                subTitle = text;
                // Play the WAV file
                StartCoroutine(PlayWavFile(path));
                showSubtitle = subtitle;

            }
            else
            {
                Debug.LogError("Error: " + request.error);
            }
        }
    }

    IEnumerator PlayWavFile(string path)
    {
        using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip("file://" + path, AudioType.WAV))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                audioSource.clip = clip;
                audioSource.Play();
                if (showSubtitle)
                {
                    subtitleText.text = subTitle;// Update the subtitle text
                }
                else
                    subtitleText.text = "";
                yield return new WaitForSeconds(clip.length + 1.0f);
                subtitleText.text = "";//×Ô¶¯Çå¿Õ
            }
            else
            {
                Debug.LogError("Error: " + request.error);
            }
        }
    }
}

[System.Serializable]
public class VoiceRequest
{
    public string text;
    public int type;

    public VoiceRequest(string text, int type)
    {
        this.text = text;
        this.type = type;
    }
}

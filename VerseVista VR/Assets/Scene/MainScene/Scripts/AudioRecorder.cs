using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.IO;
using System;
using System.Text.RegularExpressions;
using UnityEngine.Events;

public class AudioRecorder : MonoBehaviour
{
    private AudioClip audioClip;
    private bool isRecording = false;
    public GameStateManager gameStateManager;
    public AudioSource audioSource;
    public AudioClip startAudio;
    public AudioClip endAudio;
    public SelectPoetry selectPoetryEvent;
    public Chat chat;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.clip = startAudio; 
            audioSource.Play();
            StartRecording();
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            audioSource.clip = endAudio;
            audioSource.Play();
            StopRecording();
        }
    }

    private void StartRecording()
    {
        if (Microphone.devices.Length > 0)
        {
            isRecording = true;
            audioClip = Microphone.Start(null, false, 30, 44100); // 10 seconds max, 44100 Hz
        }
        else
        {
            Debug.LogWarning("No microphone detected!");
        }
    }

    private void StopRecording()
    {
        if (isRecording)
        {
            isRecording = false;
            Microphone.End(null);
            StartCoroutine(SendAudioToServer());
        }
    }

    private IEnumerator SendAudioToServer()
    {
        byte[] wavData = WavUtility.FromAudioClip(audioClip);
        WWWForm form = new WWWForm();
        form.AddBinaryData("file", wavData, "audio.wav", "audio/wav");
        string post_url = "";
        if (!gameStateManager.currentState.Equals("SelectPoetry"))
        {
            post_url = "http://"+gameStateManager.hostName+"/api/voice/transcription";
        }
        else
        {
            post_url = "http://"+gameStateManager.hostName+"/api/voice/login";
        }
        UnityWebRequest www = UnityWebRequest.Post(post_url, form);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(www.error);
        }
        else
        {
            string responseText = www.downloadHandler.text;
            // Handle the response, e.g., parse JSON and display the transcribed text
            Debug.Log("Response: " + responseText);
            string decodedText = Utils.ExtractAndDecodeFieldFromJson(responseText,"result");
            Debug.Log(decodedText);
            //每次识别结束，都应该判断当前游戏状态并调用相对的处理函数
            if (gameStateManager.currentState.Equals("SelectPoetry"))
                selectPoetryEvent.run_selectPoetry(responseText);
            if (gameStateManager.currentState.Equals("Chat"))
            {
                //decodedText就是识别的文本，提交给指定的处理脚本
                chat.run_chat(gameStateManager.interactiveUUID,gameStateManager.systemPrompt,decodedText);
            }
        }
    }
}

public static class WavUtility
{
    public static byte[] FromAudioClip(AudioClip clip)
    {
        using (MemoryStream stream = new MemoryStream())
        {
            int headerSize = 44;
            stream.Seek(headerSize, SeekOrigin.Begin);

            float[] samples = new float[clip.samples];
            clip.GetData(samples, 0);

            Int16[] intData = new Int16[samples.Length];
            Byte[] bytesData = new Byte[samples.Length * 2];

            int rescaleFactor = 32767; 

            for (int i = 0; i < samples.Length; i++)
            {
                intData[i] = (short)(samples[i] * rescaleFactor);
                BitConverter.GetBytes(intData[i]).CopyTo(bytesData, i * 2);
            }

            stream.Write(bytesData, 0, bytesData.Length);
            stream.Seek(0, SeekOrigin.Begin);

            Byte[] riff = System.Text.Encoding.UTF8.GetBytes("RIFF");
            stream.Write(riff, 0, 4);

            Byte[] chunkSize = BitConverter.GetBytes(stream.Length - 8);
            stream.Write(chunkSize, 0, 4);

            Byte[] wave = System.Text.Encoding.UTF8.GetBytes("WAVE");
            stream.Write(wave, 0, 4);

            Byte[] fmt = System.Text.Encoding.UTF8.GetBytes("fmt ");
            stream.Write(fmt, 0, 4);

            Byte[] subChunk1 = BitConverter.GetBytes(16);
            stream.Write(subChunk1, 0, 4);

            Byte[] audioFormat = BitConverter.GetBytes((UInt16)1);
            stream.Write(audioFormat, 0, 2);

            Byte[] numChannels = BitConverter.GetBytes((UInt16)clip.channels);
            stream.Write(numChannels, 0, 2);

            Byte[] sampleRate = BitConverter.GetBytes(clip.frequency);
            stream.Write(sampleRate, 0, 4);

            Byte[] byteRate = BitConverter.GetBytes(clip.frequency * clip.channels * 2);
            stream.Write(byteRate, 0, 4);

            Byte[] blockAlign = BitConverter.GetBytes((UInt16)(clip.channels * 2));
            stream.Write(blockAlign, 0, 2);

            Byte[] bitsPerSample = BitConverter.GetBytes((UInt16)16);
            stream.Write(bitsPerSample, 0, 2);

            Byte[] dataString = System.Text.Encoding.UTF8.GetBytes("data");
            stream.Write(dataString, 0, 4);

            Byte[] subChunk2 = BitConverter.GetBytes(samples.Length * clip.channels * 2);
            stream.Write(subChunk2, 0, 4);

            stream.Seek(headerSize, SeekOrigin.Begin);
            stream.Write(bytesData, 0, bytesData.Length);

            return stream.ToArray();
        }
    }
}


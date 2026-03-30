using System.Collections;
using TMPro;
using UnityEngine;

public class MainSceneLoader : MonoBehaviour
{
    public Text_To_Speech text_To_Speech;
    public PopUpAlert popUpAlert;
    public TextMeshProUGUI textMeshProUGUI;
    public string hint = "长按手柄进行语音交互";
    void Start()
    {
        StartCoroutine(SendVoiceRequests());

    }

    IEnumerator SendVoiceRequests()
    {
        GameStateManager.Instance.SetState("MainSceneLoader");
        yield return StartCoroutine(text_To_Speech.TTS("穿越时空，欢迎来到古诗词的奇妙世界！" +
            "\n在这无尽的诗海中，哪一首古诗最能触动你的心弦？" +
            "\n让我们扬帆起航，开始一场古诗词的探索之旅吧！", 1,true));
        GameStateManager.Instance.SetState("SelectPoetry");
        popUpAlert.ShowPopUpAlert(hint, null, 12.0f);
    }

}

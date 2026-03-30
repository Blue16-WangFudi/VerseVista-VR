using System;
using Tilia.Locomotors.Teleporter;
using UnityEngine;

public class SelectPoetry : MonoBehaviour
{
    public ChatCompletion chatCompletion;
    public Text_To_Speech text_To_Speech;
    public GameStateManager gameStateManager;
    public string IdentifyPrompt;
    public string WelcomePrompt;
    public Sprite loading_successful_pic;
    public PopUpAlert popUpAlert;
    public TeleporterFacade teleporterFacade;
    public Transform target_chun;
    public Transform target_guancanghai;
    public Chun chun;
    public Guan guan;
    public Animator animator;
    private string Chun_SystemPrompt;
    private string Guan_SystemPrompt;

    //选择古诗词并登录
    public void run_selectPoetry(string userResultText)
    {
        // 生成一个新的随机UUID
        Guid uuid = Guid.NewGuid();
        Debug.Log("Next:SelectPoetry");
        // 解析JSON字符串
        MyData data = JsonUtility.FromJson<MyData>(userResultText);

        // 输出提取的数据
        Debug.Log("Identity: " + data.identity);
        Debug.Log("Poetry: " + data.poetry);
        Debug.Log("Result: " + data.result);
        Debug.Log("WelcomeText: " + data.welcomeText);

        //设定当前状态
        gameStateManager.SetState("Interactive");
        gameStateManager.SetParameterLine(data.poetry);
        gameStateManager.SetCurrentUser(data.identity);

        //弹出欢迎提示
        Debug.Log("Welcome: " + data.welcomeText);
        popUpAlert.ShowPopUpAlert(gameStateManager.currentUser + " 登录成功，进入场景：" + gameStateManager.parameterLine, loading_successful_pic, 8.0f);
        StartCoroutine(text_To_Speech.TTS(data.welcomeText, 1, true));

        //根据选择的诗词进入相应的场景
        if (data.poetry.Equals("惠崇春江晚景"))
        {
            // 设定提示词
            Chun_SystemPrompt = "你的中文名字叫苏轼，现在正处于阳光明媚的春日，你正在与友人" + gameStateManager.currentUser + "对话，" +
                "你刚刚分享了你的新作《" + gameStateManager.parameterLine + "》，当回复问题时需要回复你的名字时，中文名必须回复苏轼，" +
                "此外回复和你的名字相关的问题时，也需要给出和你的名字和当前环境对应的合理回复。";
            gameStateManager.SetSystemPrompt(Chun_SystemPrompt);

            // 传送到指定位置
            Debug.Log("Teleport:" + "惠崇春江晚景");
            teleporterFacade.Teleport(target_chun);
            chun.run_chun();
        }

        /*
        StartCoroutine(chatCompletion.SendChatRequest(uuid.ToString(), IdentifyPrompt, data.result, (responseText) =>
        {
            if (responseText != null)
            {
                // 处理响应文本
                Debug.Log("SelectedPoetry: " + responseText);

                // 这里可以根据需要进行进一步的操作，例如更新UI或处理数据
                if (responseText.Equals("春江水暖鸭先知") || responseText.Equals("惠崇春江晚景二首"))
                {
                    gameStateManager.SetState("Interactive");
                    gameStateManager.SetParameterLine("惠崇春江晚景二首");
                }
                else
                {
                    gameStateManager.SetState("Interactive");
                    gameStateManager.SetParameterLine(responseText);
                }
                gameStateManager.SetSystemPrompt(Chun_SystemPrompt);
                gameStateManager.SetParameterLine("惠崇春江晚景");
            }
        }));
        gameStateManager.currentUser = data.identity;
        gameStateManager.SetParameterLine("惠崇春江晚景");
        string prompt_welcome_data = "学生名：" + data.identity + ",想要学习的古诗是：" + gameStateManager.parameterLine;
        Chun_SystemPrompt = "你的中文名字叫苏轼，现在正处于阳光明媚的春日，你正在与友人"+gameStateManager.currentUser+"对话，" +
            "你刚刚分享了你的新作《"+gameStateManager.parameterLine+"》，当回复问题时需要回复你的名字时，中文名必须回复苏轼，" +
            "此外回复和你的名字相关的问题时，也需要给出和你的名字和当前环境对应的合理回复。";
        StartCoroutine(chatCompletion.SendChatRequest(uuid.ToString(), WelcomePrompt, prompt_welcome_data, (responseText) =>
        {
            if (responseText != null)
            {
                // 处理响应文本
                //animator.SetTrigger("StopStartAnimation");
                //animator.gameObject.SetActive(false);
                Debug.Log("Welcome: " + responseText);
                popUpAlert.ShowPopUpAlert(gameStateManager.currentUser + "登录成功，进入场景：" + gameStateManager.parameterLine, loading_successful_pic, 8.0f);
                StartCoroutine(text_To_Speech.TTS(responseText, 1, true));
                //text_To_Speech.TTS(responseText, 1, true);
                Debug.Log("parameterLine:" + gameStateManager.parameterLine);
                if (gameStateManager.parameterLine.Equals("惠崇春江晚景二首"))
                {
                    Debug.Log("Teleport:" + "惠崇春江晚景二首");
                    teleporterFacade.Teleport(target_chun);
                    chun.run_chun();
                    //打开chun.cs
                }
                if (gameStateManager.parameterLine.Equals("观沧海"))
                {
                    Debug.Log("Teleport:" + "观沧海");
                    teleporterFacade.Teleport(target_guancanghai);
                    guan.run_guan();
                    //打开guancanghai.cs
                }
                //如果都不行，自动传送到chun.cs
                Debug.Log("Teleport:" + "惠崇春江晚景");
                teleporterFacade.Teleport(target_chun);
                chun.run_chun();
                gameStateManager.SetSystemPrompt(Chun_SystemPrompt);
                gameStateManager.SetParameterLine("惠崇春江晚景");
                //打开chun.cs
            }

        }));
        */


    }
}
[Serializable] // 标记为可序列化，以便Unity能够处理
public class MyData
{
    public string identity;
    public string poetry;
    public string result;
    public string welcomeText;
}
using System;
using System.Collections;
using System.Collections.Generic;
using Tilia.Locomotors.Teleporter;
using UnityEngine;

public class Chun : MonoBehaviour
{
    public GameStateManager gameStateManager;
    public PopUpAlert popUpAlert;
    public Sprite sprite;
    public float delayed_time;
    public Animator cameraAnimator;
    public AudioClip audioClip;
    public AudioSource audioSource;
    public TeleporterFacade teleporter;
    public Transform self;
    public Chat chat;

    public void run_chun()
    {
        Debug.Log("Current:Chun");
        StartCoroutine(DelayedAction(delayed_time));
    }
    // 定义协程函数
    IEnumerator DelayedAction(float delay)
    {
        // 输出开始前的信息
        Debug.Log("Starting Delayed Action");

        // 暂停协程执行指定的时间
        yield return new WaitForSeconds(delay);

        // 延时结束后执行的操作
        Debug.Log("Delayed Action Complete");
        popUpAlert.ShowPopUpAlert("使用右手柄前进，寻找诗人并与之对话。", sprite, 8.0f);
    }

    public void playPoetry()
    {
        teleporter.Teleport(self);
        Debug.Log("Cun is playing poetry");
        Guid guid = Guid.NewGuid();
        gameStateManager.SetState("Chat");
        gameStateManager.SetInteractiveUUID(guid.ToString());
        popUpAlert.ShowPopUpAlert("使用左手柄与环境元素交互", sprite, 8.0f);
        StartCoroutine(playPoetry_button());
    }
    public IEnumerator playPoetry_button()
    {
        audioSource.clip = audioClip;
        audioSource.Play();
        // 暂停协程执行指定的时间(后面有字幕啥的东西)
        yield return new WaitForSeconds(30.0f);
        popUpAlert.ShowPopUpAlert("长按手柄按钮与诗人交互。", sprite, 8.0f);
        chat.run_chat(gameStateManager.interactiveUUID, gameStateManager.systemPrompt, "你好！");

    }
}

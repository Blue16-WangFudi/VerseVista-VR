using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class Chuanghujiaohu : MonoBehaviour {	
	private Jindutiao vrReticleTriggerItem;//处理准星精度条触发的类变量
	public GameObject Light;
	private void Awake ()
    {   //要保证对象也有VRReticleTriggerItem脚本
        vrReticleTriggerItem = GetComponent<Jindutiao> () ?? gameObject.AddComponent<Jindutiao>() ;	
		Light.SetActive(false);
	}
	//对象使能（激活）时调用
	private void OnEnable()
	{
		//订阅事件
		vrReticleTriggerItem.OnTrigger += HandleTrigger;
	}

	//对象不使能（不激活）时调用
	private void OnDisable()
	{   //去掉订阅的事件
		vrReticleTriggerItem.OnTrigger -= HandleTrigger;	
	}

	//准星凝视进度条满了后，要触发的事件代码
	void HandleTrigger ()
    {   //调用游戏逻辑控制脚本中对应的public方法
        FindObjectOfType<GameManager>().OpenWindow ();
		StartCoroutine(DelayToDo()); //延时时间 
	}
    IEnumerator DelayToDo()
	{
		yield return new WaitForSeconds((float)1.1);
		Light.SetActive(true);
	}
}


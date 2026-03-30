using UnityEngine;

public class AreaDetector : MonoBehaviour
{
    // Assign your event actions in the inspector or initialize them in the script
    public UnityEngine.Events.UnityEvent onEnterTrigger;
    public UnityEngine.Events.UnityEvent onExitTrigger;
    public GameStateManager gameStateManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")&&gameStateManager.currentState.Equals("Interactive"))
        {
            // 玩家进入区域的处理逻辑
            Debug.Log("Player entered the area");
            // Invoke the event
            onEnterTrigger.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && gameStateManager.currentState.Equals("Interactive"))
        {
            // 玩家离开区域的处理逻辑
            Debug.Log("Player exited the area");
            onExitTrigger.Invoke();
        }
    }
}
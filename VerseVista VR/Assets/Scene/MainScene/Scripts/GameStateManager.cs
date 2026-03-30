using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public string currentState;
    public string parameterLine;
    public string currentUser;
    public string interactiveUUID;//一次对话的互动ID
    public string systemPrompt;//用于Chat中，指定当前诗人身份的变量，每次选择场景后赋值
    public string hostName;//主机名称，如果后端本地运行则为localhost:5000
    private void Awake()
    {
        // 确保在场景加载时只创建一个GameStateManager实例
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 使这个GameObject在加载新场景时不被销毁
        }
        else
        {
            Destroy(gameObject); // 如果已经存在一个实例，销毁这个新的GameObject
        }
    }

    // 设置当前游戏状态的方法
    public void SetState(string newState)
    {
        currentState = newState;
    }
    public void SetParameterLine(string newParameterLine)
    {
        parameterLine = newParameterLine;
    }
    public void SetInteractiveUUID(string newInteractiveUUID)
    {
        interactiveUUID = newInteractiveUUID;
    }
    public void SetSystemPrompt(string newSystemPrompt)
    {
        systemPrompt = newSystemPrompt;
    }
    public void SetCurrentUser(string newCurrentUser)
    {
        currentUser = newCurrentUser;
    }
}

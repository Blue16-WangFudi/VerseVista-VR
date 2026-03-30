using UnityEngine;

public class DebugDisplay : MonoBehaviour
{
    private float deltaTime = 0.0f;

    void Update()
    {
        deltaTime += (Time.deltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        // 检查是否是调试模式
        if (Debug.isDebugBuild)
        {
            // 设置字体样式
            GUIStyle style = new GUIStyle();
            style.fontSize = 24; // 设置字体大小
            style.normal.textColor = Color.white; // 设置字体颜色

            // 计算FPS
            int fps = (int)(1.0f / deltaTime);

            // 在屏幕左上角显示FPS
            GUI.Label(new Rect(0, 0, 100, 50), "FPS: " + fps.ToString(), style);
        }
    }
}

using UnityEngine;

public class MouseManager : MonoBehaviour
{
    void Start()
    {
        // 隐藏鼠标光标
        Cursor.visible = false;

        // 锁定鼠标光标
        Cursor.lockState = CursorLockMode.Locked;
        ResetCursorToCenter();
    }

    void Update()
    {
        // 当按下Escape键时，取消隐藏和锁定鼠标光标
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

        // 当鼠标点击时，将鼠标光标重新吸附到屏幕中心
        if (Input.GetMouseButtonDown(0))
        {
            ResetCursorToCenter();
        }
    }

    // 将鼠标光标位置重置到屏幕中心
    void ResetCursorToCenter()
    {
        // 锁定光标即可，它会自动将光标位置重置到屏幕中心
        Cursor.lockState = CursorLockMode.Locked;
    }

}

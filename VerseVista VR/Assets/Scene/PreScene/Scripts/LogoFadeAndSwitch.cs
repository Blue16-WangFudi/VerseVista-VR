using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LogoFadeAndSwitch : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 1f; // 淡入和淡出各持续1秒
    public float totalDuration = 5f; // 总共停留5秒
    public string sceneName;

    private IEnumerator Start()
    {
        // 淡入
        canvasGroup.alpha = 0f;
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            yield return null;
        }

        // 保持Logo可见一段时间
        yield return new WaitForSeconds(totalDuration - 2 * fadeDuration);

        // 淡出
        elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            yield return null;
        }

        // 切换场景
        SceneManager.LoadScene(sceneName);
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
    }
}
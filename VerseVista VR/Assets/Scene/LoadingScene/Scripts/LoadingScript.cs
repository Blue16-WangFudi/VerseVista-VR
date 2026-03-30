using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class LoadingScript : MonoBehaviour
{
    public Slider progressBar;
    public string mainSceneName = "MainScene";
    public TMP_Text loadingText;

    void Start()
    {
        StartCoroutine(LoadMainSceneAsync());
    }

    IEnumerator LoadMainSceneAsync()
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(mainSceneName);
        asyncOperation.allowSceneActivation = false;

        while (!asyncOperation.isDone)
        {
            float progress = Mathf.Clamp01(asyncOperation.progress / 0.9f);
            progressBar.value = progress;
            loadingText.text = "Мгдижа... " + (int)(progress * 100) + "%";
            if (asyncOperation.progress >= 0.9f)
            {
                asyncOperation.allowSceneActivation = true;
            }

            yield return new WaitForSeconds(5.0f);
        }
    }
}

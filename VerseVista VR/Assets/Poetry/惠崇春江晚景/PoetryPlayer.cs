using UnityEngine;
using System.Collections;
using Tilia.Indicators.ObjectPointers;

public class PoetryPlayer : MonoBehaviour
{
    public GameObject topBorder;
    public GameObject bottomBorder;
    public Transform cameraTargetPosition;
    public AudioClip poetryAudioClip;
    public AudioSource audioSource;
    public float animationDuration = 2.0f;
    public PointerFacade teleportCurve;

    private Transform originalCameraPosition;
    private bool inputLocked = false;

    void Start()
    {
        originalCameraPosition = Camera.main.transform;
        audioSource.clip = poetryAudioClip;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("YourObjectTag")) // Replace with your object's tag
        {
            StartCoroutine(PlayCinematicEffect());
        }
    }

    private IEnumerator PlayCinematicEffect()
    {
        LockInput();

        // Play the cinematic audio
        audioSource.Play();

        // Start cinematic border animation
        StartCoroutine(AnimateCinematicBorders(true));

        // Move camera to the target position
        //yield return MoveCamera(cameraTargetPosition.position, animationDuration);
        //播放动画，在播放之前搞一个原地传送，主要是用他的过渡

        // Wait for a moment
        yield return new WaitForSeconds(1.0f);

        // Move camera back to the original position
        //yield return MoveCamera(originalCameraPosition.position, animationDuration);
        //直接传送

        // End cinematic border animation
        StartCoroutine(AnimateCinematicBorders(false));

        UnlockInput();
    }

    private void MoveCamera()
    {
        //播放动画即可
    }

    private IEnumerator AnimateCinematicBorders(bool show)
    {
        float startAlpha = show ? 0 : 1;
        float endAlpha = show ? 1 : 0;
        float duration = 0.5f; // Duration of the UI animation
        float elapsedTime = 0;

        CanvasGroup topBorderCanvasGroup = topBorder.GetComponent<CanvasGroup>();
        CanvasGroup bottomBorderCanvasGroup = bottomBorder.GetComponent<CanvasGroup>();

        while (elapsedTime < duration)
        {
            float alpha = Mathf.Lerp(startAlpha, endAlpha, (elapsedTime / duration));
            topBorderCanvasGroup.alpha = alpha;
            bottomBorderCanvasGroup.alpha = alpha;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        topBorderCanvasGroup.alpha = endAlpha;
        bottomBorderCanvasGroup.alpha = endAlpha;
    }

    private void LockInput()
    {
        inputLocked = true;
        teleportCurve.gameObject.SetActive(false);
    }

    private void UnlockInput()
    {
        inputLocked = false;
        teleportCurve.gameObject.SetActive(true);
    }
}

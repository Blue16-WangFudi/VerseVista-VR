using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PopUpAlert : MonoBehaviour
{
    public GameObject popUpPanel;
    public TextMeshProUGUI alertText;
    public Image alertImage;
    public Animator animator;
    public AudioSource alertSound;
    public Sprite toast_image;
    public float duration_time;
    public AudioClip alertSoundClip;

    private void Start()
    {
        popUpPanel.SetActive(false);
    }

    public void ShowPopUpAlert(string message, Sprite image,float time)
    {
        if (image == null)
            image = toast_image;
        if (time != 0)
            duration_time=time;
        popUpPanel.SetActive(true);
        alertText.text = message;
        alertImage.sprite = image;
        alertSound.clip = alertSoundClip;
        alertSound.Play();
        animator.SetTrigger("Show");
        StartCoroutine(HidePopUpAlert());
    }

    private IEnumerator HidePopUpAlert()
    {
        yield return new WaitForSeconds(duration_time);
        animator.SetTrigger("Hide");
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);
        popUpPanel.SetActive(false);
    }
}

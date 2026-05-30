using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager Instance;

    [Header("Audio Feedback")]
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip successSound;
    public AudioClip errorSound;

    [Header("UI Feedback")]
    public GameObject statusPanel;
    public Text statusText;
    public float statusDuration = 1.5f;

    [Header("Haptic Feedback")]
    public bool enableVibration = true;

    private Coroutine statusCoroutine;

    private void Awake()
    {
        Instance = this;

        if (statusPanel != null)
        {
            statusPanel.SetActive(false);
        }
    }

    public void PlayClick()
    {
        PlaySound(clickSound);
        VibrateLight();
    }

    public void PlaySuccess(string message)
    {
        PlaySound(successSound);
        VibrateLight();
        ShowStatus(message);
    }

    public void PlayError(string message)
    {
        PlaySound(errorSound);
        VibrateLight();
        ShowStatus(message);
    }

    public void ShowStatus(string message)
    {
        if (statusPanel == null || statusText == null)
        {
            Debug.Log("Status: " + message);
            return;
        }

        if (statusCoroutine != null)
        {
            StopCoroutine(statusCoroutine);
        }

        statusCoroutine = StartCoroutine(StatusRoutine(message));
    }

    private IEnumerator StatusRoutine(string message)
    {
        statusText.text = message;
        statusPanel.SetActive(true);

        yield return new WaitForSeconds(statusDuration);

        statusPanel.SetActive(false);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
        {
            return;
        }

        audioSource.PlayOneShot(clip);
    }

    private void VibrateLight()
    {
        if (!enableVibration)
        {
            return;
        }

        Handheld.Vibrate();
    }
}
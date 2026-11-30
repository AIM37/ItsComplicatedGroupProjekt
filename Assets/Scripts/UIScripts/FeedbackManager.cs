using System.Collections;
using TMPro;
using UnityEngine;

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager Instance;

    [Header("Platzhalter-UI")]
    [SerializeField] private TMP_Text feedbackText;
    [Tooltip("Wie viele Sekunden der Text sichtbar bleibt")]
    [SerializeField] private float showDuration = 2f;
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color errorColor = Color.red;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [Tooltip("Best채tigungssound bei Erfolg")]
    [SerializeField] private AudioClip confirmSound;
    [Tooltip("Optional: Sound bei Fehlern (z.B. nicht genug Geld)")]
    [SerializeField] private AudioClip errorSound;
    [Tooltip("Optional: Sound wenn getroffen")]
    [SerializeField] private AudioClip slapSound;
    [Tooltip("Optional: Sound wenn Child happy")]
    [SerializeField] private AudioClip happyChildSound;

    [Tooltip("Optional: Sound wenn Item einsammeln")]
    [SerializeField] private AudioClip plopSound;

    [Tooltip("Optional: Sound wenn Geld verdient")]
    [SerializeField] private AudioClip cashSound;

    private Coroutine hideRoutine;
    private bool suppressVisualFeedback;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(false);
        }
    }

    public static void Show(string message, bool success = true)
    {
        if (Instance != null)
        {
            Instance.ShowFeedback(message, success);
        }
    }

    public static void SetVisualSuppressed(bool suppressed)
    {
        if (Instance != null)
        {
            Instance.suppressVisualFeedback = suppressed;
            if (suppressed)
            {
                if (Instance.hideRoutine != null)
                {
                    Instance.StopCoroutine(Instance.hideRoutine);
                    Instance.hideRoutine = null;
                }

                if (Instance.feedbackText != null)
                    Instance.feedbackText.gameObject.SetActive(false);
            }
        }
    }

    public void ShowFeedback(string message, bool success = true)
    {
        if (feedbackText == null) return;

        if (!suppressVisualFeedback)
        {
            feedbackText.text = message;
            feedbackText.color = success ? successColor : errorColor;
            feedbackText.gameObject.SetActive(true);

            if (hideRoutine != null)
                StopCoroutine(hideRoutine);
            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        AudioClip clip = success ? confirmSound : errorSound;
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void Slap() => audioSource.PlayOneShot(slapSound);
    public void ChildHappy() => audioSource.PlayOneShot(happyChildSound);
    public void Plop() => audioSource.PlayOneShot(plopSound);
    public void ErrorSound() => audioSource.PlayOneShot(errorSound);
    public void CashSound() => audioSource?.PlayOneShot(cashSound);
 
    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSecondsRealtime(showDuration);
        if (feedbackText != null)
        {
            feedbackText.gameObject.SetActive(false);
        }
        hideRoutine = null;
    }

    [ContextMenu("Test Feedback")]
    private void TestFeedback()
    {
        ShowFeedback("Test: Feedback funktioniert!");
    }
}

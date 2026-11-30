using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class OnboardingController : MonoBehaviour
{
    [SerializeField] private GameObject introductionScreen;
    [SerializeField] private GameObject explanationScreen;

    private bool showingIntroduction = true;

    private void Start()
    {
        if (introductionScreen == null)
            introductionScreen = transform.Find("IntroductionScreen")?.gameObject;

        if (explanationScreen == null)
            explanationScreen = transform.Find("ExplanationScreen")?.gameObject;

        if (introductionScreen == null || explanationScreen == null)
        {
            Debug.LogError("Onboarding needs IntroductionScreen and ExplanationScreen children.", this);
            enabled = false;
            return;
        }

        showingIntroduction = true;
        introductionScreen.SetActive(true);
        explanationScreen.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.spaceKey.wasPressedThisFrame)
            return;

        if (showingIntroduction)
        {
            showingIntroduction = false;
            introductionScreen.SetActive(false);
            explanationScreen.SetActive(true);
            return;
        }

        SceneManager.LoadScene("Apartment");
    }
}

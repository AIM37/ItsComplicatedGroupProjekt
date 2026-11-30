using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
#nullable enable

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject? menuScreen;
    [SerializeField] private PhoneShopController? phoneShopController;
    [SerializeField] private GameObject? rulesScreen;
    private bool menuOpen;


    private void Update()
    {
        if (menuScreen != null && Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame && GameManager.Instance.AllowPause())
            {
                if (phoneShopController != null && phoneShopController.GetShopActive())
                {
                    phoneShopController.CloseShop();
                }
                else
                {
                    ToggleMenu();
                }
            }
        }
    }

    public void OpenRules()
    {
        menuScreen.SetActive(false);
        rulesScreen.SetActive(true);
    }

    public void CloseRules()
    {
        rulesScreen.SetActive(false);
        menuScreen.SetActive(true);
    }

    public void ToggleMenu()
    {
        menuOpen = !menuScreen.activeSelf;
        menuScreen.SetActive(menuOpen);
        if (menuOpen) 
        {
            GameManager.Instance.PauseGameplay();
        }
        else
        {
            GameManager.Instance.ResumeGameplay();
        }
    }



    public void StartGame()
    {
        SceneManager.LoadScene("Onboarding");
    }

    public void EndGame()
    {
        Application.Quit();
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("StartGameScene");
    }
}

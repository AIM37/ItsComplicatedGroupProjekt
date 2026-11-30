using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    private enum GameOverReason
    {
        None,
        Hunger,
        Fun,
        Stress,
        OtherChildNeed
    }

    [Header("Wave Einstellungen")]
    [Tooltip("Echte Sekunden, die ein kompletter 24h Tag sind")]
    [SerializeField] private float waveDuration = 60f;
    [SerializeField] private float stressInterval = 10f;

    [Header("Sounds")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip waveCompletedSound;

    [Header("Steigende Schwierigkeit pro Welle")]
    [SerializeField] private float extraExSpeedPerWave = 0.4f;
    [SerializeField] private float extraExDamagePerWave = 3f;
    [SerializeField] private float extraSpawnDelayPerWave = 0.4f;

    //Eigene UI Klasse erstellen
    [Header("UI")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private UnityEngine.UI.Slider stressSlider;
    [SerializeField] private UnityEngine.UI.Slider toySlider;
    [SerializeField] private UnityEngine.UI.Slider foodSlider;
    [SerializeField] private GameObject waveCompletet;
    [SerializeField] private GameObject gameOverCanvas;
    [SerializeField] private Sprite waveCompletedBackground;
    [SerializeField] private TMP_Text waveCompletedTitle;
    [SerializeField] private TMP_Text waveCompletedInstruction;

    [Header("Game Over Screens")]
    [SerializeField] private Sprite hungerGameOverSprite;
    [SerializeField] private Sprite funGameOverSprite;
    [SerializeField] private Sprite stressGameOverSprite;
    [SerializeField] private Button startNewGameButton;

    private GameObject gameOverImageObject;
    private Image gameOverImage;
    private Transform waveCompletedPopup;

    [Header("Andere Systeme")]
    [SerializeField] private ResourceSpawner resourceSpawner;
    [SerializeField] private ExPartnerAI exPartner;

    private int currentWave = 1;
    private float timeLeft;
    private bool waveRunning = true;
    private bool lastWaveWon = false;
    private bool allowPause = true;

    private void Start()
    {
        CheckForNullables();
        // Keep the completion popup hidden even if it was left enabled in the scene.
        if (waveCompletet != null)
            waveCompletet.SetActive(false);
        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);

        SetupWaveCompletedScreen();
        SetupGameOverScreenImage();
        if (startNewGameButton != null)
        {
            startNewGameButton.gameObject.SetActive(false);
            startNewGameButton.onClick.AddListener(RestartCurrentScene);
        }
        timeLeft = waveDuration;

        Time.timeScale = 1f;

        waveText.text = currentWave.ToString();

        SliderColors();
        UpdateTimer();
    }

    private void Update()
    {
        if (!waveRunning)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                CheckIfLastWave();
            }
            return;
        }

        timeLeft -= Time.deltaTime;

        UpdateTimer();
        UpdateUI();

        GameOverReason gameOverReason = GetGameOverReason();
        if (gameOverReason != GameOverReason.None)
        {
            EndWave(false, gameOverReason);
            return;
        }

        if (timeLeft <= 0f)
        {
            EndWave(true);
        }
    }

    public void CheckIfLastWave()
    {
        allowPause = true;
        GameManager.Instance.ActivateMusic();
        if (lastWaveWon)
        {
            StartNextWave();
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void SliderColors()
    {
        stressSlider.fillRect.GetComponent<UnityEngine.UI.Image>().color = Color.red;
        toySlider.fillRect.GetComponent<UnityEngine.UI.Image>().color = Color.blue;
        foodSlider.fillRect.GetComponent<UnityEngine.UI.Image>().color = Color.green;
    }

    private void UpdateUI()
    {
        moneyText.text = $"{GameManager.Instance.GetMoney()}€";
        stressSlider.value = GameManager.Instance.GetHealth();
        List<ChildNeed> allNeeds = GameManager.Instance.GetChildValue1();
        toySlider.value = allNeeds[0].currentStat;
        foodSlider.value = allNeeds[1].currentStat;
        Inventory inventory = GameManager.Instance.GetInventory();
    }

    private GameOverReason GetGameOverReason()
    {
        if (GameManager.Instance.GetHealth() <= 0)
            return GameOverReason.Stress;

        foreach (Child child in GameManager.Instance.GetAllChildren())
        {
            if (child == null || child.wantedItems == null)
                continue;

            foreach (ChildNeed need in child.wantedItems)
            {
                if (need == null || need.currentStat > 0f)
                    continue;

                string itemName = need.neededItem != null
                    ? need.neededItem.name.ToLowerInvariant()
                    : string.Empty;

                if (itemName.Contains("food") || itemName.Contains("hunger") || itemName.Contains("essen"))
                    return GameOverReason.Hunger;

                if (itemName.Contains("toy") || itemName.Contains("fun") || itemName.Contains("spaß") || itemName.Contains("spass"))
                    return GameOverReason.Fun;

                return GameOverReason.OtherChildNeed;
            }
        }

        return GameOverReason.None;
    }

    private void StartNextWave()
    {
        currentWave++;
        exPartner.IncreaseDifficulty(extraExSpeedPerWave * Mathf.Sqrt(currentWave), Mathf.RoundToInt(extraExDamagePerWave * Mathf.Sqrt(currentWave)));
        resourceSpawner.IncreaseSpawnTime(extraSpawnDelayPerWave * Mathf.Sqrt(currentWave));

        GameManager.Instance.AddHealth(15);

        timeLeft = waveDuration;
        waveRunning = true;

        waveCompletet.SetActive(false);
        waveText.text = currentWave.ToString();

        ResumeGameplay();

        UpdateTimer();
    }

    void UpdateTimer()
    {
        float elapsed = waveDuration - timeLeft;
        float dayProgress = Mathf.Clamp01(elapsed / waveDuration);
        int totalMinutes = Mathf.FloorToInt(dayProgress * 24f * 60f);
        totalMinutes = totalMinutes / 15 * 15;
        int hours = totalMinutes / 60;     // ganze Stunden
        int minutes = totalMinutes % 60;   // Rest-Minuten
        timerText.text = $"{hours:00}:{minutes:00}";
    }

    public string GetClockTimeAfterSeconds(float additionalSeconds)
    {
        float futureElapsed = (waveDuration - timeLeft) + additionalSeconds;
        float dayProgress = Mathf.Clamp01(futureElapsed / waveDuration);
        int totalMinutes = Mathf.FloorToInt(dayProgress * 24f * 60f);
        totalMinutes = totalMinutes / 15 * 15;
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;
        return $"{hours:00}:{minutes:00}";
    }

    private void EndWave(bool won, GameOverReason reason = GameOverReason.None)
    {
        GameManager.Instance.DeactivateUnimportendUI();
        waveRunning = false;
        lastWaveWon = won;
        allowPause = false;
        GameManager.Instance.MuteMusic();


        if (!won)
        {
            ShowGameOverPanel(reason);
        }
        else
        {
            if (gameOverCanvas != null)
                gameOverCanvas.SetActive(false);
            if (gameOverImageObject != null)
                gameOverImageObject.SetActive(false);
            if (startNewGameButton != null)
                startNewGameButton.gameObject.SetActive(false);
            if (waveCompletedPopup != null)
                waveCompletedPopup.gameObject.SetActive(true);
            UpdateWaveCompletedText();
            waveCompletet.SetActive(true);
            if (audioSource != null && waveCompletedSound != null)
            {
                audioSource.PlayOneShot(waveCompletedSound);
            }
        }

        PauseGameplay();
    }

    private void ShowGameOverPanel(GameOverReason reason)
    {
        Sprite selectedSprite = reason switch
        {
            GameOverReason.Hunger => hungerGameOverSprite,
            GameOverReason.Fun => funGameOverSprite,
            GameOverReason.Stress => stressGameOverSprite,
            _ => null
        };

        if (gameOverImage == null || selectedSprite == null)
        {
            Debug.LogError($"No Game Over Screen assigned for death reason: {reason}.", this);
            return;
        }

        if (waveCompletet != null)
            waveCompletet.SetActive(false);
        gameOverImage.sprite = selectedSprite;
        gameOverImageObject.SetActive(true);
        if (startNewGameButton != null)
            startNewGameButton.gameObject.SetActive(true);
        gameOverCanvas.SetActive(true);
    }

    private void SetupGameOverScreenImage()
    {
        if (gameOverCanvas == null)
            return;

        gameOverImageObject = new GameObject("GameOverScreenImage",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        gameOverImageObject.transform.SetParent(gameOverCanvas.transform, false);
        RectTransform rect = gameOverImageObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;

        gameOverImage = gameOverImageObject.GetComponent<Image>();
        gameOverImage.color = Color.white;
        gameOverImage.preserveAspect = true;
        gameOverImage.raycastTarget = true;
        gameOverImageObject.SetActive(false);
        gameOverImageObject.transform.SetAsFirstSibling();
    }

    private void RestartCurrentScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetupWaveCompletedScreen()
    {
        if (waveCompletet == null)
            return;

        RectTransform screenRect = waveCompletet.GetComponent<RectTransform>();
        if (screenRect != null)
        {
            screenRect.localScale = Vector3.one;
            screenRect.anchorMin = Vector2.zero;
            screenRect.anchorMax = Vector2.one;
            screenRect.anchoredPosition = Vector2.zero;
            screenRect.sizeDelta = Vector2.zero;
        }

        Canvas screenCanvas = waveCompletet.GetComponent<Canvas>();
        if (screenCanvas != null)
        {
            screenCanvas.overrideSorting = true;
            screenCanvas.sortingOrder = short.MaxValue;
        }

        Transform popup = waveCompletet.transform.Find("PopUp");
        if (popup == null)
        {
            Debug.LogWarning("WaveCompleted Canvas needs a child named 'PopUp'.");
            return;
        }
        waveCompletedPopup = popup;

        RectTransform popupRect = popup.GetComponent<RectTransform>();
        if (popupRect != null)
        {
            popupRect.localScale = Vector3.one;
            popupRect.anchorMin = new Vector2(0.5f, 0.5f);
            popupRect.anchorMax = new Vector2(0.5f, 0.5f);
            popupRect.pivot = new Vector2(0.5f, 0.5f);
            popupRect.anchoredPosition = Vector2.zero;
            popupRect.sizeDelta = new Vector2(760f, 430f);
        }

        Image background = popup.GetComponent<Image>();
        if (background != null)
        {
            background.sprite = waveCompletedBackground;
            background.color = Color.white;
            background.type = Image.Type.Simple;
            background.preserveAspect = true;
            background.raycastTarget = true;
        }
        else
        {
            Debug.LogWarning("WaveCompleted PopUp needs an Image component.");
        }

        Transform oldPopup = popup.Find("PopUp");
        if (oldPopup != null)
            oldPopup.gameObject.SetActive(false);

        UpdateWaveCompletedText();
    }

    private void UpdateWaveCompletedText()
    {
        if (waveCompletedTitle != null)
            waveCompletedTitle.text = $"Wave {currentWave} Completed!";
    }

    public void PauseGameplay()
    {
        resourceSpawner.enabled = false;
        exPartner.enabled = false;

        Time.timeScale = 0f;
    }

    public void ResumeGameplay()
    {
        resourceSpawner.enabled = true;
        exPartner.enabled = true;
        Time.timeScale = 1f;
    }

    public bool GetWaveRunning()
    {
        return waveRunning;
    }

    public bool AllowPause() 
    {
        return allowPause;
    }

    private void CheckForNullables()
    {
        if (timerText == null) throw new InvalidOperationException(nameof(timerText) + " fehlt");
        if (waveText == null) throw new InvalidOperationException(nameof(waveText) + " fehlt");
        if (resourceSpawner == null) throw new InvalidOperationException(nameof(resourceSpawner) + " fehlt");
        if (exPartner == null) throw new InvalidOperationException(nameof(exPartner) + " fehlt");
    }
}

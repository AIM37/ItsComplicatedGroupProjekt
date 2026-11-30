using TMPro;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;

public class PhoneShopController : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Sprite balanceBackgroundSprite;
    [SerializeField] private Canvas tutorialCanvas;
    private ShopManager shopManager;
    private Canvas shopCanvas;
    private int tutorialCanvasOriginalOrder;
    private bool previousShopActive;

    private Transform shopContent;
    private TMP_Text clockText;
    private TMP_Text purchaseMessageText;
    private TMP_Text balanceText;
    private float purchaseMessageVisibleUntil;

    private static readonly Color ShopBrown = new Color32(165, 80, 35, 255);
    private static readonly Color ShopGreen = new Color32(0, 210, 45, 255);

    private void Start()
    {
        if (shopPanel == null)
        {
            Debug.LogWarning("PhoneShopController needs a shop panel.");
            enabled = false;
            return;
        }

        Transform content = shopPanel.transform.Find("ShopPanel");
        shopContent = content != null ? content : shopPanel.transform;
        shopCanvas = shopPanel.GetComponent<Canvas>();
        if (shopCanvas != null)
        {
            shopCanvas.overrideSorting = true;
            shopCanvas.sortingOrder = short.MaxValue;
        }
        if (tutorialCanvas == null)
        {
            GameObject tutorialObject = GameObject.Find("TutorialText");
            if (tutorialObject != null)
                tutorialCanvas = tutorialObject.GetComponent<Canvas>();
        }
        if (tutorialCanvas != null)
            tutorialCanvasOriginalOrder = tutorialCanvas.sortingOrder;

        shopManager = GetComponent<ShopManager>();
        if (shopManager != null)
            shopManager.PurchaseResolved += OnPurchaseResolved;

        FitShopToCanvas();
        CreateHeaderElements();
        UpdateHeader();
        SyncShopOverlayState();
    }

    private void OnDestroy()
    {
        if (shopManager != null)
            shopManager.PurchaseResolved -= OnPurchaseResolved;
    }

    private void FitShopToCanvas()
    {
        Canvas canvas = shopPanel.GetComponentInParent<Canvas>();
        if (canvas == null || shopContent == null)
            return;

        RectTransform canvasRect = canvas.rootCanvas.GetComponent<RectTransform>();
        if (canvasRect == null)
            return;

        Vector2 availableSize = canvasRect.rect.size - new Vector2(32f, 32f);
        float fitScale = Mathf.Min(availableSize.x / 500f, availableSize.y / 910f);
        fitScale = Mathf.Clamp(fitScale, 0.1f, 1f);
        shopContent.localScale = Vector3.one * fitScale;
        shopContent.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    private void Update()
    {
        UpdateHeader();
        SyncShopOverlayState();

        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            ToggleShop();
        }
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
        SyncShopOverlayState();
    }

    public void ToggleShop()
    {
        if (GetShopActive())
        {
            CloseShop();
        }
        else if (Time.timeScale != 0f)
        {
            shopPanel.SetActive(true);
            SyncShopOverlayState();
        }
    }

    public bool GetShopActive()
    {
        return shopPanel.activeSelf;
    }

    private void SyncShopOverlayState()
    {
        bool shopIsActive = GetShopActive();
        FeedbackManager.SetVisualSuppressed(shopIsActive);
        if (shopIsActive == previousShopActive)
            return;

        if (tutorialCanvas != null)
        {
            tutorialCanvas.sortingOrder = shopIsActive && shopCanvas != null
                ? shopCanvas.sortingOrder - 2
                : tutorialCanvasOriginalOrder;
        }

        previousShopActive = shopIsActive;
    }

    private void CreateHeaderElements()
    {
        TMP_Text template = shopContent.GetComponentInChildren<TMP_Text>(true);
        if (template == null)
        {
            Debug.LogWarning("Shop needs a TMP text component to style its header.");
            return;
        }

        CreateImage("AccountBalanceBackground", new Vector2(0f, 210f),
            new Vector2(450f, 66f), balanceBackgroundSprite, Color.white);

        clockText = CreateText(template, "ShopClock", new Vector2(-170f, 422f),
            new Vector2(105f, 32f), 20f, ShopBrown, TextAlignmentOptions.Left);
        purchaseMessageText = CreateText(template, "PurchaseMessage", new Vector2(0f, 270f),
            new Vector2(450f, 42f), 21f, ShopGreen, TextAlignmentOptions.Left);
        balanceText = CreateText(template, "AccountBalance", new Vector2(0f, 210f),
            new Vector2(420f, 54f), 22f, Color.white, TextAlignmentOptions.Left);
    }

    private TMP_Text CreateText(TMP_Text template, string objectName, Vector2 position,
        Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment)
    {
        GameObject textObject = Instantiate(template.gameObject, shopContent);
        textObject.name = objectName;
        textObject.SetActive(true);

        TMP_Text text = textObject.GetComponent<TMP_Text>();
        RectTransform rect = text.rectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        text.text = string.Empty;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.enableAutoSizing = true;
        text.fontSizeMin = fontSize * 0.75f;
        text.fontSizeMax = fontSize;
        text.raycastTarget = false;
        return text;
    }

    private void CreateImage(string objectName, Vector2 position, Vector2 size,
        Sprite sprite, Color color)
    {
        if (sprite == null)
            return;

        GameObject imageObject = new GameObject(objectName,
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(shopContent, false);

        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        Image image = imageObject.GetComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
    }

    private void UpdateHeader()
    {
        if (shopContent == null || GameManager.Instance == null)
            return;

        if (clockText != null)
            clockText.text = GameManager.Instance.GetClockTimeAfterSeconds(0f);

        if (balanceText != null)
            balanceText.text = $"Account balance: {GameManager.Instance.GetMoney()} €";

        if (purchaseMessageText != null && Time.unscaledTime >= purchaseMessageVisibleUntil)
            purchaseMessageText.text = string.Empty;
    }

    private void OnPurchaseResolved(ShopItem item, bool success)
    {
        if (purchaseMessageText == null)
            return;

        bool isDelivery = item is ConsumableItem consumable &&
                          !consumable.applyImmediately && consumable.deliveryPrefab != null;
        if (success && !isDelivery)
        {
            purchaseMessageText.text = string.Empty;
            purchaseMessageVisibleUntil = 0f;
            return;
        }

        purchaseMessageText.text = success
            ? "Will be delivered to your doorstep!"
            : "Not enough balance on your account!";
        purchaseMessageText.color = success ? ShopGreen : new Color32(235, 30, 35, 255);
        purchaseMessageVisibleUntil = Time.unscaledTime + 2f;
    }
}


using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopItemButton : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopItem item;

    private TMP_Text itemDetailsText;
    private Image statusImage;
    private TMP_Text statusGlyph;
    private int shownState = -1;
    private int resultState = AvailableState;
    private bool hasPurchaseResult;
    private float resultVisibleUntil;

    private const int AvailableState = 0;
    private const int PurchasedState = 1;
    private const int UnaffordableState = 2;

    public void BuyItem()
    {
        if (shopManager == null || item == null)
        {
            Debug.LogWarning("ShopManager oder Item fehlt!");
            return;
        }

        shopManager.TryPurchase(item);
    }

    private void OnEnable()
    {
        if (shopManager != null)
            shopManager.PurchaseResolved += OnPurchaseResolved;
    }

    private void OnDisable()
    {
        if (shopManager != null)
            shopManager.PurchaseResolved -= OnPurchaseResolved;
    }

    private void Start()
    {
        if (item != null)
        {
            Image rowImage = GetComponent<Image>();
            if (rowImage != null && shopManager != null && shopManager.RowBackgroundSprite != null)
            {
                rowImage.sprite = shopManager.RowBackgroundSprite;
                rowImage.color = Color.white;
                rowImage.preserveAspect = false;
            }

            if (itemIcon != null)
            {
                itemIcon.sprite = item.icon;
                RectTransform iconRect = itemIcon.rectTransform;
                iconRect.anchoredPosition = new Vector2(-174f, 0f);

                if (item.itemName.IndexOf("speed", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    iconRect.sizeDelta = new Vector2(32f, 48f);
                    iconRect.anchoredPosition = new Vector2(-191f, 0f);
                    CreateSecondSpeedArrow(itemIcon.sprite);
                }
                else
                {
                    iconRect.sizeDelta = new Vector2(56f, 56f);
                }
            }

            itemDetailsText = GetComponentInChildren<TMP_Text>(true);
            if (itemDetailsText != null)
            {
                itemDetailsText.text = $"{item.itemName.Trim()}\n<size=75%><color=#B8C4D4>{item.description}</color></size>\n{item.price} €";
                itemDetailsText.color = Color.white;
                itemDetailsText.alignment = TextAlignmentOptions.Left;

                RectTransform textRect = itemDetailsText.rectTransform;
                textRect.anchorMin = new Vector2(0f, 0f);
                textRect.anchorMax = new Vector2(1f, 1f);
                textRect.offsetMin = new Vector2(108f, 3f);
                textRect.offsetMax = new Vector2(-62f, -3f);
            }
        }

        CreateStatusIndicator();
        RefreshStatusIndicator();
    }

    private void Update()
    {
        RefreshStatusIndicator();
    }

    private void OnPurchaseResolved(ShopItem resolvedItem, bool success)
    {
        if (resolvedItem != item)
            return;

        resultState = success ? PurchasedState : UnaffordableState;
        hasPurchaseResult = true;
        resultVisibleUntil = success ? 0f : Time.unscaledTime + 2f;
        RefreshStatusIndicator();
    }

    private void CreateStatusIndicator()
    {
        GameObject iconObject = new GameObject("ShopActionIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        iconObject.transform.SetParent(transform, false);
        iconObject.transform.SetAsLastSibling();

        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(1f, 0.5f);
        iconRect.anchorMax = new Vector2(1f, 0.5f);
        iconRect.pivot = new Vector2(1f, 0.5f);
        iconRect.anchoredPosition = new Vector2(-22f, 0f);
        iconRect.sizeDelta = new Vector2(52f, 52f);

        statusImage = iconObject.GetComponent<Image>();
        statusImage.raycastTarget = false;
        statusImage.preserveAspect = true;

        GameObject glyphObject = new GameObject("FallbackGlyph", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        glyphObject.transform.SetParent(iconObject.transform, false);
        RectTransform glyphRect = glyphObject.GetComponent<RectTransform>();
        glyphRect.anchorMin = Vector2.zero;
        glyphRect.anchorMax = Vector2.one;
        glyphRect.offsetMin = Vector2.zero;
        glyphRect.offsetMax = Vector2.zero;

        statusGlyph = glyphObject.GetComponent<TextMeshProUGUI>();
        statusGlyph.raycastTarget = false;
        statusGlyph.alignment = TextAlignmentOptions.Center;
        statusGlyph.fontSize = 38f;
        if (itemDetailsText != null)
            statusGlyph.font = itemDetailsText.font;
    }

    private void CreateSecondSpeedArrow(Sprite sprite)
    {
        if (sprite == null)
            return;

        GameObject secondArrow = new GameObject("SpeedBoostSecondArrow",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        secondArrow.transform.SetParent(transform, false);
        secondArrow.transform.SetAsLastSibling();

        RectTransform rect = secondArrow.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(-156f, 0f);
        rect.sizeDelta = new Vector2(32f, 48f);

        Image image = secondArrow.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private void RefreshStatusIndicator()
    {
        if (statusImage == null || statusGlyph == null || shopManager == null || item == null)
            return;

        int state = hasPurchaseResult &&
                    (resultState != UnaffordableState || Time.unscaledTime < resultVisibleUntil)
            ? resultState
            : AvailableState;

        if (state == shownState)
            return;

        shownState = state;
        Sprite stateSprite = state switch
        {
            AvailableState => shopManager.AvailableIcon,
            PurchasedState => shopManager.PurchasedIcon,
            _ => shopManager.UnaffordableIcon
        };

        statusImage.sprite = stateSprite;
        statusImage.enabled = stateSprite != null;
        statusGlyph.text = stateSprite != null ? string.Empty : state switch
        {
            AvailableState => "+",
            PurchasedState => "✓",
            _ => "×"
        };
        statusGlyph.color = state switch
        {
            AvailableState => new Color32(0, 210, 45, 255),
            PurchasedState => new Color32(0, 210, 45, 255),
            _ => new Color32(235, 30, 35, 255)
        };
    }
}

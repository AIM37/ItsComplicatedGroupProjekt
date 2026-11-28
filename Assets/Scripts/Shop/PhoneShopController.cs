using UnityEngine.InputSystem;
using UnityEngine;

public class PhoneShopController : MonoBehaviour
{
    [SerializeField] private GameObject shopPanel;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
        {
            ToggleShop();
        }
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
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
        }
    }

    public bool GetShopActive()
    {
        return shopPanel.activeSelf;
    }
}
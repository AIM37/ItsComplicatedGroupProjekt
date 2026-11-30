
using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class InventoryManager : MonoBehaviour
{
    private int selectedIndex = 0;
    [SerializeField] private GameObject cigarettesTrapPrefab;

    private void Update()
    {
        List<InventoryEntry> items = GameManager.Instance.GetInventory().GetInventoryList();

        if (!GameManager.Instance.GetMovementAllowed() || !GameManager.Instance.GetWaveRunning() || items.Count == 0) 
        {
            return;
        }

        //Failsafe, falls was schief gehen sollte (sollte eigentlich nicht passieren
        selectedIndex = Mathf.Clamp(selectedIndex, 0, items.Count - 1);

        if (Keyboard.current.tabKey.wasPressedThisFrame) ChangeItem(items);

        if (Keyboard.current.eKey.wasPressedThisFrame) UseItem(items[selectedIndex]);
    }

    private void ChangeItem(List<InventoryEntry> items)
    {
        items[selectedIndex].UnSelect();
        selectedIndex = (selectedIndex + 1) % items.Count;
        items[selectedIndex].Select();
    }

    private void UseItem(InventoryEntry currentItem)
    {
        if (!IsNearWorkDesk())
        {
            if (!IsNearChild(currentItem))
            {
                UseCurrentItem(currentItem);
            }

            List<InventoryEntry> items = GameManager.Instance.GetInventory().GetInventoryList();
            if (items.Count == 0) return;
            selectedIndex = Mathf.Clamp(selectedIndex, 0, items.Count - 1);
            items[selectedIndex].Select();
        }
        GameManager.Instance.UpdateText(currentItem);
    }

    private static void UseCurrentItem(InventoryEntry currentItem) => currentItem.item.GetComponent<Collectible>().UseItem(currentItem.item);

    private bool IsNearChild(InventoryEntry currentItem)
    {
        var allChilder = GameManager.Instance.GetAllChildren();
        foreach (Child child in allChilder) //es sollte bestenfalls immer nur ein Kind auf einmal in reichweite sein
        {
            if (child.GivePlayerInRange())
            {
                foreach (ChildNeed need in child.wantedItems)
                {
                    if (need.neededItem.name == currentItem.item.name.Replace("(Clone)", "").Trim())
                    {
                        UseCurrentItem(currentItem);
                        GameManager.Instance.PlopSound();
                    }
                }
                GameManager.Instance.ErrorSound();
                return true;
            }
        }
        return false;
    }


    private bool IsNearWorkDesk()
    {
        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, 0.2f);

        foreach (Collider2D collider in nearbyColliders)
        {
            if (collider.GetComponentInParent<WorkDesk>() != null) return true;
        }

        return false;
    }
}
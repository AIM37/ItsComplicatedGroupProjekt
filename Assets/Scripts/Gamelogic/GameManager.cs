using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Gameobjects")]

    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private ChildManager childManager;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private PhoneShopController phoneShopController;
    [SerializeField] private BackgroundMusic backgroundMusic;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CheckForNullables();
    }

    private void Update()
    {
        //GiveAllValues();
    }

    public void Collect(GameObject resource) => playerManager.Collect(resource);

    public void AddStress(int amount) => playerManager.AddStress(amount);

    public void PauseGameplay() => waveManager.PauseGameplay();

    public void ResumeGameplay() => waveManager.ResumeGameplay();

    public bool GetWaveRunning()
    {
        return waveManager.GetWaveRunning();
    }

    public string GetClockTimeAfterSeconds(float additionalSeconds)
    {
        return waveManager.GetClockTimeAfterSeconds(additionalSeconds);
    }

    public int GetStress()
    {
        return playerManager.GetStress();
    }

    public int GetMaxStress()
    {
        return playerManager.GetMaxStress();
    }

    public int GetMoney()
    {
        return playerManager.GetInventory().GetMoney();
    }

    public List<Child> GetAllChildren() => childManager.GetChildList();

    //Muss Hardcoding geändert werden
    public List<ChildNeed> GetChildValue1()
    {
        List<Child> allChilds = childManager.GetChildList();

        //Das musst man machen, wenn man die einzelnen Bedürfnisse der Kinder braucht
        foreach (Child child in allChilds)
        {
            List<ChildNeed> allNeedsOfChild = new List<ChildNeed>();
            foreach (ChildNeed need in child.wantedItems)
            {
                allNeedsOfChild.Add(need);
                //Den namen des gewollten Items bekommt man mit "need.neededItem.name;" und den Wert wie glücklich es ist mit "need.currentStat"

            }
            return allNeedsOfChild;
        }
        return null;
    }

    public Inventory GetInventory()
    {
        return playerManager.GetInventory();
    }

    public bool GetMovementAllowed()
    {
        if (phoneShopController.GetShopActive()) return false;
        return true;
    }

    public bool CheckForSadChild()
    {
        if (childManager.CheckForSadChild()) return true;
        return false;
    }
    public void DeactivateUnimportendUI()
    {
        if (phoneShopController.GetShopActive()) phoneShopController.ToggleShop();
    }

    public void ShowItemTutorial(GameObject item) => childManager.ShowTutorial(item);

    public void CompleteItemTutorial() => childManager.CompleteTutorial();

    public void UpdateText(InventoryEntry entry) => playerManager.GetInventory().TextChange(entry);

    public bool AllowPause()
    {
        return waveManager.AllowPause();
    }

    public void ActivateMusic() => backgroundMusic.CheckForActivateMusic();
    public void MuteMusic() => backgroundMusic.CheckForMuteMusic();


    private void CheckForNullables()
    {
        if (playerManager == null) throw new InvalidOperationException(nameof(playerManager) + " fehlt");
        if (childManager == null) throw new InvalidOperationException(nameof(childManager) + " fehlt");
    }


}

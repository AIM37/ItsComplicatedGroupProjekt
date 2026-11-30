using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.RuleTile.TilingRuleOutput;

[CreateAssetMenu(fileName = "Child", menuName = "Scriptable Objects/Child")]
public class Child : ScriptableObject
{
    public string childName;
    public Sprite sprite;
    public Vector2 position;
    public float scale = 1f;
    public List<ChildNeed> wantedItems;
    public GameObject ePrompt;
    public GameObject happyHeart;
    private float heartDuration;
    private bool playerInRange = false;

    public void UnofficialUpdate()
    {

        foreach (ChildNeed need in wantedItems)
        {

            need.intervaltimer += Time.deltaTime;
            if (need.intervaltimer >= need.intervalStat)
            {
                need.intervaltimer = 0f;

                need.currentStat = Mathf.Max(0f, need.currentStat - 5f);
            }
            if (need.giveTimer > 0f)
            {
                need.giveTimer -= Time.deltaTime;
            }
        }
    }

    public bool satisfyNeedCheck(string itemName)
    {
        if (GivePlayerInRange())
        {
            foreach (ChildNeed need in wantedItems)
            {
                if (need.neededItem.name == itemName)
                {
                    need.SatisfyNeed();
                    GameManager.Instance.CompleteItemTutorial();
                    var newChild = new GameObject(name);
                    return true;
                }
            }
        }
        return false;
    }
    public void activePlayerInRange() => playerInRange = true;
    public void deactivePlayerInRange() => playerInRange = false;
    public bool GivePlayerInRange() => playerInRange;
}

[Serializable]
public class ChildNeed
{
    public GameObject neededItem;
    [SerializeField][Range(0, 100)] private float defaultCurrentStat = 60f;
    [HideInInspector] [Range(0, 100)] public float currentStat;
    public float intervalStat;
    [HideInInspector] public float intervaltimer = 0f;
    [HideInInspector] public float giveTimer = 0f;

    public void SatisfyNeed()
    {
        currentStat = Mathf.Max(0f, currentStat + 5f);
        GameManager.Instance.ChildHappySound();
    }

    public float GiveDefaultCurrentStat()
    {
        return defaultCurrentStat;
    }
}
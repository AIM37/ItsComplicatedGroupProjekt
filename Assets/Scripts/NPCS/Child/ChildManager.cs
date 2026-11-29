using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class ChildManager : MonoBehaviour
{
    [SerializeField] private List<Child> childern;
    [SerializeField] private GameObject tutorialArrowPrefab;
    [SerializeField] private GameObject tutorialText;

    private Dictionary<Child, GameObject> tutorialArrows = new();
    private bool tutorialStarted = false;
    private bool tutorialCompleted = false;
    private Child tutorialChild;

    private void Start()
    {
        
        foreach(Child child in childern)
        {
            SpawnChild(child);
        }
    }
    private void Update()
    {
        if (GameManager.Instance.GetWaveRunning())
        {
            foreach (var child in childern)
            {
                child.UnofficialUpdate();
            }
        }
        if (tutorialStarted && !tutorialCompleted && tutorialChild != null)
        {
            tutorialArrows[tutorialChild].SetActive(
                !tutorialChild.GivePlayerInRange()
            );
        }
    }

    void SpawnChild(Child child)
    {
        Vector3 ePromptOffset = new Vector3(0f, 1f, 0f);
        foreach (ChildNeed need in child.wantedItems)
        {
            need.currentStat = need.GiveDefaultCurrentStat();
        }
        var newChild = new GameObject(child.name);
        var sortingLayer = newChild.AddComponent<SpriteRenderer>();
        sortingLayer.sprite = child.sprite;
        sortingLayer.sortingOrder = 2;
        var collider = newChild.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(10f, 10f);
        newChild.transform.SetParent(transform, false);
        newChild.transform.localPosition = child.position;
        newChild.transform.localScale = new Vector3(child.scale, child.scale, 1f);
        GameObject instantiate = Instantiate(child.ePrompt, newChild.transform.position + ePromptOffset, Quaternion.identity, transform);
        newChild.AddComponent<ChildObject>().Init(child, this, instantiate);

        GameObject arrow = Instantiate(
        tutorialArrowPrefab,
        newChild.transform.position + new Vector3(0f, 0.9f, 0f),
        Quaternion.identity,
        transform
        );

        arrow.SetActive(false);
        tutorialArrows[child] = arrow;
    }

    public bool CheckForSadChild()
    {
        foreach(Child child in childern)
        {
            foreach(ChildNeed need in child.wantedItems)
            {
                if (need.currentStat <= 0)
                {
                    return true;
                }
            }
        }
        return false;
    }

    public List<Child> GetChildList()
    {
        return childern;
    }

    public void ShowTutorial(GameObject item)
    {
        if (tutorialStarted || tutorialCompleted)
            return;

        string itemName = item.name.Replace("(Clone)", "").Trim();

        foreach (Child child in childern)
        {
            foreach (ChildNeed need in child.wantedItems)
            {
                if (need.neededItem.name == itemName)
                {
                    tutorialChild = child;
                    tutorialArrows[child].SetActive(true);
                    tutorialText.SetActive(true);
                    tutorialStarted = true;
                    return;
                }
            }
        }
    }

    public void CompleteTutorial()
    {
        if (!tutorialStarted)
            return;

        foreach (GameObject arrow in tutorialArrows.Values)
        {
            arrow.SetActive(false);
        }
        tutorialText.SetActive(false);
        tutorialCompleted = true;
    }
    
}

using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    private const int maxLeben = 100;
    [SerializeField][Range(0, maxLeben)] private int leben = 50;
    [SerializeField] private Inventory inventory;

    public void Collect(GameObject item)
    {
        if (item.GetComponent<Collectible>() == null)
        {
            Debug.LogError($"{item} hat kein Script");
            return;
        }
        Collectible script = item.GetComponent<Collectible>();

        if (script.instantUse)
        {
            script.UseItem(item);
        }
        else
        {
            inventory.AddItem(item);
            GameManager.Instance.ShowItemTutorial(item);
        }
    }

    public void AddLeben(int amount)
    {
        leben = Mathf.Clamp(leben + amount, 0, 100);
    }

    public int GetLeben()
    {
        return leben;
    }

    public int GetMaxLeben()
    {
        return maxLeben;
    }

    public Inventory GetInventory()
    {
        return inventory;
    }
}

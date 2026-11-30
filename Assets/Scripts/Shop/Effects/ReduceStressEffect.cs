
using UnityEngine;

[CreateAssetMenu(fileName = "NewReduceStressEffect",
    menuName = "Shop/Effects/Reduce Stress")]
    
public class ReduceStressEffect : ItemEffect
{
    [SerializeField] private int HealthIncrease = 25;

    public override void ApplyEffect(GameObject target)
    {
        GameManager.Instance.AddHealth(HealthIncrease);

        Debug.Log($"Stress wurde um {HealthIncrease} reduziert!");
    }
}

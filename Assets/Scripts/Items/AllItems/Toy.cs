using UnityEngine;

public class Toy : Collectible
{
    public override bool ItemEffect()
    {
        var allChilder = GameManager.Instance.GetAllChildren();
        foreach (Child child in allChilder) //es sollte bestenfalls immer nur ein Kind auf einmal in reichweite sein
        {
            bool checkIfSatisfied = child.satisfyNeedCheck(this.gameObject.name.Replace("(Clone)", "").Trim());
            if (checkIfSatisfied) return true;
        }
        return false;
    }
}

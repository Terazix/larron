using UnityEngine;

public class Money_Bonus : Object_SpecialEffect
{
    public override void OnBroken()
    {
        ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.ThrowMoney, transform.position);
    }
}

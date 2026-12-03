using UnityEngine;

public class Poop : Object_SpecialEffect
{
    public override void OnBroken() 
    {
        AllSuccess.Instance.AddCounter(EnumSuccess.CHITJUTSU);
    }
}

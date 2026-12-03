using UnityEngine;

public class Rake : Object_SpecialEffect
{
    public override void OnTrapTriggered(GameObject target, TrapEffectType effectType) 
    {
        AllSuccess.Instance?.AddCounter(EnumSuccess.VIEUX_GAG);
    }
}

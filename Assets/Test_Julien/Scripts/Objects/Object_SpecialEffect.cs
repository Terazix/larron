using UnityEngine;

public class Object_SpecialEffect : MonoBehaviour
{
    public virtual void OnPickedUp() { }
    public virtual void OnDropped() { }
    public virtual void OnThrown() { }
    public virtual void OnBroken() { }
    public virtual void OnTrapTriggered(GameObject target, TrapEffectType effectType) { }
    public virtual void OnSpin() { }
}
using UnityEngine;

public interface I_Trap
{
    public TrapEffectType GetTrapEffect { get; }

    // Effet lorsque le piege s'active
    void TrapEffect();

    // Effet après activation: refresh ? Destroy ?
    void EffectAfterActivation();
}

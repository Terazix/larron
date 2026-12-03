using UnityEngine;

public interface I_TrapReceiver
{
    void ReceiveTrapEffect(TrapEffectType trapEffectType);
    Collider GetTrapReceiverCollider();
}
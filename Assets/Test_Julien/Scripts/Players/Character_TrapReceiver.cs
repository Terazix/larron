using UnityEngine;

public class Character_TrapReceiver : MonoBehaviour, I_TrapReceiver
{
    [Header("Trap Receiver")]
    [SerializeField] private Collider _trapReceiverCollider;

    private void Reset()
    {
        if (_trapReceiverCollider == null)
        {
            _trapReceiverCollider = GetComponent<Collider>();
        }
    }

    public void ReceiveTrapEffect(TrapEffectType trapEffectType)
    {
        Debug.Log($"[{GetOwnerName()}] a activé un piège de type [{trapEffectType}]");
    }

    public Collider GetTrapReceiverCollider()
    {
        return _trapReceiverCollider;
    }

    private string GetOwnerName()
    {
        if (transform.root != null)
        {
            return transform.root.name;
        }

        return gameObject.name;
    }
}
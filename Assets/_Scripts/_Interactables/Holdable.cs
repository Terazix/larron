using UnityEngine;

public enum HoldType
{
    Light,
    Heavy,
    SuperHeavy,
    None
}

public static class HoldTypeMoveMultiplier
{
    public static float GetMultiplier(HoldType type)
    {
        return type switch
        {
            HoldType.Light => 1f,
            HoldType.Heavy => 0.6f,
            HoldType.SuperHeavy => 0.4f,
            _ => 1f
        };
    }
}

public class Holdable : MonoBehaviour, IInteractable
{
    [SerializeField] Outline _outline;
    public GameObject Self { get => transform.gameObject; }
    public virtual InteractType InteractType { get; }
    [field: SerializeField] public virtual HoldType HoldType { get; protected set; }

    public Outline Outline => _outline;

    protected Transform _holdLock;
    protected bool _beingHeld;

    public bool Interact(Transform lockPos)
    {
        _beingHeld = true;
        _holdLock = lockPos;
        OnHold();
        return true;
    }

    public bool StopInteract(float holdTime = 0, Vector3 direction = new())
    {
        _beingHeld = false;
        _holdLock = null;
        OnStopHold(holdTime, direction);
        return true;
    }

    protected virtual void OnHold()
    {
        
    }

    protected virtual void OnStopHold(float holdTime, Vector3 direction = new())
    {
        
    }
}

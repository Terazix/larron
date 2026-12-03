using System;
using UnityEngine;

[Flags]
public enum InteractType
{
    Carry = (1 << 0),
    Move = (1 << 1),
    Simple = (1 << 2),
    None = (1 << 3)
}

public interface IInteractable
{
    public Outline Outline { get; }

    public abstract InteractType InteractType { get; }

    public bool Interact(Transform lockPos = null);
    public bool StopInteract(float holdTime = 0, Vector3 direction = new());
}
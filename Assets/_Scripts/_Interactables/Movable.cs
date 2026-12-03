using System;
using UnityEngine;

public class Movable : Holdable
{
    private Rigidbody _rigidBody;
    private BoxCollider _collider;
    private Vector3 _colliderBounds;
    private Vector3 _lockOldPos;
    private Quaternion _baseRotation;

    public override InteractType InteractType { get; } = InteractType.Move;
    public override HoldType HoldType { get; protected set; } = HoldType.SuperHeavy;

    void Start()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _collider = GetComponent<BoxCollider>();
        _colliderBounds = _collider.bounds.extents;
    }

    void Update()
    {
        if (!_beingHeld)
            return;

        transform.rotation = _baseRotation;

        if (_rigidBody.linearVelocity.y < -1f)
            StopInteract(); 
    }

    protected override void OnHold()
    {
        base.OnHold();
        _baseRotation = transform.rotation;
        transform.parent = _holdLock;
        Vector3 holdDirection = transform.position - _holdLock.position;
        holdDirection = new Vector3(holdDirection.x > _colliderBounds.x || holdDirection.x < -_colliderBounds.x ? Math.Sign(holdDirection.x) : holdDirection.x / _colliderBounds.x,
                                    0, 
                                    holdDirection.z > _colliderBounds.z || holdDirection.z < -_colliderBounds.z ? Math.Sign(holdDirection.z) : holdDirection.z / _colliderBounds.z);

        transform.position = Vector3.Scale(_holdLock.position + Vector3.Scale(_colliderBounds, holdDirection), new Vector3(1, 0, 1)) + Vector3.Scale(transform.position, new Vector3(0, 1, 0));
        _collider.excludeLayers = LayerMask.GetMask("Player");
    }

    protected override void OnStopHold(float holdTime, Vector3 direction = new())
    {
        base.OnStopHold(holdTime);
        transform.parent = null;
        _collider.excludeLayers = LayerMask.GetMask("Nothing");
    }
}
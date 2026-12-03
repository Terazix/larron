using System;
using Unity.Mathematics;
using UnityEngine;

public class Grabable : Holdable
{
    [SerializeField] private float perfectThrowThreshold = 0.9f;
    [SerializeField] private float throwMultiplier = 4f;
    [SerializeField] private float perfectMultiplier = 1.5f;
    [SerializeField] private Transform baseParent = null;

    public override InteractType InteractType { get; } = InteractType.Carry;
    public Action GrabbedAction { get; set; }
    public Action UngrabbedAction { get; set; }

    private Rigidbody _rigidbody;
    private Collider _collider;
    private I_Portable _portable;


    void Awake()
    {
        _rigidbody = transform.GetComponent<Rigidbody>();
        _collider = transform.GetComponent<Collider>();
        _portable = GetComponent<I_Portable>();
    }

    protected override void OnHold()
    {
        base.OnHold();
        transform.parent = _holdLock;
        transform.rotation = _holdLock.localRotation;
        transform.position = _holdLock.position + Vector3.Scale(_collider.bounds.extents, transform.up);
        _rigidbody.isKinematic = true;
        _collider.isTrigger = true;

        if (_portable != null)
        {
            _portable.ObjectPickUp();
        }
        GrabbedAction?.Invoke();
    }

    protected override void OnStopHold(float holdTime, Vector3 direction)
    {
        base.OnStopHold(holdTime, direction);
        transform.parent = baseParent;
        _rigidbody.isKinematic = false;
        if (holdTime < perfectThrowThreshold)
        {
            _rigidbody.AddForce(
                (direction + transform.up * 0.3f) *
                holdTime *
                throwMultiplier
            );

            _portable?.ObjectShoot();
        }
        else if (holdTime < 1f)
        {
            _rigidbody.AddForce(
                (direction + transform.up * 0.5f) *
                throwMultiplier *
                perfectMultiplier *
                0.5f
            );

            ChaosSystem.Instance?.CreateDelayChaosPoint(ChaosAction.PerfectThrow, _rigidbody.position,0.5f);

            _portable?.ObjectShoot();
        }
        else
        {
            _portable?.ObjectDrop();
        }
        UngrabbedAction?.Invoke();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!_beingHeld)
            _collider.isTrigger = false;
    }
}
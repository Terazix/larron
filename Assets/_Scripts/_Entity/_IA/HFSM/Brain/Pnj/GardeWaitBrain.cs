using UnityEngine;

public class GardeWaitBrain : PnjSecurityBrain
{
    [SerializeField] private Transform larron;

    bool _canChase = false;

    Vector3 _idlePosition;

    public Vector3 LarronPosition => larron.position;

    public Vector3 IdlePosition => _idlePosition;

    public bool CanChase => _canChase;
    public bool ShowLarron => larron != null;

    protected override void Awake()
    {
        base.Awake();

        _idlePosition = transform.position;

        GardeWait_CanPassToChase canPassToChase = new();

        Transition transitionToSecurity = new(0);
        Condition condition = new();
        condition.AddOperation(canPassToChase, OPERATION_HFSM.NULL);

        transitionToSecurity.AddCondition(condition);

        AddModeTransition<GardeWaitSecurityMode>(transitionToSecurity);

        AddMode<GardeWaitWorkMode>();

        ChangeMode(typeof(GardeWaitWorkMode));
    }

    public void SetCanChase(bool value)
    {
        _canChase = value;
    }

    public void SetLarron(Transform transform)
    {
        larron = transform;
    }
}

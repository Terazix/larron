using UnityEngine;

public class GardeBrain : PnjSecurityBrain
{
    [Header("Garde")]
    [SerializeField] private MoveGardeController _moveGardeController;
    [SerializeField] private float _lookAroundDuration = 1.5f;
    [SerializeField] private float _catchDistance = 1f;
    [SerializeField] private float _patrolArriveDistance = 0.35f;

    [Header("Runtime")]
    [SerializeField] private bool _hasDetectedLarron;
    [SerializeField] private bool _hasCaughtLarron;

    private Transform _larronTarget;
    private float _lookAroundEndTime;

    public MoveGardeController MoveGardeController => _moveGardeController;
    public Transform LarronTarget => _larronTarget;
    public bool HasDetectedLarron => _hasDetectedLarron && _larronTarget != null;
    public bool HasCaughtLarron => _hasCaughtLarron;

    protected override void Awake()
    {
        base.Awake();

        AddGlobalTransition<Garde_Security>(new Garde_HasDetectedLarron(), 0);
        AddGlobalTransition<Garde_Work>(new Garde_HasCaughtLarron(), 1);

        ChangeMode(typeof(Garde_Work));
    }

    private void AddGlobalTransition<T>(IAStateCondition condition, int priority) where T : Mode
    {
        Transition transition = new(priority);
        Condition c = new();
        c.AddOperation(condition, OPERATION_HFSM.NULL);
        transition.AddCondition(c);
        AddModeTransition<T>(transition);
    }

    public void DetectLarron(Transform target)
    {
        if (target == null) return;

        _larronTarget = target;

        _hasDetectedLarron = true;
    }

    public void LoseLarron()
    {
        _hasDetectedLarron = false;
        _larronTarget = null;
        _hasCaughtLarron = false;
    }

    public void SetNextPatrolDestination()
    {
        if (_moveGardeController == null) return;

        _moveGardeController.SetNextDestination();
    }

    public bool HasArrivedToPatrolTarget()
    {
        if (Agent == null) return false;
        if (Agent.pathPending) return false;

        if (Agent.remainingDistance > _patrolArriveDistance) return false;

        return !Agent.hasPath || Agent.velocity.sqrMagnitude <= 0.01f;
    }

    public void StartLookAround()
    {
        StopGuardMovement();
        _lookAroundEndTime = Time.time + _lookAroundDuration;
    }

    public bool IsLookAroundDone()
    {
        return Time.time >= _lookAroundEndTime;
    }

    public override void ChaseTarget(Vector3 targetPos)
    {
        if (Agent == null) return;

        Agent.isStopped = false;
        Agent.SetDestination(targetPos);
    }

    public void UpdateChase()
    {
        if (!HasDetectedLarron) return;

        ChaseTarget(_larronTarget.position);
    }

    public bool IsLarronInCatchRange()
    {
        if (!HasDetectedLarron) return false;

        return Vector3.Distance(transform.position, _larronTarget.position) <= _catchDistance;
    }

    public void StopGuardMovement()
    {
        if (_moveGardeController != null)
        {
            _moveGardeController.StopMovement();
            return;
        }

        if (Agent == null) return;
        Agent.isStopped = true;
        Agent.ResetPath();
    }

    public void SetHasCaughtLarron(bool value)
    {
        _hasCaughtLarron = value;
    }

    public void ClearLarron()
    {
        _hasDetectedLarron = false;
        _larronTarget = null;
    }
}

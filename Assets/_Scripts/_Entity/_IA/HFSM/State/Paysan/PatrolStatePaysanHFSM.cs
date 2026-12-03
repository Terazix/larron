using UnityEngine;

public class PatrolStatePaysanHFSM : MoveToState
{
    private PaysanBrain _paysan;

    private float _patrolTimer = 0f;
    private float _patrolDuration = 15f;
    private int _currentWaypointIndex = 0;

    private MovePaysanController _moveController;

    public PatrolStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        Debug.Log("Paysan: PatrolState Start");

        _patrolTimer = 0f;
        _currentWaypointIndex = 0;

        _paysan.SetIsPerformingAction(false);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
        _paysan.SetIsNearLarron(false);
        _paysan.SetIsCatchCompleted(false);
        _paysan.SetIsChaseTimedOut(false);
        _paysan.SetIsPatrolCompleted(false);

        _moveController = _paysan.GetMoveController();

        SetNextPatrolDestination();

        base.Start();
    }

    public override void Update()
    {
        if (_moveController == null) return;

        _patrolTimer += Time.deltaTime;

        if (_patrolTimer >= _patrolDuration)
        {
            Debug.Log("Paysan: Patrol completed, returning to work");
            _paysan.SetIsPatrolCompleted(true);
            return;
        }

        if (_moveController.CanMove() == false)
        {
            _currentWaypointIndex = (_currentWaypointIndex + 1) % _moveController.GetPlantationCount();
            SetNextPatrolDestination();
        }
    }

    public override void Exit()
    {
        Debug.Log("Paysan: PatrolState Exit");

        _paysan.SetIsPatrolCompleted(false);
        _paysan.SetIsFieldRansacked(false);

        base.Exit();
    }

    private void SetNextPatrolDestination()
    {
        if (_moveController == null) return;
        if (_moveController.GetPlantationCount() == 0) return;

        Vector3 destination = _moveController.GetPlantationPositionByIndex(_currentWaypointIndex);
        _moveController.SetDestination(destination);
    }
}

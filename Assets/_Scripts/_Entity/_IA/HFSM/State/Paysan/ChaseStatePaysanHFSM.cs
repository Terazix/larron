using UnityEngine;

public class ChaseStatePaysanHFSM : ChaseState
{
    private PaysanBrain _paysan;

    private Transform _larronTransform;
    private float _chaseTimer = 0f;
    private float _chaseDuration = 8f;
    private float _catchDistance = 1f;

    public ChaseStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        Debug.Log("Paysan: ChaseState Start");

        _chaseTimer = 0f;

        _paysan.SetIsPerformingAction(false);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
        _paysan.SetIsNearLarron(false);
        _paysan.SetIsCatchCompleted(false);
        _paysan.SetIsChaseTimedOut(false);
        _paysan.SetIsPatrolCompleted(false);

        _larronTransform = _paysan.GetLarronTransform();

        if (_larronTransform != null)
        {
            brain.Agent.SetDestination(_larronTransform.position);
        }
        

        base.Start();
    }

    public override void Update()
    {
        //if (_larronTransform == null)
        //{
        //    _paysan.SetIsChaseTimedOut(true);
        //    return;
        //}

        _paysan.GetMoveController().SetDestination(_paysan.Larron.LarronTransform.position);

        //float distance = Vector3.Distance(brain.Agent.transform.position, _larronTransform.position);

        //if (distance <= _catchDistance)
        //{
        //    _paysan.SetIsNearLarron(true);
        //    return;
        //}

        //_chaseTimer += Time.deltaTime;

        //if (_chaseTimer >= _chaseDuration)
        //{
        //    Debug.Log("Paysan: Chase timed out, Larron escaped");
        //    _paysan.SetIsChaseTimedOut(true);
        //}

        base.Update();
    }

    public override void Exit()
    {
        Debug.Log("Paysan: ChaseState Exit");

        _paysan.SetHasArrived(false);
        _paysan.SetIsNearLarron(false);

        _larronTransform = null;
        base.Exit();
    }
}

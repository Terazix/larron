using UnityEngine;

public class PigMoveToState : MoveToState
{
    private PigBrain _pig;

    private float _walkStartTime = 0f;

    public PigMoveToState(PigBrain brain) : base(brain)
    {
        _pig = brain;
    }

    public override void Start()
    {
        Vector3 destination = _pig.FieldArea.GetRdmPointInArea(_pig);

        _pig.MoveController.SetDestination(destination);

        if (_pig.PigCanShit == false)
        {
            _pig.MoveController.SetTarget<IdleAnimalState>();
        }
        else
        {
            float percent = Random.Range(0f, 1f);

            if (percent <= 0.6f)
            {
                _pig.MoveController.SetTarget<IdleAnimalState>();
            }
            else
            {
                _pig.MoveController.SetTarget<PigActionState>();
            }
        }

        base.Start();

        _walkStartTime = Time.time;
    }

    public override void Update()
    {
        bool closeEnough = !_pig.Agent.pathPending && _pig.Agent.remainingDistance <= 0.5f;
        bool walkedTooLong = Time.time - _walkStartTime > 5f;

        if (closeEnough || walkedTooLong)
        {
            _pig.MoveController.SetDestination(_pig.Agent.transform.position);
        }
    }

    public override void Exit()
    {
        _pig.MoveController.SetTarget();


        if (_pig.Agent.enabled && _pig.Agent.isOnNavMesh)
            base.Exit();
    }
}

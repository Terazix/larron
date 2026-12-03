using UnityEngine;

public class MoveToChickenState : MoveToState
{
    private ChickenBrain _animal;

    private float _walkStartTime = 0f;

    public MoveToChickenState(ChickenBrain brain) : base(brain)
    {
        _animal = brain;
    }

    public override void Start()
    {
        FieldAreaAnimal chickenField = _animal.FieldArea;
        Vector3 destination = chickenField != null
            ? chickenField.GetRdmPointInArea(_animal)
            : _animal.FieldArea.GetRdmPointInArea(_animal);

        _animal.MoveController.SetDestination(destination);

        if(_animal.CanSpawnEgg == false)
        {
            _animal.MoveController.SetTarget<IdleAnimalState>();
        }
        else
        {
            float percent = Random.Range(0f, 1f);

            if (percent <= 0.6f)
            {
                _animal.MoveController.SetTarget<IdleAnimalState>();
            }
            else
            {
                _animal.MoveController.SetTarget<LayEggsChickenState>();
            }
        }

        base.Start();

        _walkStartTime = Time.time;
    }

    public override void Update()
    {
        bool closeEnough = !_animal.Agent.pathPending && _animal.Agent.remainingDistance <= 0.5f;
        bool walkedTooLong = Time.time - _walkStartTime > 5f;

        if (closeEnough || walkedTooLong)
        {
            _animal.MoveController.SetDestination(_animal.Agent.transform.position);
        }
    }

    public override void Exit()
    {
        _animal.MoveController.SetTarget();


        if (_animal.Agent.enabled && _animal.Agent.isOnNavMesh)
            base.Exit();
    }
}

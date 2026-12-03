using UnityEngine;

public class MoveToAnimalState : MoveToState
{
    private AnimalBrain _animal;

    public MoveToAnimalState(AnimalBrain brain) : base(brain)
    {
        _animal = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType());

        _animal.MoveController.SetDestination(_animal.FieldArea.GetRdmPointInArea(_animal));    

        if (_animal.MoveController.CanMove() == false)
        {
            _animal.MoveController.SetTarget<IdleAnimalState>();
        }
        else
            base.Start();
    }

    public override void Update()
    {
        if(_animal.MoveController.CanMove() == false)
        {
            _animal.MoveController.SetTarget<IdleAnimalState>();
        }
    }

    public override void Exit()
    {
        Debug.Log("Exit " + GetType());
        _animal.MoveController.SetTarget();

        base.Exit();
    }

    
}

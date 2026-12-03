using UnityEngine;

public class MoveToPoussinState : MoveToState
{
    private PoussinBrain _poussin;

    public MoveToPoussinState(PoussinBrain brain) : base(brain)
    {
        _poussin = brain;
    }

    public override void Start()
    {
        if (_poussin.TryGetRandomMovePointAroundSelf(out Vector3 localTarget))
            _poussin.MoveController.SetDestination(localTarget);
        else if (_poussin.FieldArea != null)
            _poussin.MoveController.SetDestination(_poussin.FieldArea.GetRdmPointInArea(_poussin));

        _poussin.ResetSpeed();

        base.Start();
    }

    public override void Update()
    {
        if (_poussin.MoveController.CanMove() == false)
            _poussin.MoveController.SetTarget<IdlePoussinState>();
    }

    public override void Exit()
    {
        _poussin.MoveController.SetTarget();
        _poussin.StopSpeed();

        base.Exit();
    }
}


using Unity.VisualScripting;
using UnityEngine;

public class GardeWaitIdleState : MoveToState
{
    private GardeWaitBrain _garde;

    private bool _haveActiveIdle = false;
    public GardeWaitIdleState(GardeWaitBrain brain) : base(brain) 
    {
        _garde = brain;
    }

    public override void Start()
    {
        _garde.AnimatorControler.ActiveParameters("Idle");
        _garde.MoveController.SetDestination(_garde.IdlePosition);

        if (_garde.MoveController.CanMove())
            base.Start();
    }

    public override void Exit()
    {
    }

    public override void Update()
    {
        if (_garde.MoveController.CanMove() == false && _haveActiveIdle == false)
        {
            _garde.AnimatorControler.ActiveParameters("Idle");
            _haveActiveIdle = true;
        }
    }
}

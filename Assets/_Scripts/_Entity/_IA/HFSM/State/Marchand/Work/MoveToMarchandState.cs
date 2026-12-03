using UnityEngine;

public class MoveToMarchandState : MoveToState
{
    MarchandBrain _marchand;
    MarchandStall _stall;

    public MoveToMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
        _stall = _marchand.Stall;

    }

    public override void Start()
    {
        if(_marchand.HaveFoodForClient()) return;

        if(_marchand.HaveObject /*&& _forgeron.Tool.IsCompleted*/)
        {
            _marchand.MoveController.SetDestination(_stall.TargetPosition);
            _marchand.MoveController.SetTarget<StallMarchandState>();
        }
        else if (_marchand.HaveOrder || _marchand.HaveLessElement)
        {
            _marchand.MoveController.SetDestination(_marchand.Reserve.TargetPosition);
            _marchand.MoveController.SetTarget<ReserveMarchandState>();
        }
        else
        {
            _marchand.MoveController.SetDestination(_marchand.IdlePosition);
            _marchand.MoveController.SetTarget<IdleMarchandState>();
        }

        base.Start();
    }

    public override void Update()
    {
        //_forgeron.MoveController.CanMove();
    }

    public override void Exit()
    {
        _stall.SetHaveRecupElement(false);

        base.Exit();

        //_forgeron.MoveController.DebugDistance();
    }
}

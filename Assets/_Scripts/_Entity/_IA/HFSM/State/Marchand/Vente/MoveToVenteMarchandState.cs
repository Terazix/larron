using UnityEngine;

public class MoveToVenteMarchandState : MoveToState
{
    private MarchandBrain _marchand;

    public MoveToVenteMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
    }

    public override void Start()
    {
        if (_marchand.MoveController.StateTarget != null)
        {
            if (_marchand.MoveController.StateTarget == typeof(BagState))
            {
                _marchand.MoveController.SetDestination(_marchand.Bag.TargetPosition);
            }
            else if (_marchand.MoveController.StateTarget == typeof(InteractClientMarchandState))
            {
                _marchand.MoveController.SetDestination(_marchand.IdlePosition);
            }
        }
        else if (_marchand.HaveFoodForClient())
        {
            _marchand.MoveController.SetDestination<BagState>(_marchand.Bag.TargetPosition);
        }
        else if (_marchand.HaveBag)
        {
            _marchand.MoveController.SetDestination<InteractClientMarchandState>(_marchand.IdlePosition);
        }

            base.Start();
    }

    public override void Update()
    {
    }
    public override void Exit()
    {
        base.Exit();
    }
}

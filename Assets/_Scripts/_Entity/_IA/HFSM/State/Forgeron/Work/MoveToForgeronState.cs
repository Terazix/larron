using UnityEngine;

public class MoveToStateForgeron : MoveToState
{
    ForgeronBrain _forgeron;
    ForgeStall _stall;

    public MoveToStateForgeron(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
        _stall = _forgeron.Stall;

    }

    public override void Start()
    {
        if (_forgeron.HaveOrder)
        {
            if (_forgeron.HaveToolForClientInStall() || _forgeron.HaveObject && _forgeron.HaveCompletedTool)
            {
                _forgeron.MoveController.SetDestination<StallForgeronState>(_stall.TargetPosition);
                
            }
            else
            {
                _forgeron.MoveController.SetDestination<ReserveStateForgeron>(_forgeron.Reserve.TargetPosition);
            }
        }
        else if(_forgeron.HaveObject && _forgeron.Tool.IsCompleted)
        {
            _forgeron.MoveController.SetDestination<StallForgeronState>(_stall.TargetPosition);
        }
        else if (_forgeron.HaveLessTool)
        {
            _forgeron.MoveController.SetDestination<ReserveStateForgeron>(_forgeron.Reserve.TargetPosition);
        }
        else if (_stall.HaveRecupElement)
        {
            _forgeron.MoveController.SetDestination<IdleForgeronState>(_forgeron.IdlePosition);
        }
        else if(_forgeron.HaveObject == false)
        {
            _forgeron.MoveController.SetDestination<IdleForgeronState>(_forgeron.IdlePosition);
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

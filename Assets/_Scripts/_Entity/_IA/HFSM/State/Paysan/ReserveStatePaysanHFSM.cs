using UnityEngine;

public class ReserveStatePaysanHFSM : IAState
{
    private PaysanBrain _paysan;

    public ReserveStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        _paysan.SetIsPerformingAction(true);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);

        ReserveR reserve = _paysan.GetMoveController().GetReserve();

        _paysan.AnimatorControler.ClearEvent();

        _paysan.AnimatorControler.AddEvent(() =>
        {
            reserve.DepositHarvest();
            _paysan.SetCurrentTool(ToolType.None);
            _paysan.SetIsActionCompleted(true);
        });

        _paysan.AnimatorControler.ActiveParameters("Put");
        
    }

    public override void Update()
    {       
    }

    public override void Exit()
    {
        _paysan.SetIsActionCompleted(false);
        _paysan.SetIsPerformingAction(false);
        
    }
}

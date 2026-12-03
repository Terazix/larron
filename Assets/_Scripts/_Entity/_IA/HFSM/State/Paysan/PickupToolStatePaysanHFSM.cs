using UnityEngine;

public class PickupToolStatePaysanHFSM : IAState
{
    private PaysanBrain _paysan;

    public PickupToolStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        _paysan.SetIsPerformingAction(true);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
        _paysan.GetMoveController().StopMovement();

        Plantation plantation = _paysan.GetCurrentPlantation();

        if (plantation != null)
        {
            ToolType requiredTool = plantation.GetRequiredTool();
            ReserveR reserve = _paysan.GetMoveController().GetReserve();

            _paysan.AnimatorControler.ClearEvent();


            _paysan.AnimatorControler.AddEvent(() =>
            {
                ToolType takenTool = reserve.TakeTool(requiredTool);
                _paysan.SetCurrentTool(takenTool);
                _paysan.SetIsActionCompleted(true);
            });

            _paysan.AnimatorControler.ActiveParameters("Take");
        }
        
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        _paysan.SetIsActionCompleted(false);
        _paysan.SetIsPerformingAction(false);
        _paysan.SetCurrentTarget(PaysanTargetType.Plantation);        
    }
}

using UnityEngine;

public class IdleStatePaysanHFSM : IAState
{
    private PaysanBrain _paysan;

    public IdleStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        _paysan.SetIsPerformingAction(false);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
    }

    public override void Update()
    {
        Plantation nextPlantation = _paysan.GetMoveController().GetNextPlantation();

        if (nextPlantation != null)
        {
            ToolType requiredTool = nextPlantation.GetRequiredTool();

            if (_paysan.GetCurrentTool() == requiredTool)
            {
                _paysan.SetCurrentTarget(PaysanTargetType.Plantation);
            }
            else
            {
                _paysan.SetCurrentTarget(PaysanTargetType.PickupTool);
            }
        }
        
    }

    public override void Exit()
    {
    }
}

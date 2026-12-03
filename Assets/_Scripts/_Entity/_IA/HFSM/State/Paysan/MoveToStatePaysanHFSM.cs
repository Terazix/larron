using UnityEngine;

public class MoveToStatePaysanHFSM : MoveToState
{
    private MovePaysanController _moveController;
    private PaysanBrain _paysan;

    public MoveToStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        //Debug.Log("Paysan: MoveToState Start");
        _paysan.SetIsPerformingAction(false);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
        _moveController = _paysan.GetMoveController();

        switch (_paysan.GetCurrentTarget())
        {
            case PaysanTargetType.Plantation:
            case PaysanTargetType.Water:
            case PaysanTargetType.Plant:
            case PaysanTargetType.Harvest:
                _moveController.SetDestinationToPlantation(_paysan.GetCurrentPlantation());
                break;

            case PaysanTargetType.PickupTool:
                _moveController.SetDestinationToTool();
                break;

            case PaysanTargetType.Reserve:
                _moveController.SetDestinationToReserve();
                break;
        }

        base.Start();
    }

    public override void Update()
    {
        if (_moveController == null) return;

        if (_moveController.CanMove() == false)
        {
            _paysan.SetHasArrived(true);
            
        }
    }

    public override void Exit()
    {
        //Debug.Log("Paysan: MoveToState Exit");
        _paysan.SetHasArrived(false);

        base.Exit();
        
    }
}

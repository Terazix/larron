using UnityEngine;

public class CatchStatePaysanHFSM : CatchState
{
    private PaysanBrain _paysan;

    public CatchStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        _paysan.SetIsPerformingAction(true);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
        _paysan.SetIsNearLarron(false);
        _paysan.SetIsCatchCompleted(false);
        _paysan.SetIsChaseTimedOut(false);
        _paysan.SetIsPatrolCompleted(false);
        _paysan.GetMoveController().StopMovement();


        base.Start();

        StartCatchCage<ChaseStatePaysanHFSM>(() =>
        {
            _pnj.LarronNotCatch();
            _paysan.SetIsCatchCompleted(true);
        },

        escape: () =>
        {
            _pnj.LarronNotCatch();
            _paysan.SetIsCatchCompleted(true);
        },

        () =>
        {
            _paysan.Cage.ActiveCage();
        });

        _pnj.CatchLarron();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        _paysan.SetIsCatchCompleted(false);
        _paysan.SetIsPerformingAction(false);
        _paysan.SetIsLarronDetected(false);
        _paysan.SetLarronTransform(null);        
    }
}

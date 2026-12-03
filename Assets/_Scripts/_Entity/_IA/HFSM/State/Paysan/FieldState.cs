using System;
using UnityEngine;

public class FieldState : IAState
{
    protected PaysanBrain _paysan;
    protected Plantation _plantation;
    public FieldState(PaysanBrain brain) : base(brain)
    {
    }

    public override void Exit()
    {
    }

    public override void Start()
    {
        _plantation = _paysan.GetCurrentPlantation();
    }

    public override void Update()
    {
    }

    protected void StartStateField(Action action = null)
    {
        _paysan.SetIsPerformingAction(true);
        _paysan.SetHasArrived(false);
        _paysan.SetIsActionCompleted(false);
        _paysan.GetMoveController().StopMovement();

        _paysan.AnimatorControler.ClearEvent();


        _paysan.AnimatorControler.AddEvent(() =>
        {
            action?.Invoke();
        });

        _paysan.AnimatorControler.ActiveParameters("Take");
    }

    protected void ExitStateField(PaysanTargetType target = PaysanTargetType.None)
    {
        _paysan.SetIsActionCompleted(false);
        _paysan.SetIsPerformingAction(false);

        if(target != PaysanTargetType.None)
            _paysan.SetCurrentTarget(PaysanTargetType.Reserve);
    }
}

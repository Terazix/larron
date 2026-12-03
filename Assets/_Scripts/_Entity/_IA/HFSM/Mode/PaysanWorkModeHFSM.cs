using UnityEngine;

public class PaysanWorkModeHFSM : Mode
{
    private PaysanBrain _paysan;

    public PaysanWorkModeHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;

        // ============================
        // CREATE STATES
        // ============================

        IdleStatePaysanHFSM idleState = new(brain);
        MoveToStatePaysanHFSM moveToState = new(_paysan);
        PickupToolStatePaysanHFSM pickupToolState = new(brain);
        ReserveStatePaysanHFSM reserveState = new(brain);

        // ============================
        // IN TRANSITIONS (State → State)
        // ============================

        // --- From Idle ---
        // Idle → MoveTo : a plantation is available
        StateTransition idleToMoveTo = new(moveToState, 0);
        Condition idleToMoveToCondition = new();
        idleToMoveToCondition.AddOperation(new HasPlantationCondition(), OPERATION_HFSM.NULL);
        idleToMoveTo.AddCondition(idleToMoveToCondition);
        AddStateTransitionIn(idleState, idleToMoveTo);

        // --- From MoveTo ---
        // MoveTo → PickupTool : arrived at tool location
        StateTransition moveToToPickupTool = new(pickupToolState, 0);
        Condition moveToPickupCondition = new();
        moveToPickupCondition.AddOperation(new ArrivedAtDestinationCondition(), OPERATION_HFSM.NULL);
        moveToPickupCondition.AddOperation(new TargetIsPickupToolCondition(), OPERATION_HFSM.AND);
        moveToToPickupTool.AddCondition(moveToPickupCondition);
        AddStateTransitionIn(moveToState, moveToToPickupTool);

        // MoveTo → Reserve : arrived at reserve
        StateTransition moveToToReserve = new(reserveState, 1);
        Condition moveToReserveCondition = new();
        moveToReserveCondition.AddOperation(new ArrivedAtDestinationCondition(), OPERATION_HFSM.NULL);
        moveToReserveCondition.AddOperation(new TargetIsReserveCondition(), OPERATION_HFSM.AND);
        moveToToReserve.AddCondition(moveToReserveCondition);
        AddStateTransitionIn(moveToState, moveToToReserve);

        // --- From PickupTool ---
        // PickupTool → MoveTo : tool acquired, now go to plantation
        StateTransition pickupToolToMoveTo = new(moveToState, 0);
        Condition pickupToMoveCondition = new();
        pickupToMoveCondition.AddOperation(new ActionCompletedCondition(), OPERATION_HFSM.NULL);
        pickupToolToMoveTo.AddCondition(pickupToMoveCondition);
        AddStateTransitionIn(pickupToolState, pickupToolToMoveTo);

        // --- From Reserve ---
        // Reserve → Idle : deposit done, back to idle
        StateTransition reserveToIdle = new(idleState, 0);
        Condition reserveToIdleCondition = new();
        reserveToIdleCondition.AddOperation(new ActionCompletedCondition(), OPERATION_HFSM.NULL);
        reserveToIdle.AddCondition(reserveToIdleCondition);
        AddStateTransitionIn(reserveState, reserveToIdle);

        // OUT TRANSITION (Work → Field) is handled by PaysanBrain as a global transition
        // to avoid recursive instantiation between modes
    }

    public override void ConditionMode()
    {
        _paysan.SetLoosLarron(false);
        _paysan.SetLarron(null);

        _paysan.AnimatorControler.ActiveParameters("Idle");

        // After harvest → go deposit at reserve
        if (_paysan.GetCurrentTarget() == PaysanTargetType.Reserve)
        {
            ChangeStateTo(typeof(MoveToStatePaysanHFSM));
            return;
        }

        // Try to find the next plantation to work on
        Plantation plantation = _paysan.GetMoveController().GetNextPlantation();

        if (plantation != null)
        {
            ToolType requiredTool = plantation.GetRequiredTool();

            if (_paysan.GetCurrentTool() == requiredTool)
            {
                _paysan.SetCurrentTarget(PaysanTargetType.Plantation);
            }
            else
            {
                _paysan.SetCurrentTarget(PaysanTargetType.PickupTool);
            }

            ChangeStateTo(typeof(MoveToStatePaysanHFSM));
        }
        else
        {
            _paysan.SetCurrentTarget(PaysanTargetType.None);
            ChangeStateTo(typeof(IdleStatePaysanHFSM));
        }
        
    }
}

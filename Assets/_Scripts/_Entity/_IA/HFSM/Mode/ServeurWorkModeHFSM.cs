using UnityEngine;

public class ServeurWorkModeHFSM : Mode
{
    public ServeurWorkModeHFSM(ServeurBrain brain) : base(brain)
    {
        // ============================
        // CREATE STATES
        // ============================

        IdleStateServeurHFSM idleState = new(brain);
        MoveToStateServeurHFSM moveToState = new(brain);
        ServeStateServeurHFSM serveState = new(brain);

        // ============================
        // TRANSITIONS
        // ============================

        // Idle → MoveTo (HasClientWaiting)
        StateTransition idleToMoveTo = new(moveToState, 0);
        Condition idleToMoveToCondition = new();
        idleToMoveToCondition.AddOperation(new HasClientWaitingCondition(), OPERATION_HFSM.NULL);
        idleToMoveTo.AddCondition(idleToMoveToCondition);
        AddStateTransitionIn(idleState, idleToMoveTo);

        // MoveTo → Serve (Arrived AND TargetIsClient)
        StateTransition moveToToServe = new(serveState, 0);
        Condition moveToToServeCondition = new();
        moveToToServeCondition.AddOperation(new ArrivedAtDestinationServeurCondition(), OPERATION_HFSM.NULL);
        moveToToServeCondition.AddOperation(new TargetIsClientCondition(), OPERATION_HFSM.AND);
        moveToToServe.AddCondition(moveToToServeCondition);
        AddStateTransitionIn(moveToState, moveToToServe);

        // MoveTo → Idle (Arrived AND TargetIsIdlePosition)
        StateTransition moveToToIdle = new(idleState, 1);
        Condition moveToToIdleCondition = new();
        moveToToIdleCondition.AddOperation(new ArrivedAtDestinationServeurCondition(), OPERATION_HFSM.NULL);
        moveToToIdleCondition.AddOperation(new TargetIsIdlePositionCondition(), OPERATION_HFSM.AND);
        moveToToIdle.AddCondition(moveToToIdleCondition);
        AddStateTransitionIn(moveToState, moveToToIdle);

        // Serve → MoveTo (ActionCompleted)
        StateTransition serveToMoveTo = new(moveToState, 0);
        Condition serveToMoveToCondition = new();
        serveToMoveToCondition.AddOperation(new ActionCompletedServeurCondition(), OPERATION_HFSM.NULL);
        serveToMoveTo.AddCondition(serveToMoveToCondition);
        AddStateTransitionIn(serveState, serveToMoveTo);
    }

    public override void ConditionMode()
    {
        ChangeStateTo(typeof(IdleStateServeurHFSM));
    }
}

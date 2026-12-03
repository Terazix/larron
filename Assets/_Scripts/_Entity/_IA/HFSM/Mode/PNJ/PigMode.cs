using UnityEngine;

public class Pig_Wok : Mode
{
    private PigBrain _animal;

    public Pig_Wok(PigBrain brain) : base(brain)
    {
        _animal = brain;

        /// Conditions
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<IdleAnimalState> targetIsIdle = new();
        PNJ_TargetIs<PigActionState> targetIsPigAction = new();


        /// States
        IdleAnimalState idleAnimalState = new(brain);
        PigMoveToState moveToPigState = new(brain);
        PigActionState pigActionState = new(brain);


        // Move To 
        StateTransition transitionToMoveTo = new(moveToPigState, 0);

        Condition conditionMoveTo1 = new();
        conditionMoveTo1.AddOperation(targetIsIdle, OPERATION_HFSM.NULL);

        Condition conditionMoveTo2 = new();
        conditionMoveTo2.AddOperation(targetIsPigAction, OPERATION_HFSM.NULL);

        transitionToMoveTo.AddCondition(conditionMoveTo1);
        transitionToMoveTo.AddCondition(conditionMoveTo2);

        // Idle 
        StateTransition transitionToIdle = new(idleAnimalState, 0);

        Condition conditionIdle1 = new();
        conditionIdle1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionIdle1.AddOperation(targetIsIdle, OPERATION_HFSM.AND);

        transitionToIdle.AddCondition(conditionIdle1);

        // Pig Action 
        StateTransition transitionToPigAction = new(pigActionState, 0);

        Condition conditionLayEggs1 = new();
        conditionLayEggs1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionLayEggs1.AddOperation(targetIsPigAction, OPERATION_HFSM.AND);

        transitionToPigAction.AddCondition(conditionLayEggs1);

        // Pig -> Move To 
        StateTransition transitionPigActionToMoveTo = new(moveToPigState, 0);

        Condition conditionLayEggsToMoveTo = new();
        conditionLayEggsToMoveTo.AddOperation(targetIsIdle, OPERATION_HFSM.NULL);

        transitionPigActionToMoveTo.AddCondition(conditionLayEggsToMoveTo);


        /// transition
        AddStateTransitionIn(moveToPigState, transitionToPigAction);
        AddStateTransitionIn(moveToPigState, transitionToIdle);

        AddStateTransitionIn(idleAnimalState, transitionToMoveTo);
        AddStateTransitionIn(pigActionState, transitionPigActionToMoveTo);
    }

    public override void ConditionMode()
    {
        ChangeStateTo(typeof(IdleAnimalState));
    }
}
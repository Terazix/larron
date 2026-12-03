public class Poussin_Work : Mode
{
    public Poussin_Work(PoussinBrain brain) : base(brain)
    {
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<IdlePoussinState> targetIsIdle = new();
        Poussin_CanGrowUp canGrowUp = new();

        IdlePoussinState idleAnimalState = new(brain);
        MoveToPoussinState moveToAnimalState = new(brain);
        GrowUpAnimalState growUpAnimalState = new(brain);

        StateTransition transitionToGrowUpFromIdle = new(growUpAnimalState, 0);
        Condition conditionGrowUpFromIdle = new();
        conditionGrowUpFromIdle.AddOperation(canGrowUp, OPERATION_HFSM.NULL);
        transitionToGrowUpFromIdle.AddCondition(conditionGrowUpFromIdle);

        StateTransition transitionToGrowUpFromMove = new(growUpAnimalState, 0);
        Condition conditionGrowUpFromMove = new();
        conditionGrowUpFromMove.AddOperation(canGrowUp, OPERATION_HFSM.NULL);
        transitionToGrowUpFromMove.AddCondition(conditionGrowUpFromMove);

        StateTransition transitionToMoveTo = new(moveToAnimalState, 0);
        Condition conditionMoveTo = new();
        conditionMoveTo.AddOperation(targetIsIdle, OPERATION_HFSM.NULL);
        transitionToMoveTo.AddCondition(conditionMoveTo);

        StateTransition transitionToIdle = new(idleAnimalState, 0);
        Condition conditionIdle = new();
        conditionIdle.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionIdle.AddOperation(targetIsIdle, OPERATION_HFSM.AND);
        transitionToIdle.AddCondition(conditionIdle);

        AddStateTransitionIn(moveToAnimalState, transitionToGrowUpFromMove);
        AddStateTransitionIn(moveToAnimalState, transitionToIdle);

        AddStateTransitionIn(idleAnimalState, transitionToGrowUpFromIdle);
        AddStateTransitionIn(idleAnimalState, transitionToMoveTo);

        AddStateTransitionIn(growUpAnimalState);
    }

    public override void ConditionMode()
    {
        ChangeStateTo(typeof(IdlePoussinState));
    }
}


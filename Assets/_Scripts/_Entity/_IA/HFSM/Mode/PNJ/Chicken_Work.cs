using UnityEngine;

public class Chicken_Work : Mode
{
    private ChickenBrain _animal;

    public Chicken_Work(ChickenBrain brain) : base(brain)
    {
        _animal = brain;

        /// Conditions
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<IdleAnimalState> targetIsIdle = new();
        PNJ_TargetIs<LayEggsChickenState> targetIsLayEggs = new();


        /// States
        IdleAnimalState idleAnimalState = new(brain);
        MoveToChickenState moveToChickenState = new(brain);
        LayEggsChickenState layEggsChickenState = new(brain);


        // Move To 
        StateTransition transitionToMoveTo = new(moveToChickenState, 0);

        Condition conditionMoveTo1 = new();
        conditionMoveTo1.AddOperation(targetIsIdle, OPERATION_HFSM.NULL);

        Condition conditionMoveTo2 = new();
        conditionMoveTo2.AddOperation(targetIsLayEggs, OPERATION_HFSM.NULL);

        transitionToMoveTo.AddCondition(conditionMoveTo1);
        transitionToMoveTo.AddCondition(conditionMoveTo2);

        // Idle 
        StateTransition transitionToIdle = new(idleAnimalState, 0);

        Condition conditionIdle1 = new();
        conditionIdle1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionIdle1.AddOperation(targetIsIdle, OPERATION_HFSM.AND);

        transitionToIdle.AddCondition(conditionIdle1);

        // Lay Eggs 
        StateTransition transitionToLayEggs = new(layEggsChickenState, 0);

        Condition conditionLayEggs1 = new();
        conditionLayEggs1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionLayEggs1.AddOperation(targetIsLayEggs, OPERATION_HFSM.AND);

        transitionToLayEggs.AddCondition(conditionLayEggs1);

        // Lay Eggs -> Move To 
        StateTransition transitionLayEggsToMoveTo = new(moveToChickenState, 0);

        Condition conditionLayEggsToMoveTo = new();
        conditionLayEggsToMoveTo.AddOperation(targetIsIdle, OPERATION_HFSM.NULL);

        transitionLayEggsToMoveTo.AddCondition(conditionLayEggsToMoveTo);


        /// transition
        AddStateTransitionIn(moveToChickenState, transitionToLayEggs);
        AddStateTransitionIn(moveToChickenState, transitionToIdle);

        AddStateTransitionIn(idleAnimalState, transitionToMoveTo);
        AddStateTransitionIn(layEggsChickenState, transitionLayEggsToMoveTo);
    }

    public override void ConditionMode()
    {
        // Reset interaction flags when returning to Work
        if (Brain is ChickenBrain chicken)
        {
            chicken.SetIsCarried(false);
            chicken.SetIsReleased(false);
            chicken.SetIsOnGround(false);
        }

        ChangeStateTo(typeof(IdleAnimalState));
    }
}

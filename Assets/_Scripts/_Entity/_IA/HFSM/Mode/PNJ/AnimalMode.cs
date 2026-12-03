using UnityEngine;

public class Animal_Work : Mode
{
    private AnimalBrain _animal;

    public Animal_Work(AnimalBrain brain) : base(brain)
    {
        _animal = brain;

        /// Conditions
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<IdleAnimalState> targetIsIdle = new();


        /// States
        IdleAnimalState idleAnimalState = new(brain);
        MoveToAnimalState moveToAnimalState = new(brain);



        /// all transitions in local
        // Move To
        StateTransition transitionToMoveTo = new(moveToAnimalState, 0);

        Condition conditionMoveTo1 = new();
        conditionMoveTo1.AddOperation(targetIsIdle, OPERATION_HFSM.NULL);

        transitionToMoveTo.AddCondition(conditionMoveTo1);

        // Idle
        StateTransition transitionToIdle = new(idleAnimalState, 0);

        Condition conditionIdle1 = new();
        conditionIdle1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionIdle1.AddOperation(targetIsIdle, OPERATION_HFSM.AND);

        transitionToIdle.AddCondition(conditionIdle1);


        /// transition
        AddStateTransitionIn(moveToAnimalState, transitionToIdle);

        AddStateTransitionIn(idleAnimalState, transitionToMoveTo);
        

        /// all transition out local
        
    }

    public override void ConditionMode()
    {
        ChangeStateTo(typeof(IdleAnimalState));
    }
}

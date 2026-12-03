using UnityEngine;

public class MangeurWorkModeHFSM : Mode
{
    public MangeurWorkModeHFSM(MangeurBrain brain) : base(brain)
    {
        // ============================
        // CREATE STATES
        // ============================

        IdleStateMangeurHFSM idleState = new(brain);
        EatStateMangeurHFSM eatState = new(brain);
        ReclaimStateMangeurHFSM reclaimState = new(brain);

        // ============================
        // TRANSITIONS
        // ============================

        // Idle → Eat 
        StateTransition idleToEat = new(eatState, 0);
        Condition idleToEatCondition = new();
        idleToEatCondition.AddOperation(new WantToEatCondition(), OPERATION_HFSM.NULL);
        idleToEat.AddCondition(idleToEatCondition);
        AddStateTransitionIn(idleState, idleToEat);

        // Eat → Reclaim 
        StateTransition eatToReclaim = new(reclaimState, 0);
        Condition eatToReclaimCondition = new();
        eatToReclaimCondition.AddOperation(new FoodEmptyCondition(), OPERATION_HFSM.NULL);
        eatToReclaim.AddCondition(eatToReclaimCondition);
        AddStateTransitionIn(eatState, eatToReclaim);

        // Reclaim → Eat 
        StateTransition reclaimToEat = new(eatState, 0);
        Condition reclaimToEatCondition = new();
        reclaimToEatCondition.AddOperation(new HasBeenServedCondition(), OPERATION_HFSM.NULL);
        reclaimToEat.AddCondition(reclaimToEatCondition);
        AddStateTransitionIn(reclaimState, reclaimToEat);
    }

    public override void ConditionMode()
    {
        ChangeStateTo(typeof(ReclaimStateMangeurHFSM));
    }
}

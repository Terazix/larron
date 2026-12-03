using UnityEngine;

public class Chicken_Interaction : Mode
{
    public Chicken_Interaction(ChickenBrain brain) : base(brain)
    {
        /// Conditions
        Chicken_IsReleased isReleased = new();


        /// States
        CarryChickenState carryState = new(brain);
        ThrowChickenState throwState = new(brain);


        // Carry -> Throw 
        StateTransition transitionToThrow = new(throwState, 0);

        Condition conditionThrow = new();
        conditionThrow.AddOperation(isReleased, OPERATION_HFSM.NULL);

        transitionToThrow.AddCondition(conditionThrow);


        /// transition
        AddStateTransitionIn(carryState, transitionToThrow);
        AddStateTransitionIn(throwState);



    }

    public override void ConditionMode()
    {
        ChangeStateTo(typeof(CarryChickenState));
    }
}

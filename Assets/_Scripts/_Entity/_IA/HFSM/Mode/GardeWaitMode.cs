using UnityEngine;

public class GardeWaitWorkMode : Mode
{
    private GardeWaitBrain _garde;

    public GardeWaitWorkMode(GardeWaitBrain brain) : base(brain)
    {
        _garde = brain;

        AddStateTransitionIn(new GardeWaitIdleState(brain));
    }

    public override void ConditionMode()
    {
        _garde.SetLoosLarron(false);
        ChangeStateTo(typeof(GardeWaitIdleState));
    }
}


public class GardeWaitSecurityMode : SecurityMode
{
    private GardeWaitBrain _garde;
    public GardeWaitSecurityMode(GardeWaitBrain brain) : base(brain)
    {
        _garde = brain;

        /// Conditions
        PNJ_ArrivedCloseToLarron arrivedCloseToTarget = new();
        PNJ_HaveLoosLarron loosLarron = new();
        PNJ_CanCatchLarron canCatchLarron = new();

        /// Init all state
        GardeWaitCatchState gardeCatchState = new(brain);
        GardeWaitChaseState gardeChaseState = new(brain);


        /// Init all conditon in local
        // Transition to Catch
        StateTransition transitionToCatch = new(gardeCatchState, 0);

        Condition conditionCatch1 = new("conditionCatch1");
        conditionCatch1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionCatch1.AddOperation(canCatchLarron, OPERATION_HFSM.AND);

        transitionToCatch.AddCondition(conditionCatch1);

        AddStateTransitionIn(gardeChaseState, transitionToCatch);


        AddStateTransitionIn(gardeCatchState);


        // out transition
        Transition transitionToGardeWork = new(0);

        Condition conditionToWork1 = new();
        conditionToWork1.AddOperation(loosLarron, OPERATION_HFSM.NULL);

        transitionToGardeWork.AddCondition(conditionToWork1);

        AddModeTransition<GardeWaitWorkMode>(transitionToGardeWork);
    }

    public override void ConditionMode()
    {
        _garde.SetCanChase(false);

        ChangeStateTo(typeof(GardeWaitChaseState));
    }
}
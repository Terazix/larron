public class Garde_Work : Mode
{
    private GardeBrain _garde;

    public Garde_Work(GardeBrain brain) : base(brain)
    {
        _garde = brain;

        MoveToGardeState moveState = new(brain);
        LookAroundGardeState lookState = new(brain);

        StateTransition moveToLook = new(lookState, 0);
        Condition arrived = new();
        arrived.AddOperation(new Garde_ArrivedToPatrolTarget(), OPERATION_HFSM.NULL);
        moveToLook.AddCondition(arrived);

        StateTransition lookToMove = new(moveState, 0);
        Condition done = new();
        done.AddOperation(new Garde_LookAroundDone(), OPERATION_HFSM.NULL);
        lookToMove.AddCondition(done);

        AddStateTransitionIn(moveState, moveToLook);
        AddStateTransitionIn(lookState, lookToMove);
    }

    public override void ConditionMode()
    {
        _garde.LoseLarron();
        _garde.SetLoosLarron(false);

        _garde.AnimatorControler.ActiveParameters("Idle");

        ChangeStateTo(typeof(MoveToGardeState));
    }
}

public class Garde_Security : SecurityMode
{
    public Garde_Security(GardeBrain brain) : base(brain)
    {
        ChaseGardeState chaseState = new(brain);
        CatchGardeState catchState = new(brain);


        StateTransition chaseToCatch = new(catchState, 0);
        Condition inRange = new();
        inRange.AddOperation(new Garde_InCatchRange(), OPERATION_HFSM.NULL);
        inRange.AddOperation(new PNJ_CanCatchLarron(), OPERATION_HFSM.AND);
        chaseToCatch.AddCondition(inRange);

        StateTransition catchToChase = new(chaseState, 0);
        Condition outRange = new();
        outRange.AddOperation(new Garde_InCatchRange(false), OPERATION_HFSM.NULL);
        outRange.AddOperation(new Garde_HasDetectedLarron(), OPERATION_HFSM.AND);
        catchToChase.AddCondition(outRange);

        AddStateTransitionIn(chaseState, chaseToCatch);
        AddStateTransitionIn(catchState, catchToChase);


        PNJ_HaveLoosLarron haveLoosLarron = new();
        // out transition
        Transition transitionToGardeWork = new(0);

        Condition conditionToWork1 = new();
        conditionToWork1.AddOperation(haveLoosLarron, OPERATION_HFSM.NULL);

        transitionToGardeWork.AddCondition(conditionToWork1);

        AddModeTransition<Garde_Work>(transitionToGardeWork);
    }

    public override void ConditionMode()
    {
        Garde_InCatchRange inCatchRange = new();
        ChangeStateTo(inCatchRange.Try(Brain) ? typeof(CatchGardeState) : typeof(ChaseGardeState));
    }
}


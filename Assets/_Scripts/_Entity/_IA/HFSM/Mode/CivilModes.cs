using UnityEngine;

public class CivilIdleMode : Mode
{
    CivilBrain brain;
    public CivilIdleMode(CivilBrain brain) : base(brain)
    {
        this.brain = brain;

        CivilIdleState idle = new(brain);
        
        StateTransition noop = new(idle, 0);
        Condition c = new();
        c.AddOperation(new AlwaysFalse(), OPERATION_HFSM.NULL);
        noop.AddCondition(c);

        AddStateTransitionIn(idle, noop);
    }

    public override void ConditionMode()
    {
        brain.SetCanPassToPrevious(false);
        brain.SetLoosLarron(false);
        ChangeStateTo(typeof(CivilIdleState));
    }
}

public class CivilTalkMode : Mode
{
    public CivilTalkMode(CivilBrain brain) : base(brain)
    {
        CivilMoveToTalkState move = new(brain);
        CivilTalkState talk = new(brain);

        StateTransition moveToTalk = new(talk, 0);
        Condition c1 = new();
        c1.AddOperation(new ArrivedTalkZone(), OPERATION_HFSM.NULL);
        c1.AddOperation(new CanTalkNow(), OPERATION_HFSM.AND);
        moveToTalk.AddCondition(c1);

        StateTransition talkToMove = new(move, 0);
        Condition c2 = new();
        c2.AddOperation(new ArrivedTalkZone(false), OPERATION_HFSM.NULL);
        talkToMove.AddCondition(c2);

        AddStateTransitionIn(move, moveToTalk);
        AddStateTransitionIn(talk, talkToMove);
    }

    public override void ConditionMode()
    {
        CanTalkNow canTalkNow = new();
        ChangeStateTo(canTalkNow.Try(Brain) ? typeof(CivilTalkState) : typeof(CivilMoveToTalkState));
    }
}

public class CivilBuyMode : Mode
{
    public CivilBuyMode(CivilBrain brain) : base(brain)
    {
        CivilMoveToBuyState move = new(brain);
        CivilBuyState buy = new(brain);

        StateTransition moveToBuy = new(buy, 0);
        Condition c1 = new();
        c1.AddOperation(new ArrivedSeller(), OPERATION_HFSM.NULL);
        moveToBuy.AddCondition(c1);

        StateTransition buyToMove = new(move, 0);
        Condition c2 = new();
        c2.AddOperation(new ArrivedSeller(false), OPERATION_HFSM.NULL);
        buyToMove.AddCondition(c2);

        AddStateTransitionIn(move, moveToBuy);
        AddStateTransitionIn(buy, buyToMove);
    }

    public override void ConditionMode()
    {
        ArrivedSeller arrived = new();
        ChangeStateTo(arrived.Try(Brain) ? typeof(CivilBuyState) : typeof(CivilMoveToBuyState));
    }
}


public class SecurityCivilMode : SecurityMode
{
    private CivilBrain brain;

    public SecurityCivilMode(CivilBrain brain) : base(brain)
    {
        this.brain = brain;

        /// Conditions
        PNJ_ArrivedCloseToLarron arrivedCloseToTarget = new();
        PNJ_CanReturn canReturn = new();
        PNJ_HaveLoosLarron loosLarron = new();

        /// Init all state
        CivilCatchState civilCatchState = new(brain);
        CivilChaseState civilChaseState = new(brain);
        CivilEmptyState emptyState = new(brain);


        /// Init all conditon in local
        // Transition to Catch
        StateTransition transitionToCatch = new(civilCatchState, 0);

        Condition conditionCatch1 = new("conditionCatch1");
        conditionCatch1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionCatch1.AddOperation(new PNJ_CanCatchLarron(), OPERATION_HFSM.AND);

        transitionToCatch.AddCondition(conditionCatch1);

        AddStateTransitionIn(civilChaseState, transitionToCatch);


        AddStateTransitionIn(civilCatchState);
        AddStateTransitionIn(emptyState);


        /// Init all conditon out local
        Transition transitionToIdle = new(0);

        Condition conditionIdle = new("conditionIdle");
        conditionIdle.AddOperation(canReturn, OPERATION_HFSM.NULL);

        Condition conditionIdle2 = new("conditionIdle2");
        conditionIdle2.AddOperation(loosLarron, OPERATION_HFSM.NULL);

        transitionToIdle.AddCondition(conditionIdle);
        transitionToIdle.AddCondition(conditionIdle2);

        AddModeTransition<CivilIdleMode>(transitionToIdle);
        
    }

    public override void ConditionMode()
    {
        Debug.Log("Condition mode Security Civil");
        if (Random.Range(0f, 1f) > 0.5f)
        {
            brain.SetCanPassToPrevious(true);
            ChangeStateTo(typeof(CivilEmptyState));
        }
        else
        {
            ChangeStateTo(typeof(CivilChaseState));
        }

    }
}

using UnityEngine;

public class Mode1_HFSM : Mode
{
    public Mode1_HFSM(IABrain brain) : base(brain)
    {
        AEgualB_HFSM aEb = new();
        AEgualD_HFSM aEd = new();
        AEgualC_HFSM aEc = new();

        BEgualC_HFSM bEc = new();
        EEgualD_HFSM eEd = new();

        /// Init all conditon in local

        State1_HFSM state1 = new(brain);
        State2_HFSM state2 = new(brain);

        StateTransition transtion1 = new(state1, 0);
        Condition Condition1One = new();

        Condition1One.AddOperation(aEb, OPERATION_HFSM.NULL);
        Condition1One.AddOperation(aEd, OPERATION_HFSM.OR);
        transtion1.AddCondition(Condition1One);

        Condition Condition1Two = new();
        Condition1Two.AddOperation(aEc, OPERATION_HFSM.NULL);
        transtion1.AddCondition(Condition1Two);

        AddStateTransitionIn(state2, transtion1);




        StateTransition transtion2 = new(state2, 0);
        Condition Condition2One = new();

        Condition2One.AddOperation(bEc, OPERATION_HFSM.NULL);
        Condition2One.AddOperation(eEd, OPERATION_HFSM.AND);
        transtion2.AddCondition(Condition2One);

        AddStateTransitionIn(state1, transtion2);
    }

    public override void ConditionMode()
    {
        BEgualC_HFSM bEc = new();

        if (bEc.Try(Brain))
        {
            Debug.Log("Mode 1 ConditionMode Change to State 2");
            ChangeStateTo(typeof(State2_HFSM));
        }
        else
        {
            Debug.Log("Mode 1 ConditionMode Change to State 1");
            ChangeStateTo(typeof(State1_HFSM));
        }
    }
}

public class Mode2_HFSM : Mode
{
    public Mode2_HFSM(IABrain brain) : base(brain)
    {
        EEgualB_HFSM eEb = new();
        CEgualD_HFSM cEd = new();
        FEgualG_HFSM fEg = new();

        /// Init all conditon in local

        State2_HFSM state2 = new(brain);
        State3_HFSM state3 = new(brain);

        StateTransition transition2 = new(state2, 0);
        Condition State2One = new();

        State2One.AddOperation(eEb, OPERATION_HFSM.NULL);
        transition2.AddCondition(State2One);

        AddStateTransitionIn(state3, transition2);



        StateTransition transition3 = new(state3, 0);
        Condition State3One = new();

        State3One.AddOperation(cEd, OPERATION_HFSM.NULL);
        transition3.AddCondition(State3One);

        AddStateTransitionIn(state2, transition3);


        /// Init all conditon out local

        Transition transitionMode1 = new(0);
        Condition condition = new();

        condition.AddOperation(fEg, OPERATION_HFSM.NULL);
        transitionMode1.AddCondition(condition);

        AddModeTransition<Mode1_HFSM>(transitionMode1);
    }

    public override void ConditionMode()
    {
        EEgualB_HFSM eEb = new();
        if (eEb.Try(Brain))
        {
            Debug.Log("Mode 2 ConditionMode Change to State 2");
            ChangeStateTo(typeof(State2_HFSM));
        }
        else
        {
            Debug.Log("Mode 2 ConditionMode Change to State 3");
            ChangeStateTo(typeof(State3_HFSM));
        }
    }
}

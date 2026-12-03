using UnityEngine;
using static Forgeron_LarronHaveMissElement;

public class Forgeron_Work : Mode
{
    private ForgeronBrain _forgeron;

    private Forgeron_HaveCompletedTool haveCompletedTool = new();
    private PNJVente_HaveOrder haveOrder = new();
    private PNJVente_HaveNotObject haveNotTool = new();
    private PNJVente_HaveNotOrder haveNotOrder = new();
    private Forgeron_ToolForClientInStall toolForClientInStall = new();
    private Forgeron_ToolForClientNotInStall toolForClientNotInStall = new();

    public Forgeron_Work(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;

        /// Conditions
        // Tool
        Forgeron_LessToolOnStall lessToolOnStall = new();

        //Stall
        Forgeron_HavePutElementOnStall havePutElementOnStall = new();

        // Move
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<StallForgeronState> targetIsStall = new();
        PNJ_TargetIs<ReserveStateForgeron> targetIsReserve = new();
        PNJ_TargetIs<IdleForgeronState> targetIsIdle = new();
        PNJ_HaveNotTarget haveNotTarget = new();

        PNJ_TargetIsNot<StallForgeronState> targetIsNotStall = new();
        PNJ_TargetIsNot<ReserveStateForgeron> targetIsNotReserve = new();


        /// Init all state
        IdleForgeronState idleState = new(brain);
        MoveToStateForgeron moveToState = new(brain);
        StallForgeronState stallState = new(brain);
        ReserveStateForgeron reserveState = new(brain);


        /// Init all conditon in local
        /// Move To
        StateTransition transitionToMoveTo = new(moveToState, 0);

        Condition conditionMoveTo1 = new("conditionMoveTo1");
        conditionMoveTo1.AddOperation(lessToolOnStall, OPERATION_HFSM.NULL);
        conditionMoveTo1.AddOperation(targetIsNotReserve, OPERATION_HFSM.AND);
        conditionMoveTo1.AddOperation(haveNotOrder, OPERATION_HFSM.AND);
        conditionMoveTo1.AddOperation(haveNotTool, OPERATION_HFSM.AND);

        Condition conditionMoveTo2 = new("conditionMoveTo2");
        conditionMoveTo2.AddOperation(haveOrder, OPERATION_HFSM.NULL);
        conditionMoveTo2.AddOperation(haveNotTarget, OPERATION_HFSM.AND);
        conditionMoveTo2.AddOperation(toolForClientNotInStall, OPERATION_HFSM.AND);

        Condition conditionMoveTo3 = new("conditionMoveTo3");
        conditionMoveTo3.AddOperation(haveCompletedTool, OPERATION_HFSM.NULL);
        conditionMoveTo3.AddOperation(haveNotOrder, OPERATION_HFSM.AND);

        Condition conditionMoveTo4 = new("conditionMoveTo4");
        conditionMoveTo4.AddOperation(toolForClientInStall, OPERATION_HFSM.NULL);
        conditionMoveTo4.AddOperation(targetIsNotStall, OPERATION_HFSM.AND);

        Condition conditionMoveTo5 = new("conditionMoveTo5");
        conditionMoveTo5.AddOperation(havePutElementOnStall, OPERATION_HFSM.NULL);
        conditionMoveTo5.AddOperation(haveNotTool, OPERATION_HFSM.AND);

        transitionToMoveTo.AddCondition(conditionMoveTo1);
        transitionToMoveTo.AddCondition(conditionMoveTo2);
        //transitionToMoveTo.AddCondition(conditionMoveTo3);
        transitionToMoveTo.AddCondition(conditionMoveTo4);
        transitionToMoveTo.AddCondition(conditionMoveTo5);


        /// Reserve
        StateTransition transitionToReserve = new(reserveState, 0);

        Condition conditionReserve1 = new("conditionReserve1");
        conditionReserve1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionReserve1.AddOperation(targetIsReserve, OPERATION_HFSM.AND);

        transitionToReserve.AddCondition(conditionReserve1);


        /// Stall
        StateTransition transitionToStall = new(stallState, 0);

        Condition conditionStall1 = new("conditionStall1");
        conditionStall1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionStall1.AddOperation(targetIsStall, OPERATION_HFSM.AND);

        transitionToStall.AddCondition(conditionStall1);


        /// Idle
        StateTransition transitionToIdle = new(idleState, 0);

        Condition conditionIdle1 = new("conditionIdle1");
        conditionIdle1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionIdle1.AddOperation(targetIsIdle, OPERATION_HFSM.AND);

        transitionToIdle.AddCondition(conditionIdle1);



        AddStateTransitionIn(moveToState, transitionToReserve);
        AddStateTransitionIn(moveToState, transitionToStall);
        AddStateTransitionIn(moveToState, transitionToIdle);


        AddStateTransitionIn(stallState, transitionToMoveTo);

        AddStateTransitionIn(reserveState, transitionToMoveTo);

        AddStateTransitionIn(idleState, transitionToMoveTo);

    }

    public override void ConditionMode()
    {
        _forgeron.SetLoosLarron(false);

        ChangeStateTo(typeof(MoveToStateForgeron));
    }
}

public class Forgeron_Forge : Mode
{
    private ForgeronBrain _forgeron;

    private PNJVente_HaveObject haveTool;
    private Forgeron_ToolInState InEnclume;
    private Forgeron_ToolInState InFour;
    private Forgeron_ToolInState InWater;

    public Forgeron_Forge(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;

        /// Conditions
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_HaveRotate haveRotate = new();
        Forgeron_HaveCompletedTool haveCompletedTool = new();
        Forgeron_HaveCompletedUseOfMachine haveCompletedUseOfMachine = new();
        haveTool = new();
        InEnclume = new(ToolState.ToEnclume);
        InFour = new(ToolState.ToFour);
        InWater = new(ToolState.ToWater);


        /// Init all state
        MoveToMachineState moveToMachineState = new(brain);
        WaterState waterState = new(brain);
        EnclumeState enclumeState = new(brain);
        FourState fourState = new(brain);


        /// Init all conditon in local
        StateTransition transitionToMoveTo = new(moveToMachineState, 0);

        Condition conditionMoveTo1 = new("conditionMoveTo1");
        conditionMoveTo1.AddOperation(haveTool, OPERATION_HFSM.NULL);
        conditionMoveTo1.AddOperation(InEnclume, OPERATION_HFSM.AND);
        conditionMoveTo1.AddOperation(haveCompletedUseOfMachine, OPERATION_HFSM.AND);

        Condition conditionMoveTo2 = new("conditionMoveTo2");
        conditionMoveTo2.AddOperation(haveTool, OPERATION_HFSM.NULL);
        conditionMoveTo2.AddOperation(InWater, OPERATION_HFSM.AND);
        conditionMoveTo2.AddOperation(haveCompletedUseOfMachine, OPERATION_HFSM.AND);

        Condition conditionMoveTo3 = new("conditionMoveTo3");
        conditionMoveTo3.AddOperation(haveTool, OPERATION_HFSM.NULL);
        conditionMoveTo3.AddOperation(InFour, OPERATION_HFSM.AND);
        conditionMoveTo3.AddOperation(haveCompletedUseOfMachine, OPERATION_HFSM.AND);

        transitionToMoveTo.AddCondition(conditionMoveTo1);
        transitionToMoveTo.AddCondition(conditionMoveTo2);
        transitionToMoveTo.AddCondition(conditionMoveTo3);

        AddStateTransitionIn(enclumeState, transitionToMoveTo);
        AddStateTransitionIn(waterState, transitionToMoveTo);
        AddStateTransitionIn(fourState, transitionToMoveTo);


        StateTransition transitionToWater = new(waterState, 0);

        Condition condition4 = new();
        condition4.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        //condition4.AddOperation(haveRotate, OPERATION_HFSM.AND);
        condition4.AddOperation(InWater, OPERATION_HFSM.AND);

        transitionToWater.AddCondition(condition4);


        StateTransition transitionToEnclume = new(enclumeState, 0);

        Condition condition5 = new();
        condition5.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        //condition5.AddOperation(haveRotate, OPERATION_HFSM.AND);
        condition5.AddOperation(InEnclume, OPERATION_HFSM.AND);

        transitionToEnclume.AddCondition(condition5);


        StateTransition transitionToFour = new(fourState, 0);

        Condition condition6 = new();
        condition6.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        //condition6.AddOperation(haveRotate, OPERATION_HFSM.AND);
        condition6.AddOperation(InFour, OPERATION_HFSM.AND);

        transitionToFour.AddCondition(condition6);


        AddStateTransitionIn(moveToMachineState, transitionToFour);
        AddStateTransitionIn(moveToMachineState, transitionToWater);
        AddStateTransitionIn(moveToMachineState, transitionToEnclume);


        /// Init all conditon out local
        Transition transitionWork = new(0);

        Condition condition7 = new();
        condition7.AddOperation(haveTool, OPERATION_HFSM.NULL);
        condition7.AddOperation(haveCompletedTool, OPERATION_HFSM.AND);

        transitionWork.AddCondition(condition7);

        AddModeTransition<Forgeron_Work>(transitionWork);
    }

    public override void ConditionMode()
    {
        Forgeron_HaveToolInMachine forgeron_HaveTool = new();

        ChangeStateTo(typeof(MoveToMachineState));
    }
}

public class Forgeron_Vente : Mode
{
    private ForgeronBrain _forgeron;

    public Forgeron_Vente(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;

        /// Conditions
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<InteractClientForgeronState> targetIsInteractClient = new();
        PNJ_TargetIsNot<InteractClientForgeronState> targetIsNotInteractClient = new();

        Forgeron_HaveToolForClient haveToolForClient = new();
        PNJVente_HaveOrder haveOrder = new();
        PNJVente_HaveNotOrder haveNotOrder = new();

        PNJVente_HaveNotObject haveNotTool = new();
        Forgeron_CompletedOrder completedOrder = new();
        Forgeron_ToolForClientNotInStall toolForClientNotInStall = new();
        Forgeron_NotCompletedOrder notCompletedOrder = new();


        /// Init all state
        MoveToForgeronVenteState moveToForgeronVenteState = new(_forgeron);
        InteractClientForgeronState interactClientState = new(_forgeron);



        /// Init all conditon in local

        // Move To
        StateTransition transitionToMoveTo = new(moveToForgeronVenteState, 0);

        Condition conditionMoveTo1 = new("conditionMoveTo1");
        conditionMoveTo1.AddOperation(haveToolForClient, OPERATION_HFSM.NULL);
        conditionMoveTo1.AddOperation(targetIsNotInteractClient, OPERATION_HFSM.AND);

        Condition conditionMoveTo2 = new("conditionMoveTo2");
        conditionMoveTo2.AddOperation(haveNotOrder, OPERATION_HFSM.NULL);
        conditionMoveTo2.AddOperation(targetIsNotInteractClient, OPERATION_HFSM.AND);

        transitionToMoveTo.AddCondition(conditionMoveTo1);
        transitionToMoveTo.AddCondition(conditionMoveTo2);


        // Interact Client
        StateTransition transitionToInteractClient = new(interactClientState, 0);

        Condition conditionInteractClient1 = new();
        conditionInteractClient1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionInteractClient1.AddOperation(targetIsInteractClient, OPERATION_HFSM.AND);

        transitionToInteractClient.AddCondition(conditionInteractClient1);


        AddStateTransitionIn(moveToForgeronVenteState, transitionToInteractClient);
        AddStateTransitionIn(interactClientState, transitionToMoveTo);


        /// Init all conditon out local
        // Mode Work
        Transition transitionToWork = new(0);

        Condition conditionWork1 = new("conditionWork1");
        conditionWork1.AddOperation(haveNotTool, OPERATION_HFSM.NULL);
        conditionWork1.AddOperation(haveOrder, OPERATION_HFSM.AND);
        //conditionWork1.AddOperation(notCompletedOrder, OPERATION_HFSM.AND);

        Condition conditionWork2 = new("conditionWork2");
        conditionWork2.AddOperation(completedOrder, OPERATION_HFSM.NULL);

        transitionToWork.AddCondition(conditionWork1);
        transitionToWork.AddCondition(conditionWork2);

        AddModeTransition<Forgeron_Work>(transitionToWork);
    }

    public override void ConditionMode()
    {
        Debug.Log("Mode Vente");

        _forgeron.ActivePnjAnimator();

        _forgeron.MoveController.SetTarget<InteractClientForgeronState>();
        ChangeStateTo(typeof(MoveToForgeronVenteState));
    }
}

public class Forgeron_Security : SecurityMode
{
    private ForgeronBrain _forgeron;

    private PNJ_ShowLarron _showLarron;
    private Forgeron_LarronHaveMissElement _larronHaveMissElement;
    private Forgeron_MissElementAlone _missElementAlone;
    private PNJ_TargetIs<ObserveState> _targetIsObserveState;
    public Forgeron_Security(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;


        /// Conditions
        _showLarron = new();
         _larronHaveMissElement = new();

        _missElementAlone = new();
        PNJ_CanPassToObserve canPassToObserve = new();

        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_ArrivedCloseToLarron arrivedCloseToLarron = new();
        _targetIsObserveState = new();
        PNJ_TargetIs<CatchForgeronState> targetIsCatchState = new();
        PNJ_TargetIsNot<CatchForgeronState> targetIsNotCatchState = new();

        PNJVente_HaveCompletedObserve haveCompletedObserve = new();
        PNJVente_HaveObject haveObject = new();
        PNJ_HaveLoosLarron loosLarron = new();


        /// Init all state
        ChaseVenteState chaseForgeronState = new(brain);
        CatchForgeronState catchForgeronState = new(brain);
        ObserveForgeronState observeState = new(brain);
        MoveToSecurityForgeronState moveToSecurityForgeronState = new(brain);


        /// Init all conditon in local
        // Chase
        StateTransition transitionToChase = new(chaseForgeronState, 0);

        Condition conditionChase1 = new("conditionChase1");
        conditionChase1.AddOperation(_showLarron, OPERATION_HFSM.NULL);
        conditionChase1.AddOperation(_larronHaveMissElement, OPERATION_HFSM.AND);
        conditionChase1.AddOperation(targetIsNotCatchState, OPERATION_HFSM.AND);

        transitionToChase.AddCondition(conditionChase1);

        // Catch
        StateTransition transitionToCatch = new(catchForgeronState, 0);

        Condition conditionCatch1 = new("conditionCatch1");
        conditionCatch1.AddOperation(arrivedCloseToLarron, OPERATION_HFSM.NULL);
        conditionCatch1.AddOperation(targetIsCatchState, OPERATION_HFSM.AND);
        conditionCatch1.AddOperation(new PNJ_CanCatchLarron(), OPERATION_HFSM.AND);

        transitionToCatch.AddCondition(conditionCatch1);

        // Move To
        StateTransition transitionToMoveTo = new(moveToSecurityForgeronState, 0);

        Condition conditionToMoveTo1 = new("conditionToMoveTo1");
        conditionToMoveTo1.AddOperation(_missElementAlone, OPERATION_HFSM.NULL);

        Condition conditionToMoveTo2 = new("conditionToMoveTo2");
        conditionToMoveTo2.AddOperation(canPassToObserve, OPERATION_HFSM.NULL);

        transitionToMoveTo.AddCondition(conditionToMoveTo1);
        transitionToMoveTo.AddCondition(conditionToMoveTo2);

        // Observation
        StateTransition transitionToObservation = new(observeState, 0);

        Condition conditionObservation1 = new("conditionObservation1");
        conditionObservation1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionObservation1.AddOperation(_targetIsObserveState, OPERATION_HFSM.AND);

        transitionToObservation.AddCondition(conditionObservation1);

        AddStateTransitionIn(observeState, transitionToMoveTo);
        AddStateTransitionIn(observeState, transitionToChase);

        AddStateTransitionIn(moveToSecurityForgeronState, transitionToObservation);
        AddStateTransitionIn(moveToSecurityForgeronState, transitionToChase);

        AddStateTransitionIn(chaseForgeronState, transitionToCatch);
        AddStateTransitionIn(chaseForgeronState, transitionToMoveTo);

        AddStateTransitionIn(catchForgeronState, transitionToChase);


        /// Init all conditon out local
        // Mode Work
        Transition transitionToWork = new(0);

        Condition conditionWork1 = new("conditionWork1");
        conditionWork1.AddOperation(haveObject, OPERATION_HFSM.NULL);

        Condition conditionWork2 = new("conditionWork2");
        conditionWork2.AddOperation(haveCompletedObserve, OPERATION_HFSM.NULL);

        Condition conditionWork3 = new("conditionWork3");
        conditionWork3.AddOperation(loosLarron, OPERATION_HFSM.NULL);

        transitionToWork.AddCondition(conditionWork1);
        transitionToWork.AddCondition(conditionWork2);
        transitionToWork.AddCondition(conditionWork3);

        AddModeTransition<Forgeron_Work>(transitionToWork);
    }

    public override void ConditionMode()
    {
        Debug.Log("Mode Security");

        if (_showLarron.Try(_forgeron) && _larronHaveMissElement.Try(_forgeron))
        {
            ChangeStateTo(typeof(ChaseVenteState));
            return;
        }
        else if (_missElementAlone.Try(_forgeron))
        {
            _forgeron.MoveController.SetTarget();
        }
        else
        {
            _forgeron.MoveController.SetTarget<ObserveState>();
        }

        ChangeStateTo(typeof(MoveToSecurityForgeronState));
    }
}

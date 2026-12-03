using UnityEngine;

public class Marchand_Work : Mode
{
    private MarchandBrain _marchand;

    private PNJVente_HaveObject _haveElement;
    private PNJVente_HaveNotObject _haveNotElement;
    private PNJVente_HaveOrder _haveOrder;

    public Marchand_Work(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;

        /// Conditions
        Marchand_LessElementOnStall lessToolOnStall = new();
        _haveElement = new();
        _haveNotElement = new();
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();
        PNJ_TargetIs<StallMarchandState> targetIsStall = new();
        PNJ_TargetIs<ReserveMarchandState> targetIsReserve = new();
        PNJ_TargetIsNot<ReserveMarchandState> targetIsNotReserve = new();
        PNJ_TargetIsNot<StallMarchandState> targetIsNotStall = new();
        PNJ_TargetIs<IdleMarchandState> targetIsIdle = new();
        Marchand_HavePutElementOnStall havePutElementOnStall = new();


        /// Init all state
        IdleMarchandState idleState = new(brain);
        MoveToMarchandState moveToState = new(brain);
        StallMarchandState stallState = new(brain);
        ReserveMarchandState reserveState = new(brain);


        /// Init all conditon in local
        StateTransition transitionToMoveTo = new(moveToState, 0);

        Condition condition1 = new("condition1");
        condition1.AddOperation(lessToolOnStall, OPERATION_HFSM.NULL);
        condition1.AddOperation(targetIsNotReserve, OPERATION_HFSM.AND);

        Condition condition2 = new();
        condition2.AddOperation(_haveElement, OPERATION_HFSM.NULL);
        condition2.AddOperation(targetIsNotStall, OPERATION_HFSM.AND);

        Condition condition6 = new("condition6");
        condition6.AddOperation(havePutElementOnStall, OPERATION_HFSM.NULL);
        condition6.AddOperation(_haveNotElement, OPERATION_HFSM.AND);

        transitionToMoveTo.AddCondition(condition1);
        transitionToMoveTo.AddCondition(condition2);
        transitionToMoveTo.AddCondition(condition6);


        StateTransition transitionToReserve = new(reserveState, 0);

        Condition condition3 = new();
        condition3.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        condition3.AddOperation(targetIsReserve, OPERATION_HFSM.AND);

        transitionToReserve.AddCondition(condition3);


        StateTransition transitionToStall = new(stallState, 0);

        Condition condition4 = new();
        condition4.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        condition4.AddOperation(targetIsStall, OPERATION_HFSM.AND);

        transitionToStall.AddCondition(condition4);


        StateTransition transitionToIdle = new(idleState, 0);

        Condition condition5 = new();
        condition5.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        condition5.AddOperation(targetIsIdle, OPERATION_HFSM.AND);

        transitionToIdle.AddCondition(condition5);



        AddStateTransitionIn(moveToState, transitionToReserve);
        AddStateTransitionIn(moveToState, transitionToStall);
        AddStateTransitionIn(moveToState, transitionToIdle);


        AddStateTransitionIn(stallState, transitionToMoveTo);

        AddStateTransitionIn(reserveState, transitionToMoveTo);

        AddStateTransitionIn(idleState, transitionToMoveTo);
    }

    public override void ConditionMode()
    {
        _marchand.SetLoosLarron(false);

        if (_haveElement.Try(_marchand))
        {
            _marchand.MoveController.SetTarget<StallMarchandState>();
        }
        else
        {
            _marchand.MoveController.SetTarget<IdleMarchandState>();
        }

        ChangeStateTo(typeof(MoveToMarchandState));
    }
}


public class Marchand_Vente : Mode
{
    private MarchandBrain _marchand;

    private Marchand_HaveFoodForClient _haveFoodForClient;
    private Marchand_HaveCompletedBag _haveCompletedBag;
    private Marchand_HaveNotBag _haveNotBag;
    private PNJVente_HaveNotOrder _haveNotOrder;
    private PNJVente_HaveOrder _haveOrder;

    public Marchand_Vente(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;

        /// Conditions
        PNJ_ArrivedCloseToTarget arrivedCloseToTarget = new();

        PNJ_TargetIs<InteractClientMarchandState> targetIsInteractClient = new();
        PNJ_TargetIs<BagState> targetIsBag = new();

        PNJ_TargetIsNot<InteractClientMarchandState> targetIsNotInteractClient = new();
        PNJ_TargetIsNot<BagState> targetNotIsBag = new();

        _haveFoodForClient = new();
        Marchand_HaveNotFoodForClient haveNotFoodForClient = new();
        _haveNotOrder = new();
        _haveOrder = new();
        _haveCompletedBag = new();

        Marchand_HaveNotClientWaiting haveNotClientWaiting = new();
        Marchand_HaveBag haveBag = new();
        Marchand_CompletedClientOrder completedClientOrder = new();
        _haveNotBag = new();

        /// Init all state
        MoveToVenteMarchandState moveToVenteState = new(_marchand);
        InteractClientMarchandState interactClientState = new(_marchand);
        BagState bagState = new(_marchand);


        /// Init all conditon in local
        // Move To
        StateTransition transitionToMoveTo = new(moveToVenteState, 0);

        Condition conditionMoveTo1 = new();
        conditionMoveTo1.AddOperation(_haveFoodForClient, OPERATION_HFSM.NULL);
        conditionMoveTo1.AddOperation(targetIsNotInteractClient, OPERATION_HFSM.AND);
        conditionMoveTo1.AddOperation(targetNotIsBag, OPERATION_HFSM.AND);

        Condition conditionMoveTo2 = new();
        conditionMoveTo2.AddOperation(_haveNotOrder, OPERATION_HFSM.NULL);
        conditionMoveTo2.AddOperation(haveNotClientWaiting, OPERATION_HFSM.AND);

        Condition conditionMoveTo3 = new("conditionMoveTo3");
        conditionMoveTo3.AddOperation(_haveCompletedBag, OPERATION_HFSM.NULL);
        //conditionMoveTo3.AddOperation(_haveOrder, OPERATION_HFSM.AND);
        conditionMoveTo3.AddOperation(targetIsNotInteractClient, OPERATION_HFSM.AND);

        Condition conditionMoveTo4 = new();
        conditionMoveTo4.AddOperation(_haveFoodForClient, OPERATION_HFSM.NULL);
        conditionMoveTo4.AddOperation(targetIsInteractClient, OPERATION_HFSM.AND);

        transitionToMoveTo.AddCondition(conditionMoveTo1);
        transitionToMoveTo.AddCondition(conditionMoveTo2);
        transitionToMoveTo.AddCondition(conditionMoveTo3);
        transitionToMoveTo.AddCondition(conditionMoveTo4);

        // Interact Client
        StateTransition transitionToInteractClient = new(interactClientState, 0);

        Condition conditionInteractClient1 = new();
        conditionInteractClient1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionInteractClient1.AddOperation(targetIsInteractClient, OPERATION_HFSM.AND);

        transitionToInteractClient.AddCondition(conditionInteractClient1);

        // Bag
        StateTransition transitionToBag = new(bagState, 1);

        Condition conditionBag1 = new();
        conditionBag1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionBag1.AddOperation(targetIsBag, OPERATION_HFSM.AND);

        transitionToBag.AddCondition(conditionBag1);


        AddStateTransitionIn(moveToVenteState, transitionToInteractClient);
        AddStateTransitionIn(moveToVenteState, transitionToBag);

        AddStateTransitionIn(interactClientState, transitionToMoveTo);

        AddStateTransitionIn(bagState, transitionToMoveTo);


        /// Init all conditon out local
        // Mode Work
        Transition transitionToWork = new(0);

        Condition conditionToWork1 = new();
        conditionToWork1.AddOperation(haveNotFoodForClient, OPERATION_HFSM.NULL);
        conditionToWork1.AddOperation(_haveOrder, OPERATION_HFSM.AND);
        conditionToWork1.AddOperation(_haveNotBag, OPERATION_HFSM.AND);

        Condition conditionToWork2 = new();
        conditionToWork2.AddOperation(completedClientOrder, OPERATION_HFSM.NULL);

        transitionToWork.AddCondition(conditionToWork1);
        transitionToWork.AddCondition(conditionToWork2);

        AddModeTransition<Marchand_Work>(transitionToWork);
    }

    public override void ConditionMode()
    {
        if (_haveFoodForClient.Try(_marchand))
        {
            _marchand.MoveController.SetTarget<BagState>();
        }
        else if (_haveOrder.Try(_marchand) && _haveNotBag.Try(_marchand) && _haveCompletedBag.Try(_marchand))
        {
            _marchand.MoveController.SetTarget<BagState>();
        }
        else if (_haveNotOrder.Try(_marchand))
        {
            _marchand.MoveController.SetTarget<InteractClientMarchandState>();
        }


        ChangeStateTo(typeof(MoveToVenteMarchandState));
    }
}

public class Marchand_Security : SecurityMode
{
    private MarchandBrain _marchand;

    private PNJ_ShowLarron _showLarron;
    private Marchand_LarronHaveMissElement _larronHaveMissElement;
    private Marchand_MissElementAlone _missElementAlone;
    private PNJ_TargetIs<ObserveState> _targetIsObserveState;
    public Marchand_Security(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;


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
        ChaseVenteState chaseMarchandState = new(brain);
        CatchMarchandState catchMarchandState = new(brain);
        ObserveMarchandState observeState = new(brain);
        MoveToSecurityMarchandState moveToSecurityMarchandState = new(brain);


        /// Init all conditon in local
        // Chase
        StateTransition transitionToChase = new(chaseMarchandState, 0);

        Condition conditionChase1 = new();
        conditionChase1.AddOperation(_showLarron, OPERATION_HFSM.AND);
        conditionChase1.AddOperation(_larronHaveMissElement, OPERATION_HFSM.AND);
        conditionChase1.AddOperation(targetIsNotCatchState, OPERATION_HFSM.AND);

        transitionToChase.AddCondition(conditionChase1);

        // Catch
        StateTransition transitionToCatch = new(catchMarchandState, 0);

        Condition conditionCatch1 = new();
        conditionCatch1.AddOperation(arrivedCloseToLarron, OPERATION_HFSM.NULL);
        conditionCatch1.AddOperation(targetIsCatchState, OPERATION_HFSM.AND);
        conditionCatch1.AddOperation(new PNJ_CanCatchLarron(), OPERATION_HFSM.AND);

        transitionToCatch.AddCondition(conditionCatch1);

        // Move To
        StateTransition transitionToMoveTo = new(moveToSecurityMarchandState, 0);

        Condition conditionToMoveTo1 = new();
        conditionToMoveTo1.AddOperation(_missElementAlone, OPERATION_HFSM.NULL);

        Condition conditionToMoveTo2 = new();
        conditionToMoveTo2.AddOperation(canPassToObserve, OPERATION_HFSM.NULL);

        transitionToMoveTo.AddCondition(conditionToMoveTo1);
        transitionToMoveTo.AddCondition(conditionToMoveTo2);

        // Observation
        StateTransition transitionToObservation = new(observeState, 0);

        Condition conditionObservation1 = new();
        conditionObservation1.AddOperation(arrivedCloseToTarget, OPERATION_HFSM.NULL);
        conditionObservation1.AddOperation(_targetIsObserveState, OPERATION_HFSM.AND);

        transitionToObservation.AddCondition(conditionObservation1);

        AddStateTransitionIn(observeState, transitionToMoveTo);
        AddStateTransitionIn(observeState, transitionToChase);

        AddStateTransitionIn(moveToSecurityMarchandState, transitionToObservation);
        AddStateTransitionIn(moveToSecurityMarchandState, transitionToChase);

        AddStateTransitionIn(chaseMarchandState, transitionToCatch);
        AddStateTransitionIn(chaseMarchandState, transitionToMoveTo);

        AddStateTransitionIn(catchMarchandState, transitionToChase);


        /// Init all conditon out local
        // Mode Work
        Transition transitionToWork = new(0);

        Condition conditionWork1 = new();
        conditionWork1.AddOperation(haveObject, OPERATION_HFSM.NULL);

        Condition conditionWork2 = new();
        conditionWork2.AddOperation(haveCompletedObserve, OPERATION_HFSM.NULL);

        Condition conditionWork3 = new();
        conditionWork3.AddOperation(loosLarron, OPERATION_HFSM.NULL);

        transitionToWork.AddCondition(conditionWork1);
        transitionToWork.AddCondition(conditionWork2);
        transitionToWork.AddCondition(conditionWork3);

        AddModeTransition<Marchand_Work>(transitionToWork);
    }

    public override void ConditionMode()
    {
        if (_showLarron.Try(_marchand) && _larronHaveMissElement.Try(_marchand))
        {
            ChangeStateTo(typeof(ChaseVenteState));
            return;
        }
        else if (_missElementAlone.Try(_marchand))
        {
            _marchand.MoveController.SetTarget();
        }
        else
        {
            _marchand.MoveController.SetTarget<ObserveState>();
        }

        ChangeStateTo(typeof(MoveToSecurityMarchandState));
    }
}


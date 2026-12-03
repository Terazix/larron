using UnityEngine;

public class PaysanSecurityModeHFSM : SecurityMode
{
    public PaysanSecurityModeHFSM(PaysanBrain brain) : base(brain)
    {
        // ============================
        // CREATE STATES
        // ============================

        ChaseStatePaysanHFSM chaseState = new(brain);
        CatchStatePaysanHFSM catchState = new(brain);
        PatrolStatePaysanHFSM patrolState = new(brain);

        // ============================
        // IN TRANSITIONS
        // ============================

        // Chase → Catch
        StateTransition chaseToCatch = new(catchState, 0);
        Condition chaseToCatchCondition = new();
        chaseToCatchCondition.AddOperation(new PNJ_ArrivedCloseToLarron(0.5f), OPERATION_HFSM.NULL);
        chaseToCatchCondition.AddOperation(new PNJ_CanCatchLarron(), OPERATION_HFSM.AND);
        chaseToCatch.AddCondition(chaseToCatchCondition);
        AddStateTransitionIn(chaseState, chaseToCatch);


        // Patrol → Chase
        StateTransition PatrolToChase = new(chaseState, 0);
        Condition PatrolCondition = new();
        PatrolCondition.AddOperation(new LarronDetectedCondition(), OPERATION_HFSM.NULL);
        PatrolToChase.AddCondition(PatrolCondition);
        AddStateTransitionIn(patrolState, PatrolToChase);

        _statesTransition[catchState] = new();

        // ============================
        // OUT TRANSITION (Security → Work)
        // ============================

        Transition securityToWork = new(0);

        Condition catchCompletedCondition = new();
        catchCompletedCondition.AddOperation(new CatchCompletedCondition(), OPERATION_HFSM.NULL);
        securityToWork.AddCondition(catchCompletedCondition);

        Condition chaseTimedOutCondition = new();
        chaseTimedOutCondition.AddOperation(new ChaseTimedOutCondition(), OPERATION_HFSM.NULL);
        securityToWork.AddCondition(chaseTimedOutCondition);

        Condition patrolCompletedCondition = new();
        patrolCompletedCondition.AddOperation(new PatrolCompletedCondition(), OPERATION_HFSM.NULL);
        securityToWork.AddCondition(patrolCompletedCondition);

        Condition looseLarron = new();
        looseLarron.AddOperation(new PNJ_HaveLoosLarron(), OPERATION_HFSM.NULL);
        securityToWork.AddCondition(looseLarron);

        AddModeTransition<PaysanWorkModeHFSM>(securityToWork);
    }

    public override void ConditionMode()
    {
        if (Brain is PaysanBrain paysan)
        {
            bool larronDetected = paysan.GetIsLarronDetected();
            bool fieldRansacked = paysan.GetIsFieldRansacked();
            bool larronNearRansackedPlantation = paysan.IsLarronNearRansackedPlantation();

            paysan.SetIsLarronDetected(false);
            paysan.SetIsFieldRansacked(false);


            if (larronDetected && larronNearRansackedPlantation)
            {
                Debug.Log("Paysan: SecurityMode → Chase (Larron caught near a ransacked plantation)");
                ChangeStateTo(typeof(ChaseStatePaysanHFSM));
            }
            else if (fieldRansacked)
            {
                Debug.Log("Paysan: SecurityMode → Patrol (field was ransacked, but Larron not caught red-handed)");
                ChangeStateTo(typeof(PatrolStatePaysanHFSM));
            }
            else
            {
                Debug.Log("Paysan: SecurityMode → Patrol (Larron seen but not near a ransacked plantation)");
                ChangeStateTo(typeof(PatrolStatePaysanHFSM));
            }
        }
    }
}

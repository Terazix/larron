using UnityEngine;

public class PaysanFieldModeHFSM : Mode
{
    private PaysanBrain _paysan;
    public PaysanFieldModeHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;

        // ============================
        // CREATE STATES
        // ============================

        PlantStatePaysanHFSM plantState = new(brain);
        WaterStatePaysanHFSM waterState = new(brain);
        HarvestStatePaysanHFSM harvestState = new(brain);

        // Register states in the transition dictionary (no in-transitions needed,
        // each action is standalone and exits via the out transition)
        _statesTransition[plantState] = new();
        _statesTransition[waterState] = new();
        _statesTransition[harvestState] = new();

        // ============================
        // OUT TRANSITION (Field → Work)
        // ============================

        // When the current action is completed → switch back to Work mode
        Transition fieldToWork = new(0);
        Condition fieldToWorkCondition = new();
        fieldToWorkCondition.AddOperation(new ActionCompletedCondition(), OPERATION_HFSM.NULL);
        fieldToWork.AddCondition(fieldToWorkCondition);
        AddModeTransition<PaysanWorkModeHFSM>(fieldToWork);
    }

    public override void ConditionMode()
    {
        Plantation plantation = _paysan.GetCurrentPlantation();

        if (plantation == null)
        {
            Debug.LogWarning("Paysan: FieldMode - No plantation found, cannot start action");
            return;
        }

        switch (plantation.GetCurrentState())
        {
            case PlantationState.Empty:
                _paysan.SetCurrentTarget(PaysanTargetType.Plant);
                ChangeStateTo(typeof(PlantStatePaysanHFSM));
                break;

            case PlantationState.Planted:
                _paysan.SetCurrentTarget(PaysanTargetType.Water);
                ChangeStateTo(typeof(WaterStatePaysanHFSM));
                break;

            case PlantationState.Ready:
                _paysan.SetCurrentTarget(PaysanTargetType.Harvest);
                ChangeStateTo(typeof(HarvestStatePaysanHFSM));
                break;

            default:
                Debug.LogWarning("Paysan: FieldMode - Plantation is Watered (growing), no action possible");
                break;
        }
        
    }
}

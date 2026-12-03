using UnityEngine;

public class ConditionDialogue_ChaosThreshold : ConditionDialogue
{
    public enum ChaosReward
    {
        CanClimb,
        CanMoveObject
    }

    [Header("Chaos Condition")]
    [SerializeField] private int _requiredMaxChaosPoint = 250;
    [SerializeField] private ChaosReward _rewardToCheck;



    public override bool IsValid(GameObject player)
    {
        if (SavingLocal.Instance.LocalSave.LarronData.MaxChaosPoint < _requiredMaxChaosPoint)
        {
            return false;
        }

        return IsRewardStillLocked();
    }

    private bool IsRewardStillLocked()
    {
        var data = SavingLocal.Instance.LocalSave.LarronData;

        switch (_rewardToCheck)
        {
            case ChaosReward.CanClimb:
                return !data.CanClimb;

            case ChaosReward.CanMoveObject:
                return !data.CanMoveObject;

            default:
                return false;
        }
    }

}
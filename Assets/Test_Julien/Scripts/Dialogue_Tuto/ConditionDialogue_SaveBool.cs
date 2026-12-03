using UnityEngine;

public class ConditionDialogue_SaveBool : ConditionDialogue
{
    public enum SaveBoolKey
    {
        HaveFinishTuto,
        DiscoverTavern
    }

    [Header("Save Condition")]
    [SerializeField] private SaveBoolKey _saveBoolKey;
    [SerializeField] private bool _expectedValue = false;

    public override bool IsValid(GameObject player)
    {
        bool currentValue = GetSaveBoolValue();

        return currentValue == _expectedValue;
    }

    private bool GetSaveBoolValue()
    {
        TemplateSaveLarronData larronData = SavingLocal.Instance.LocalSave.LarronData;

        switch (_saveBoolKey)
        {
            case SaveBoolKey.HaveFinishTuto:
                return larronData.HaveFinishTuto;

            case SaveBoolKey.DiscoverTavern:
                return larronData.DiscoverTavern;

            default:
                return false;
        }
    }
}
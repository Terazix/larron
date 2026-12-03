using System.Collections;
using UnityEngine;

public class EffectDialogue_CompleteDiscoverTavern : EffectDialogue
{
    [Header("Save")]
    [SerializeField] private bool _completeDiscoverTavern = true;

    public override IEnumerator OnAfterDialogue(GameObject player)
    {
        SavingLocal.Instance.LocalSave.LarronData.SetDiscoverTavern(_completeDiscoverTavern);
        SavingLocal.Instance.SaveLocalData();

        yield break;
    }

    public override IEnumerator OnBeforeDialogue(GameObject player)
    {
        yield break;
    }
}
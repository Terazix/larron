using System.Collections;
using UnityEngine;

public class EffectDialogue_CompleteSkill1 : EffectDialogue
{
    [Header("Tutorial Save")]
    [SerializeField] private bool _completeSkill1 = true;
    [SerializeField] private GameObject _popUpClimb;

    public override IEnumerator OnAfterDialogue(GameObject player)
    {
        SavingLocal.Instance.LocalSave.LarronData.SetCanClimb(_completeSkill1);
        SavingLocal.Instance.LocalSave.LarronData.SetMaxChaosPoint(250);
        SavingLocal.Instance.SaveLocalData();

        _popUpClimb.SetActive(true);

        yield break;
    }

    public override IEnumerator OnBeforeDialogue(GameObject player)
    {
        yield break;
    }
}
using System.Collections;
using UnityEngine;

public class EffectDialogue_CompleteSkill2 : EffectDialogue
{
    [Header("Tutorial Save")]
    [SerializeField] private bool _completeSkill2 = true;
    [SerializeField] private GameObject _popUpMoveObject;

    public override IEnumerator OnAfterDialogue(GameObject player)
    {
        SavingLocal.Instance.LocalSave.LarronData.SetCanMoveObject(_completeSkill2);
        SavingLocal.Instance.LocalSave.LarronData.SetMaxChaosPoint(500);
        SavingLocal.Instance.SaveLocalData();

        _popUpMoveObject.SetActive(true);

        yield break;
    }

    public override IEnumerator OnBeforeDialogue(GameObject player)
    {
        yield break;
    }
}
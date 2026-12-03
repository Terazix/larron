using System.Collections;
using UnityEngine;

public class EffectDialogue_CompleteTutorial : EffectDialogue
{
    [Header("Tutorial Save")]
    [SerializeField] private bool _completeTutorialAtEnd = true;
    [SerializeField] private string _areaAfterTutorial = "Village";

    public override IEnumerator OnAfterDialogue(GameObject player)
    {
        SavingLocal.Instance.LocalSave.LarronData.SetHaveFinishTuto(_completeTutorialAtEnd);
        SavingLocal.Instance.LocalSave.LarronData.SetAreaLarron(_areaAfterTutorial);
        SavingLocal.Instance.SaveLocalData();

        yield break;
    }

    public override IEnumerator OnBeforeDialogue(GameObject player)
    {
        yield break;
    }
}
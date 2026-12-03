using System.Collections;
using UnityEngine;

public class EffectDialogue_ActivePopUpTuto : EffectDialogue
{
    [Header("Config")]
    [SerializeField] private GameObject _panelCommandTuto;

    private bool _isPopUpFinished = false;

    public override IEnumerator OnAfterDialogue(GameObject player)
    {
        _panelCommandTuto.SetActive(true);

        yield return new WaitUntil(() => _isPopUpFinished);

        _panelCommandTuto.SetActive(false);

        yield break;
    }

    public override IEnumerator OnBeforeDialogue(GameObject player)
    {
        yield break;
    }
    public void FinishPopUp()
    {
        _isPopUpFinished = true;
    }

}
using System.Collections;
using UnityEngine;

public class DialogueSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StoryDialogueManager _storyDialogueManager;
    [SerializeField] private DialogueData _dialogueDataFR;
    [SerializeField] private DialogueData _dialogueDataEN;

    [Header("Conditions")]
    [SerializeField] private ConditionDialogue _condition;

    [Header("Effect")]
    [SerializeField] private EffectDialogue _effect;

    [Header("Timing")]
    [SerializeField] private float _delayBeforeDialogue = 0.5f;

    [Header("Player Control")]
    [SerializeField] private bool _disableBehavioursDuringDialogue = true;
    [SerializeField] private MonoBehaviour[] _behavioursToDisable;

    [Header("Behaviour")]
    [SerializeField] private bool _triggerOnlyOnce = true;

    private bool _hasTriggered;
    private bool _isRunningSequence;
    private bool[] _previousBehaviourStates;

    public void TryStart(GameObject player)
    {
        if (_isRunningSequence)
        {
            return;
        }

        if (_triggerOnlyOnce && _hasTriggered)
        {
            return;
        }

        if (!IsConditionValid(player))
        {
            return;
        }

        _hasTriggered = true;
        StartCoroutine(StartSequence(player));
    }

    private IEnumerator StartSequence(GameObject player)
    {
        _isRunningSequence = true;

        yield return new WaitForSeconds(_delayBeforeDialogue);

        if (_effect != null)
        {
            yield return _effect.OnBeforeDialogue(player);
        }

        SetBehavioursEnabled(false);

        int language = SavingLocal.Instance.LocalSave.SettingsData.Language;
        DialogueData dialogueData = language == 1 ? _dialogueDataFR : _dialogueDataEN;

        yield return _storyDialogueManager.PlayDialogueSequence(dialogueData);

        SetBehavioursEnabled(true);

        if (_effect != null)
        {
            yield return _effect.OnAfterDialogue(player);
        }

        _isRunningSequence = false;
    }

    private bool IsConditionValid(GameObject player)
    {
        return _condition == null || _condition.IsValid(player);
    }

    private void SetBehavioursEnabled(bool enabled)
    {
        if (!_disableBehavioursDuringDialogue)
        {
            return;
        }
        //Desactive les scripts
        if (!enabled)
        {
            _previousBehaviourStates = new bool[_behavioursToDisable.Length];

            for (int i = 0; i < _behavioursToDisable.Length; i++)
            {
                _previousBehaviourStates[i] = _behavioursToDisable[i].enabled;
                _behavioursToDisable[i].enabled = false;
            }

            return;
        }
        //Reactive les scripts
        for (int i = 0; i < _behavioursToDisable.Length; i++)
        {
            _behavioursToDisable[i].enabled = _previousBehaviourStates[i];
        }
    }
}
using System.Collections;
using UnityEngine;

public class StoryDialogueManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DialogueSystem _dialogueSystem;

    private bool _isPlayingDialogue = false;

    public bool IsPlayingDialogue => _isPlayingDialogue;

    public IEnumerator PlayDialogueSequence(DialogueData dialogueData)
    {
        if (_isPlayingDialogue)
        {
            yield break;
        }

        _isPlayingDialogue = true;

        _dialogueSystem.StartDialogue(dialogueData);

        yield return new WaitUntil(() => !DialogueSystem.IsDialogueActive);

        _isPlayingDialogue = false;
    }
}
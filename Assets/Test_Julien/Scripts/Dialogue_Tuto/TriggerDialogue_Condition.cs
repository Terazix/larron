using UnityEngine;
[RequireComponent(typeof(DialogueSequence))]
public class TriggerDialogue_Condition : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DialogueSequence _dialogueSequence;

    public void TryTriggerDialogue(GameObject player)
    {
        _dialogueSequence.TryStart(player);
    }
}
using UnityEngine;

[RequireComponent(typeof(DialogueSequence))]
public class ZoneTriggerDialogue : MonoBehaviour
{
    public enum TriggerMode
    {
        OnEnter,
        OnExit
    }

    [Header("References")]
    [SerializeField] private DialogueSequence _dialogueSequence;

    [Header("Trigger")]
    [SerializeField] private TriggerMode _triggerMode = TriggerMode.OnExit;
    [SerializeField] private string _playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (_triggerMode == TriggerMode.OnEnter)
        {
            TryTrigger(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (_triggerMode == TriggerMode.OnExit)
        {
            TryTrigger(other);
        }
    }

    private void TryTrigger(Collider other)
    {
        if (!other.CompareTag(_playerTag))
        {
            return;
        }

        _dialogueSequence.TryStart(other.gameObject);
    }
}
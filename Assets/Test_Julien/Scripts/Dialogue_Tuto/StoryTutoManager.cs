//// TODO delete


//using System.Collections;
//using UnityEngine;

//public class StoryTutoManager : MonoBehaviour
//{
//    [Header("References")]
//    [SerializeField] private DialogueSystem _dialogueSystem;
//    [SerializeField] private DialogueData _dialogueData;

//    [Header("Behaviour")]
//    [SerializeField] private bool _completeTutorialAtEnd = false;
//    [SerializeField] private bool _useControlsPopup = false;
//    [SerializeField] private int _timerBeforeControlsPopup = 2;

//    private bool _hasStartedSequence = false;

//    public void OnPlayerTriggeredStoryZone()
//    {
//        if (_hasStartedSequence)
//        {
//            return;
//        }

//        if (SavingLocal.Instance == null || SavingLocal.Instance.LocalSave == null)
//        {
//            Debug.LogWarning("StoryTutoManager : SavingLocal introuvable.");
//            return;
//        }

//        if (SavingLocal.Instance.LocalSave.LarronData.HaveFinishTuto)
//        {
//            return;
//        }

//        StartCoroutine(StartStorySequenceCoroutine());
        
//    }

//    private IEnumerator StartStorySequenceCoroutine()
//    {
//        _hasStartedSequence = true;

//        _dialogueSystem.StartDialogue(_dialogueData);

//        // Attendre la fin du dialogue
//        yield return new WaitUntil(() => !DialogueSystem.IsDialogueActive);
//        StartCoroutine(Step_ControlsPopup());

//        if (_completeTutorialAtEnd)
//        {
//            SavingLocal.Instance.LocalSave.LarronData.SetHaveFinishTuto(true);
//            SavingLocal.Instance.LocalSave.LarronData.SetAreaLarron("Village");
//            SavingLocal.Instance.SaveLocalData();
//        }
//    }
//    private IEnumerator Step_ControlsPopup()
//    {
//        if (!_useControlsPopup)
//        {
//            yield break;
//        }
//        yield return new WaitForSeconds(_timerBeforeControlsPopup);

//        // Fonction qui affiche la popup de contrôle
//    }

//}
//// TODO delete

//using UnityEngine;

//public class ZoneTriggerStory : MonoBehaviour
//{
//    public enum TriggerMode
//    {
//        OnEnter,
//        OnExit
//    }

//    [Header("References")]
//    [SerializeField] private StoryTutoManager _storyTutoManager;

//    [Header("Settings")]
//    [SerializeField] private TriggerMode _triggerMode = TriggerMode.OnExit;
//    [SerializeField] private string _playerTag = "Player";

//    private bool _hasTriggered = false;

//    private void OnTriggerEnter(Collider other)
//    {
//        if (_triggerMode != TriggerMode.OnEnter)
//        {
//            return;
//        }

//        TryTrigger(other);
//    }

//    private void OnTriggerExit(Collider other)
//    {
//        if (_triggerMode != TriggerMode.OnExit)
//        {
//            return;
//        }

//        TryTrigger(other);
//    }

//    private void TryTrigger(Collider other)
//    {
//        if (_hasTriggered)
//        {
//            return;
//        }

//        if (!other.CompareTag(_playerTag))
//        {
//            return;
//        }

//        _hasTriggered = true;

//        if (_storyTutoManager != null)
//        {
//            _storyTutoManager.OnPlayerTriggeredStoryZone();
//        }
//    }
//}
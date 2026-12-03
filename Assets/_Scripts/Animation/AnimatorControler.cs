using System.Collections;
using UnityEngine;
using UnityEngine.Events;


public class AnimatorControler : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    [SerializeField] private UnityEvent _event = null;

    private const float FAKE_ANIMATION_DURATION = 1f;

    public Animator Animator => _animator;

    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();

            if (_animator == null)
                Debug.LogWarning($"AnimatorControler on '{gameObject.name}': no Animator assigned and none found on this GameObject. Animation triggers will be faked with a {FAKE_ANIMATION_DURATION}s delay.");
        }
    }

    public void ActiveParameters(string animationName, int value)
    {
        if (_animator == null) return;

        if (_animator.GetInteger(animationName) == value)
            return;

        _animator.SetInteger(animationName, value);
    }

    public void ActiveParameters(string animationName, float value)
    {
        if (_animator == null) return;

        if (_animator.GetFloat(animationName) == value)
            return;

        _animator.SetFloat(animationName, value);
    }

    public void ActiveParameters(string animationName, bool value)
    {
        if (_animator == null) return;

        if (_animator.GetBool(animationName) == value)
            return;

        _animator.SetBool(animationName, value);
    }

    public void ActiveParameters(string animationName)
    {
        if (_animator == null)
        {
            StartCoroutine(InvokeEventAfterDelay(FAKE_ANIMATION_DURATION));
            return;
        }

        _animator.SetTrigger(animationName);
    }

    private IEnumerator InvokeEventAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        UseEvent();
    }

    public void AddEvent(UnityAction action)
    {
        _event.AddListener(action);
    }

    public void ClearEvent()
    {
        _event.RemoveAllListeners();
    }

    public void UseEvent()
    {
        _event?.Invoke();
    }
}

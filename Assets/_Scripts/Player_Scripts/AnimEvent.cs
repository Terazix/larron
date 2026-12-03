using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimEvent : MonoBehaviour
{
    [SerializeField] private UnityEvent _endStopHeld;
    [SerializeField] private UnityEvent _endHeld;
    [SerializeField] private UnityEvent _held;
    [SerializeField] private UnityEvent _stopHeld;

    private Action _animEvent;

    public void SetAnimEvent(Action action)
    {
        _animEvent = action;
    }

    private void UseAnimEvent()
    {
        Action oldEvent = _animEvent;
        if (_animEvent != null)
            _animEvent.Invoke();
        if (oldEvent == _animEvent)
            _animEvent = null;
    }

    private void WalkSound()
    {
        string stepSound = SoundSystem.Instance.GetRandomClip(new List<string>() { "Larron_pas1", "Larron_pas2", "Larron_pas3", "Larron_pas4" });
        SoundSystem.Instance.PlaySound(stepSound, transform.position, SoundSystem.Distance.Infiny);
    }

    private void FallCrashSound()
    {
        string damageSound = SoundSystem.Instance.GetRandomClip(new List<string>() { "Larron_dégat1", "Larron_dégat2", "Larron_dégat3" });
        SoundSystem.Instance.PlaySound(damageSound, transform.position, SoundSystem.Distance.Infiny);
    }

    private void ThrowSound()
    {
        SoundSystem.Instance.PlaySound("Larron_light_throw", transform.position, SoundSystem.Distance.Infiny);
    }

    private void EndStopHeld() => _endStopHeld?.Invoke();
    private void EndHeld() => _endHeld?.Invoke();
    private void Held() => _held?.Invoke();
    private void StopHeld() => _stopHeld?.Invoke();
}

using System;
using System.Collections.Generic;
using UnityEngine;

public class LookController : MonoBehaviour
{
    [SerializeField] protected PnjSecurityBrain _brain;

    protected TimeSystem _timer = new();

    protected virtual void FixedUpdate()
    {
        CompletedTimer();
    }

    protected virtual void OnTriggerEnter(Collider other)
    {}

    protected void CompletedTimer(Action action = null)
    {
        if (_timer.HaveCompletedTimer())
        {
            _timer.ClearTimer();

            _brain.SetLoosLarron(true);

            action?.Invoke();
        }
    }
}

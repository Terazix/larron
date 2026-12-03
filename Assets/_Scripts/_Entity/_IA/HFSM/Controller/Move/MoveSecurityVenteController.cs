using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MoveSecurityVenteController : MoveIAController
{
    [SerializeField] List<Transform> _observesTarget = new();

    private int _idx = 0;

    public Transform ObserveTarget => _observesTarget[_idx];
    public bool TryAll => _idx >= _observesTarget.Count -1;

    public void Clear()
    {
        _idx = 0;
    }

    private Transform GetNextObserveTarget()
    {
       return _observesTarget[++_idx];
    }

    public void MoveTo(bool toNextTarget = false)
    {


        switch (toNextTarget)
        {
            case false:
                SetDestination(_observesTarget[_idx].position);
                break;

            case true:
                SetDestination(GetNextObserveTarget().position);
                break;
        }
    }
}

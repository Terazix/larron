using System;
using UnityEngine;
using UnityEngine.AI;

public class MoveIAController : MonoBehaviour
{
    [SerializeField] protected NavMeshAgent _agent;

    private Type _stateTarget = null;

    protected Vector3 _targetDestination = Vector3.zero;
    protected Vector2 _targetPosition = Vector2.zero;

    public Type StateTarget => _stateTarget;

    bool _validateRotation = false;

    public bool ValidateRotation => _validateRotation;

    public void SetTarget<T>() where T : IAState
    {
        _stateTarget = typeof(T);
    }

    public void SetTarget()
    {
        _stateTarget = null;
    }

    public void SetDestination(Vector3 positionTarget)
    {
        _targetDestination = positionTarget;

        _targetPosition = new(positionTarget.x, positionTarget.z);

        _agent.SetDestination(_targetDestination);
    }

    public void SetDestination<T>(Vector3 positionTarget) where T : IAState
    {
        SetDestination(positionTarget);

        SetTarget<T>();
    }

    public void StopMovement()
    {
        _agent.isStopped = true;
        _agent.ResetPath();
        _agent.velocity = Vector3.zero;
    }

    public float GetDistance()
    {
        Vector2 agent = new Vector2(_agent.transform.position.x, _agent.transform.position.z);

        return Vector2.Distance(_targetPosition, agent);
    }

    public void DebugDistance()
    {
        Debug.Log($"{GetDistance()}  |  {_stateTarget}");
    }

    public bool CanMove(float minDis = 0.3f)
    {
        //Debug.Log($"{GetDistance()}  {_stateTarget}");

        if (GetDistance() <= minDis)
        {
            SetDestination(_agent.transform.position);
            return false;
        }

        return true;
    }

    public void SetValidateRotation(bool value)
    {
        _validateRotation = value;
    }
}

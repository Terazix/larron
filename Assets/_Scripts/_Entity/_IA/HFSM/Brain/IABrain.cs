using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class IABrain : MonoBehaviour
{
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Transform _body;
    [SerializeField] private Transform _head;
    [SerializeField] private Transform _hand;

    [Header("Mimique")]
    [SerializeField] private MimiqueController _mimiqueController;


    // Mode => all Mode off IA like Work...
    // StateTransition => all global transition to Mode in IA
    // Type is Mode
    protected Dictionary<Type, List<Transition>> _modesTransition = new(); // Out local

    private Dictionary<Type, Mode> _modes = new();

    protected Mode _currentMode = null;

    public NavMeshAgent Agent => _agent;
    public Transform Body => _body;
    public Transform Head => _head;
    public Transform Hand => _hand;
    public MimiqueController Mimique => _mimiqueController;

    float baseSpeed;

    public Mode CurrentMode => _currentMode;

    protected virtual void Awake()
    {
        baseSpeed = _agent.speed;
    }

    private void Update()
    {
        TryGlobalTransition(); // Try conditions In of all Mode in IA Global

        _currentMode.TryOutTransition(); // Try conditions Out in current Mode Local

        _currentMode.TryInTransition(); // Try conditions In in current Mode Local

        _currentMode?.CurrentState?.Update(); // Update of state 
    }

    public virtual void TryGlobalTransition()
    {
        ModeTransition.TryModeTransition(this, _modesTransition, _modes, _currentMode);
    }

    public void AddModeTransition<T>(Transition transition) where T : Mode
    {
        ModeTransition.AddModeTransition<T>(this, _modesTransition, _modes, transition);
    }

    public void ChangeMode(Type mode)
    {
        _currentMode = ModeTransition.GetModeByType(mode, _modes);

        _currentMode?.ConditionMode();
    }

    public virtual void ChangeMode(Mode mode)
    {
        mode.SetCurrentState(_currentMode.CurrentState);

        _currentMode = mode;

        _currentMode?.ConditionMode();
    }

    public void AddMode<T>() where T : Mode
    {
        Type modeType = typeof(T);
        Mode mode = (Mode)Activator.CreateInstance(modeType, new object[] { this });

        if (_modes.ContainsKey(modeType) == false)
            _modes[modeType] = mode;
        else
            Debug.Log($"Have in {modeType.Name}");
    }

    public void PassToChaseSpeed()
    {
        _agent.speed = baseSpeed * 2f;
    }

    public void ResetSpeed()
    {
        _agent.speed = baseSpeed;
    }

    public void StopSpeed()
    {
        _agent.SetDestination(_agent.transform.position);
        _agent.speed = 0;
    }

    public virtual void ChaseTarget(Vector3 targetPos) { }
}

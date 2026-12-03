using System;
using System.Collections.Generic;
using UnityEngine;

public class Mode
{
    protected Dictionary<IAState, List<Transition>> _statesTransition = new(); // In local

    // Type is Mode
    protected Dictionary<Type, List<Transition>> _modesTransition = new(); // Out local

    private Dictionary<Type, Mode> _modes = new();

    protected IAState _currentState = null;

    private IABrain _brain = null;

    public IAState CurrentState => _currentState;
    public IABrain Brain => _brain;

    public Mode(IABrain brain)
    {
        _brain = brain;
    }

    public void SetCurrentState(IAState state)
    {
        _currentState = state;
    }

    public void TryInTransition()
    {
        List<Transition> stateTransitions = _statesTransition[_currentState];

        foreach (StateTransition stateTransition in stateTransitions)
        {
            if (stateTransition.ValideConditions(_brain))
            {
                ChangeState(stateTransition.NextState);
                return;
            }
        }
    }

    public virtual void TryOutTransition()
    {
        ModeTransition.TryModeTransition(Brain, _modesTransition, _modes, this);
    }

    public void ChangeState(IAState state)
    {
        _currentState?.Exit();

        _currentState = state;

        _currentState?.Start();
    }

    public void ChangeStateTo(Type state)
    {
        foreach (var item in _statesTransition.Keys)
        {
            if (state == item.GetType())
            {
                ChangeState(item);
                return;
            }
        }

        Debug.LogWarning($"Value dont find {state.Name}");
    }


    public void AddStateTransitionIn(IAState current, StateTransition transition)
    {
        AddStateTransitionIn(current);

        ModeTransition.ChangePriorityOfTransition(_statesTransition[current], transition);

        _statesTransition[current].Add(transition);
    }
    public void AddStateTransitionIn(IAState current)
    {
        if (_statesTransition.ContainsKey(current) == false)
        {
            _statesTransition[current] = new();
        }
    }


    public void AddModeTransition<T>(Transition transition) where T : Mode
    {
        ModeTransition.AddModeTransition<T>(Brain, _modesTransition, _modes, transition);
    }

    public virtual void ConditionMode()
    {

    }

}

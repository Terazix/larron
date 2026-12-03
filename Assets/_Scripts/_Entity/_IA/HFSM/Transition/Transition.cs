using System;
using System.Collections.Generic;
using UnityEngine;

public class Transition : IComparable<Transition>
{
    private List<Condition> conditions = new();

    private int priority = -1;


    public List<Condition> Conditions => conditions;
    public int Priority => priority;

    public Transition(int _priority)
    {
        priority = _priority;
    }

    public void AddCondition(Condition condition)
    {
        conditions.Add(condition);
    }

    public void SetPriority(int value)
    {
        priority = value;
    }

    // Check all condition in condition
    // Return
    //      True: can pass to next State
    //      False: can't pass to next State
    private bool ValideCondition(Condition condition, IABrain brain)
    {
        List<Tuple<IAStateCondition, OPERATION_HFSM>> conditions = condition.conditions;

        bool valid = conditions[0].Item1.Try(brain); // Try first IAStateCondition

        if (conditions.Count <= 1)
            return valid;

        for (int i = 1; i < conditions.Count ; i++)
        {
            switch(conditions[i].Item2)
            {
                // IAStateCondition I have an operation AND 
                //  valid && IAStateCondition I
                case OPERATION_HFSM.AND :
                    if (valid && conditions[i].Item1.Try(brain) == false)
                        valid = false;
                    break;

                // IAStateCondition I have an operation OR 
                //  valid || IAStateCondition I
                case OPERATION_HFSM.OR:
                    if (valid == false && conditions[i].Item1.Try(brain))
                        valid = true;
                    break;
            }
        }

        return valid;
    }

    // Try all condition of current State
    public bool ValideConditions(IABrain brain)
    {
        for (int i = 0; i < conditions.Count ; i++)
        {
            if (ValideCondition(conditions[i], brain))
            {
                return true;
            }
        }

        return false;
    }

    public int CompareTo(Transition other)
    {
        if(other == null) return 1;

        return Priority.CompareTo(other.Priority);
    }
}

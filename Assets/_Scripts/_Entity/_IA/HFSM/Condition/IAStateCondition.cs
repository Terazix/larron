using System;
using System.Collections.Generic;
using UnityEngine;

public enum OPERATION_HFSM
{
    NULL,
    AND,
    OR
}

public class Condition
{
    public string Name { get; set; }

    public List<Tuple<IAStateCondition, OPERATION_HFSM>> conditions = new();

    public Condition(string name = "") 
    {
        Name = name;
    }

    public void AddOperation(IAStateCondition condition, OPERATION_HFSM previous)
    {
        conditions.Add(new(condition, previous));
    }
}


public class IAStateCondition
{
    private bool expetecd = true;

    public IAStateCondition(bool _expected = true)
    {
        expetecd = _expected;
    }

    protected virtual bool Test(IABrain brain) { return false; }

    public bool Try(IABrain brain)
    {
        return expetecd == Test(brain);
    }
}

public class True_HFSM : IAStateCondition
{
    public True_HFSM(bool _expected = true) : base(_expected)
    {
    }

    protected override bool Test(IABrain brain) { return true; }
}

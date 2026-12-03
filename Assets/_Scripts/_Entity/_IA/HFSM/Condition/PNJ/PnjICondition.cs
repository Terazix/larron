using System;
using UnityEngine;

public class PNJ_ArrivedCloseToTarget : IAStateCondition
{
    public PNJ_ArrivedCloseToTarget() : base(false)
    { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjBrain pnj)
            return pnj.MoveController.CanMove();

        return false;
    }
}

public class PNJ_ArrivedCloseToLarron : IAStateCondition
{
    float dst;

    public PNJ_ArrivedCloseToLarron(float value = 0.7f) : base(false)
    {
        dst = value;
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjBrain pnj)
            return pnj.MoveController.CanMove(dst);

        return false;
    }
}

public class PNJ_HaveRotate : IAStateCondition
{
    public PNJ_HaveRotate() : base()
    { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjBrain pnj)
            return pnj.MoveController.ValidateRotation;

        return false;
    }
}


public class PNJ_TargetIs<T> : IAStateCondition where T : IAState
{
    protected Type stateType;
    public PNJ_TargetIs(bool expected = true) : base(expected)
    {
        stateType = typeof(T);
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjBrain pnj)
        {
            //Debug.Log("Target is " + stateType);
            return pnj.MoveController.StateTarget == stateType;
        }

        return false;
    }
}


public class PNJ_TargetIsNot<T> : PNJ_TargetIs<T> where T : IAState
{
    public PNJ_TargetIsNot() : base(false)
    {
    }
}

public class PNJ_HaveNotTarget : IAStateCondition
{
    public PNJ_HaveNotTarget() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjBrain pnj)
            return pnj.MoveController.StateTarget == null;

        return false;
    }
}

public class PNJ_HaveLoosLarron : IAStateCondition
{
    public PNJ_HaveLoosLarron() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjSecurityBrain pnj)
            return pnj.HaveLooseLarron;

        return false;
    }
}

public class PNJ_CanCatchLarron : IAStateCondition
{
    public PNJ_CanCatchLarron() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjSecurityBrain pnj)
            return pnj.HaveLarron && pnj.Larron.IsCatch == false;

        return false;
    }
}

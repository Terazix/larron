using Unity.Cinemachine;
using UnityEngine;

public class PNJ_CanFall : IAStateCondition
{
    public PNJ_CanFall() : base()
    {

    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjInteractBrain pnj)
            return pnj.Fall;

        return false;
    }
}


public class PNJ_CanReturn : IAStateCondition
{
    public PNJ_CanReturn() : base()
    {

    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjInteractBrain pnj)
            return pnj.CanPassToPrevious;

        return false;
    }
}

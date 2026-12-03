using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;

public class PNJVente_HaveObject : IAStateCondition
{
    public PNJVente_HaveObject(bool expected = true) : base(expected)
    {

    }
    protected override bool Test(IABrain brain)
    {
        if (brain is PnjVenteBrain pnj)
            return pnj.HaveObject;

        return false;
    }
}

public class PNJVente_HaveNotObject : PNJVente_HaveObject
{
    public PNJVente_HaveNotObject() : base(false)
    {

    }
}

public class PNJVente_HaveOrder : IAStateCondition
{
    public PNJVente_HaveOrder(bool expected = true) : base(expected)
    {

    }
    protected override bool Test(IABrain brain)
    {
        if (brain is PnjVenteBrain pnj)
            return pnj.HaveOrder;

        return false;
    }
}

public class PNJVente_HaveNotOrder : PNJVente_HaveOrder
{
    public PNJVente_HaveNotOrder() : base(false)
    {

    }
}

public class PNJVente_HaveCompletedObserve : IAStateCondition
{
    public PNJVente_HaveCompletedObserve() : base()
    {

    }
    protected override bool Test(IABrain brain)
    {
        if (brain is PnjVenteBrain pnj)
            return pnj.HaveCompletedObserve;

        return false;
    }
}

public class PNJ_ShowLarron : IAStateCondition
{
    public PNJ_ShowLarron() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjVenteBrain pnj)
            return pnj.Look_SV_Controller.ShowLarron;

        return false;
    }
}

public class PNJ_CanPassToObserve : IAStateCondition
{
    public PNJ_CanPassToObserve() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is PnjVenteBrain forgeron)
            return forgeron.PassToObserve;


        return false;
    }
}


public class Marchand_LessElementOnStall : IAStateCondition
{
    public Marchand_LessElementOnStall() : base()
    {}

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain forgeron)
            return forgeron.HaveLessElement;

        return false;
    }
}

public class Marchand_HavePutElementOnStall : IAStateCondition
{
    public Marchand_HavePutElementOnStall() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
            return marchand.Stall.HaveRecupElement;

        return false;
    }
}


public class Marchand_HaveFoodForClient : IAStateCondition
{
    public Marchand_HaveFoodForClient(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
            return marchand.HaveFoodForClient();

        return false;
    }
}


public class Marchand_HaveNotFoodForClient : Marchand_HaveFoodForClient
{
    public Marchand_HaveNotFoodForClient() : base(false)
    {
    }
}


public class Marchand_HaveClientWaiting : IAStateCondition
{
    public Marchand_HaveClientWaiting(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
            return marchand.HaveClientWaiting();

        return false;
    }
}


public class Marchand_HaveNotClientWaiting : Marchand_HaveClientWaiting
{
    public Marchand_HaveNotClientWaiting() : base(false)
    {
    }
}


public class Marchand_HaveBag : IAStateCondition
{
    public Marchand_HaveBag(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
            return marchand.HaveBag;

        return false;
    }
}


public class Marchand_HaveNotBag : Marchand_HaveBag
{
    public Marchand_HaveNotBag() : base(false)
    {
    }
}


public class Marchand_HaveCompletedBag : IAStateCondition
{
    public Marchand_HaveCompletedBag(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
        {
            return marchand.Bag.HaveCompletedBag();
        }

        return false;
    }
}


public class Marchand_HaveNotCompletedBag : Marchand_HaveCompletedBag
{
    public Marchand_HaveNotCompletedBag() : base(false)
    {
    }
}


public class Marchand_CompletedClientOrder : IAStateCondition
{
    public Marchand_CompletedClientOrder() : base(true)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
        {
            return marchand.HaveOrder && marchand.Client.ValidateOrder;
        }

        return false;
    }
}

public class Marchand_HaveElementStealInStall : IAStateCondition
{
    public Marchand_HaveElementStealInStall() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
        {
            marchand.DetectStealElementOnStall();
            return marchand.ObjsSteal.Count > 0;
        }

        return false;
    }
}



public class Marchand_LarronHaveMissElement : IAStateCondition
{
    public Marchand_LarronHaveMissElement(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
        {
            if (marchand.Look_SV_Controller.ShowLarron == false) return false;

            if (marchand.Look_SV_Controller.Larron.HaveObj == false) return false;

            foreach (var toolSteal in marchand.ObjsSteal)
            {
                if (toolSteal.gameObject == marchand.Look_SV_Controller.Larron.HoldObj.gameObject)
                    return true;
            }
        }

        return false;
    }
}


public class Marchand_MissElementAlone : IAStateCondition
{
    public Marchand_MissElementAlone() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is MarchandBrain marchand)
        {
            if (marchand.Look_SV_Controller.ToolSteal == false) return false;

            foreach (var toolSteal in marchand.ObjsSteal)
            {
                if (marchand.Look_SV_Controller.ShowLarron == false) continue;

                if (toolSteal.gameObject == marchand.Look_SV_Controller.Larron.HoldObj.Self)
                    return false;
            }

            return true;
        }

        return false;
    }
}

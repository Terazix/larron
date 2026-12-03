using System;

public class Forgeron_HaveCompletedTool : IAStateCondition
{
    public Forgeron_HaveCompletedTool(bool expected = true) : base(expected)
    {}

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveCompletedTool;

        return false;
    }
}

public class Forgeron_HaveNotCompletedTool : Forgeron_HaveCompletedTool
{
    public Forgeron_HaveNotCompletedTool() : base(false)
    {}
}

public class Forgeron_LessToolOnStall : IAStateCondition
{
    public Forgeron_LessToolOnStall() : base()
    {}

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveLessTool;

        return false;
    }
}

public class Forgeron_ToolInState : IAStateCondition
{
    private ToolState _state;

    public Forgeron_ToolInState(ToolState state) : base()
    {
        _state = state;
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
        {
            bool haveTool = forgeron.Tool.HaveObj && forgeron.Tool.State == _state; 
            bool machineTool = forgeron.HaveToolInMachine()?.ToolState == _state; 

            return haveTool || machineTool;
        }

        return false;
    }
}


public class Forgeron_HaveToolInMachine : IAStateCondition
{

    public Forgeron_HaveToolInMachine() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveToolInMachine() != null;

        return false;
    }
}

public class Forgeron_HavePutElementOnStall: IAStateCondition
{
    public Forgeron_HavePutElementOnStall() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.Stall.HaveRecupElement;

        return false;
    }
}

public class Forgeron_HaveCompletedUseOfMachine: IAStateCondition
{
    public Forgeron_HaveCompletedUseOfMachine() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.MachineUse.HaveUseMachine;

        return false;
    }
}

public class Forgeron_ClientWaiting : IAStateCondition
{
    public Forgeron_ClientWaiting(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveClientInZone();

        return false;
    }
}

public class Forgeron_ClientNotWaiting : Forgeron_ClientWaiting
{
    public Forgeron_ClientNotWaiting() : base(false)
    {
    }
}

public class Forgeron_HaveToolForClient : IAStateCondition
{
    public Forgeron_HaveToolForClient() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveToolForClient();

        return false;
    }
}

public class Forgeron_ToolForClientInStall : IAStateCondition
{
    public Forgeron_ToolForClientInStall(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveToolForClientInStall();

        return false;
    }
}

public class Forgeron_ToolForClientNotInStall : Forgeron_ToolForClientInStall
{
    public Forgeron_ToolForClientNotInStall() : base(false)
    {
    }
}

public class Forgeron_CompletedOrder : IAStateCondition
{
    public Forgeron_CompletedOrder(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
            return forgeron.HaveOrder && forgeron.Client.ValidateOrder;

        return false;
    }
}

public class Forgeron_NotCompletedOrder : Forgeron_CompletedOrder
{
    public Forgeron_NotCompletedOrder() : base()
    {
    }
}

public class Forgeron_HaveElementStealInStall : IAStateCondition
{
    public Forgeron_HaveElementStealInStall() : base()
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
        {
            forgeron.DetectStealElementOnStall();
            return forgeron.ToolsSteal.Count > 0;
        }

        return false;
    }
}

public class Forgeron_LarronHaveMissElement : IAStateCondition
{
    public Forgeron_LarronHaveMissElement() : base(true)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is ForgeronBrain forgeron)
        {
            if(forgeron.Look_SV_Controller.ShowLarron == false) 
                return false;

            if (forgeron.Look_SV_Controller.Larron.HaveObj == false) 
                return false;

            foreach (var toolSteal in forgeron.ToolsSteal)
            {
                if(toolSteal.gameObject == forgeron.Look_SV_Controller.Larron.HoldObj.Self)
                    return true;
            }
        }

        return false;
    }

    public class Forgeron_MissElementAlone : IAStateCondition
    {
        public Forgeron_MissElementAlone() : base()
        {
        }

        protected override bool Test(IABrain brain)
        {
            if (brain is ForgeronBrain forgeron)
            {
                if (forgeron.Look_SV_Controller.ToolSteal == false) return false;

                foreach (var toolSteal in forgeron.ToolsSteal)
                {
                    if (forgeron.Look_SV_Controller.ShowLarron == false) continue;
                    if (forgeron.Look_SV_Controller.Larron.HaveObj == false) continue;

                    if (toolSteal.gameObject == forgeron.Look_SV_Controller.Larron.HoldObj.Self)
                        return false;
                }

                return true;
            }

            return false;
        }
    }
}

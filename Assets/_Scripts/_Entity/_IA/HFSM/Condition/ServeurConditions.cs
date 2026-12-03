public enum ServeurTargetType
{
    None,
    Client,
    IdlePosition
}


public class HasClientWaitingCondition : IAStateCondition
{
    public HasClientWaitingCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ServeurBrain serveur)
        {
            Taverne taverne = serveur.GetTaverne();
            if (taverne == null) return serveur.HasMoreClientsToServe();
            return taverne.HasClientWaiting() || serveur.HasMoreClientsToServe();
        }
        return false;
    }
}

public class ArrivedAtDestinationServeurCondition : IAStateCondition
{
    public ArrivedAtDestinationServeurCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ServeurBrain serveur)
            return serveur.GetHasArrived();

        return false;
    }
}

public class TargetIsClientCondition : IAStateCondition
{
    public TargetIsClientCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ServeurBrain serveur)
            return serveur.GetCurrentTarget() == ServeurTargetType.Client;

        return false;
    }
}

public class TargetIsIdlePositionCondition : IAStateCondition
{
    public TargetIsIdlePositionCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ServeurBrain serveur)
            return serveur.GetCurrentTarget() == ServeurTargetType.IdlePosition;

        return false;
    }
}

public class ActionCompletedServeurCondition : IAStateCondition
{
    public ActionCompletedServeurCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ServeurBrain serveur)
            return serveur.GetIsActionCompleted();

        return false;
    }
}

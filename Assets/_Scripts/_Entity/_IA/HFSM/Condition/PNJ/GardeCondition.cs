public class Garde_HasDetectedLarron : IAStateCondition
{
    public Garde_HasDetectedLarron(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is GardeBrain garde)
            return garde.HasDetectedLarron;

        return false;
    }
}

public class Garde_ArrivedToPatrolTarget : IAStateCondition
{
    public Garde_ArrivedToPatrolTarget(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is GardeBrain garde)
            return garde.HasArrivedToPatrolTarget();

        return false;
    }
}

public class Garde_LookAroundDone : IAStateCondition
{
    public Garde_LookAroundDone(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is GardeBrain garde)
            return garde.IsLookAroundDone();

        return false;
    }
}

public class Garde_InCatchRange : IAStateCondition
{
    public Garde_InCatchRange(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is GardeBrain garde)
            return garde.IsLarronInCatchRange();

        return false;
    }
}

public class Garde_HasCaughtLarron : IAStateCondition
{
    public Garde_HasCaughtLarron(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is GardeBrain garde)
            return garde.HasCaughtLarron;

        return false;
    }
}

public class GardeWait_CanPassToChase : IAStateCondition
{
    public GardeWait_CanPassToChase(bool expected = true) : base(expected)
    {
    }

    protected override bool Test(IABrain brain)
    {
        if (brain is GardeWaitBrain garde)
            return garde.CanChase;

        return false;
    }
}




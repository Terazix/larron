public class AlwaysFalse : IAStateCondition
{
    public AlwaysFalse() : base(true) { }
    protected override bool Test(IABrain brain) { return false; }
}

public class WantTalk : IAStateCondition
{
    public WantTalk(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b)
            return b.WantToTalk && !b.HasTalked;
        return false;
    }
}

public class WantBuy : IAStateCondition
{
    public WantBuy(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b)
            return !b.WantToTalk && b.WantToBuy && !b.HasBought;
        return false;
    }
}

public class ShouldIdle : IAStateCondition
{
    public ShouldIdle(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b)
            return !b.WantToTalk && !b.WantToBuy;
        return false;
    }
}

public class ArrivedTalkZone : IAStateCondition
{
    public ArrivedTalkZone(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b)
            return b.HasTalkTarget() && b.ArrivedTo(b.TalkZoneDiego);
        return false;
    }
}

public class CanTalkNow : IAStateCondition
{
    public CanTalkNow(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b)
            return b.CanStartTalkNow();
        return false;
    }
}

public class ArrivedSeller : IAStateCondition
{
    public ArrivedSeller(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b)
            return b.CanStartBuyAction();
        return false;
    }
}

public class HaveTalked : IAStateCondition
{
    public HaveTalked(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b) return b.HasTalked;
        return false;
    }
}

public class HaveBought : IAStateCondition
{
    public HaveBought(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is CivilBrain b) return b.HasBought;
        return false;
    }
}

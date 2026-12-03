
public class WantToEatCondition : IAStateCondition
{
    public WantToEatCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is MangeurBrain mangeur)
            return mangeur.GetFoodEmpty() == false;

        return false;
    }
}

public class FoodEmptyCondition : IAStateCondition
{
    public FoodEmptyCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is MangeurBrain mangeur)
            return mangeur.GetFoodEmpty();

        return false;
    }
}

public class HasBeenServedCondition : IAStateCondition
{
    public HasBeenServedCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is MangeurBrain mangeur)
            return mangeur.GetHasBeenServed();

        return false;
    }
}

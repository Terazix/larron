using UnityEngine;

public class Chicken_IsCarried : IAStateCondition
{
    public Chicken_IsCarried(bool expected = true) : base(expected)
    { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ChickenBrain chicken)
            return chicken.GetIsCarried();

        return false;
    }
}

public class Chicken_IsReleased : IAStateCondition
{
    public Chicken_IsReleased(bool expected = true) : base(expected)
    { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ChickenBrain chicken)
            return chicken.GetIsReleased();

        return false;
    }
}

public class Chicken_IsOnGround : IAStateCondition
{
    public Chicken_IsOnGround(bool expected = true) : base(expected)
    { }

    protected override bool Test(IABrain brain)
    {
        if (brain is ChickenBrain chicken)
            return chicken.GetIsOnGround();

        return false;
    }
}

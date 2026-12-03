public enum PaysanTargetType
{
    None,
    Plantation,
    PickupTool,
    Reserve,
    Water,
    Plant,
    Harvest
}

// ============================
// CONDITIONS MODE WORK
// ============================

public class HasPlantationCondition : IAStateCondition
{
    public HasPlantationCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentPlantation() != null;

        return false;
    }
}

public class HasCorrectToolCondition : IAStateCondition
{
    public HasCorrectToolCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
        {
            if (paysan.GetCurrentPlantation() == null) return false;

            ToolType required = paysan.GetCurrentPlantation().GetRequiredTool();
            return paysan.GetCurrentTool() == required;
        }

        return false;
    }
}

public class ArrivedAtDestinationCondition : IAStateCondition
{
    public ArrivedAtDestinationCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetHasArrived();

        return false;
    }
}

public class TargetIsPickupToolCondition : IAStateCondition
{
    public TargetIsPickupToolCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTarget() == PaysanTargetType.PickupTool;

        return false;
    }
}

public class TargetIsReserveCondition : IAStateCondition
{
    public TargetIsReserveCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTarget() == PaysanTargetType.Reserve;

        return false;
    }
}

// ============================
// CONDITIONS MODE FIELD
// ============================

public class HasWateringCanCondition : IAStateCondition
{
    public HasWateringCanCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTool() == ToolType.WateringCan;

        return false;
    }
}

public class HasRakeCondition : IAStateCondition
{
    public HasRakeCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTool() == ToolType.Rake;

        return false;
    }
}

public class PlantationIsToPlantCondition : IAStateCondition
{
    public PlantationIsToPlantCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
        {
            if (paysan.GetCurrentPlantation() == null) return false;
            return paysan.GetCurrentPlantation().GetCurrentState() == PlantationState.Empty;
        }

        return false;
    }
}

public class PlantationIsToWaterCondition : IAStateCondition
{
    public PlantationIsToWaterCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
        {
            if (paysan.GetCurrentPlantation() == null) return false;
            return paysan.GetCurrentPlantation().GetCurrentState() == PlantationState.Planted;
        }

        return false;
    }
}

public class PlantationIsToHarvestCondition : IAStateCondition
{
    public PlantationIsToHarvestCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
        {
            if (paysan.GetCurrentPlantation() == null) return false;
            return paysan.GetCurrentPlantation().GetCurrentState() == PlantationState.Ready;
        }

        return false;
    }
}

public class TargetIsWaterCondition : IAStateCondition
{
    public TargetIsWaterCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTarget() == PaysanTargetType.Water;

        return false;
    }
}

public class TargetIsPlantCondition : IAStateCondition
{
    public TargetIsPlantCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTarget() == PaysanTargetType.Plant;

        return false;
    }
}

public class TargetIsHarvestCondition : IAStateCondition
{
    public TargetIsHarvestCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetCurrentTarget() == PaysanTargetType.Harvest;

        return false;
    }
}

public class ActionCompletedCondition : IAStateCondition
{
    public ActionCompletedCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsActionCompleted();

        return false;
    }
}

// ============================
// CONDITIONS MODE SECURITY
// ============================

public class LarronDetectedCondition : IAStateCondition
{
    public LarronDetectedCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsLarronDetected();

        return false;
    }
}

public class FieldRansackedCondition : IAStateCondition
{
    public FieldRansackedCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsFieldRansacked();

        return false;
    }
}

public class ArrivedNearLarronCondition : IAStateCondition
{
    public ArrivedNearLarronCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsNearLarron();

        return false;
    }
}

public class CatchCompletedCondition : IAStateCondition
{
    public CatchCompletedCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsCatchCompleted();

        return false;
    }
}

public class ChaseTimedOutCondition : IAStateCondition
{
    public ChaseTimedOutCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsChaseTimedOut();

        return false;
    }
}

public class PatrolCompletedCondition : IAStateCondition
{
    public PatrolCompletedCondition(bool expected = true) : base(expected) { }

    protected override bool Test(IABrain brain)
    {
        if (brain is PaysanBrain paysan)
            return paysan.GetIsPatrolCompleted();

        return false;
    }
}


using System;

[Flags]
public enum FusionCapability
{
    None = 0,
    Sharp = 1,
    ContainsWater = 2
}

public enum FusionObjectId
{
    None = 0,
    Egg = 1,
    Wheat = 2,
    Potato = 3,
    Flour = 4,
    Hammer
}

public enum FusionMatchType
{
    ObjectId = 0,
    Capability = 1
}
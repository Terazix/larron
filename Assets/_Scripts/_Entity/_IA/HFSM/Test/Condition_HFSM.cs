using UnityEngine;

public class AEgualB_HFSM : IAStateCondition
{
    public AEgualB_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.a == brainTest.b;
        }

        return result;
    }
}

public class BEgualC_HFSM : IAStateCondition
{
    public BEgualC_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.b == brainTest.c;
        }

        return result;
    }
}

public class AEgualD_HFSM : IAStateCondition
{
    public AEgualD_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.a == brainTest.d;
        }

        return result;
    }
}

public class AEgualC_HFSM : IAStateCondition
{
    public AEgualC_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.a == brainTest.c;
        }

        return result;
    }
}

public class EEgualA_HFSM : IAStateCondition
{
    public EEgualA_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.e == brainTest.a;
        }

        return result;
    }
}

public class EEgualB_HFSM : IAStateCondition
{
    public EEgualB_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.e == brainTest.b;
        }

        return result;
    }
}

public class EEgualD_HFSM : IAStateCondition
{
    public EEgualD_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.e == brainTest.d;
        }

        return result;
    }
}

public class CEgualD_HFSM : IAStateCondition
{
    public CEgualD_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.c == brainTest.d;
        }

        return result;
    }
}

public class FEgualG_HFSM : IAStateCondition
{
    public FEgualG_HFSM(bool expected = true) : base(expected) { 
    }

    protected override bool Test(IABrain brain)
    {
        bool result = false;

        if (brain is IABrainTest_HFSM brainTest) 
        {
            result = brainTest.f == brainTest.g;
        }

        return result;
    }
}

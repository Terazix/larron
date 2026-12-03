using UnityEngine;

public class State1_HFSM : IAState
{
    public State1_HFSM(IABrain brain) : base(brain)
    {

    }

    public override void Exit()
    {

    }

    public override void Start()
    {
        Debug.Log("Start " +  this);
    }

    public override void Update()
    {

    }
}

public class State2_HFSM : IAState
{
    public State2_HFSM(IABrain brain) : base(brain)
    {

    }

    public override void Exit()
    {

    }

    public override void Start()
    {
        Debug.Log("Start " +  this);
    }

    public override void Update()
    {

    }
}

public class State3_HFSM : IAState
{
    public State3_HFSM(IABrain brain) : base(brain)
    {

    }

    public override void Exit()
    {

    }

    public override void Start()
    {
        Debug.Log("Start " +  this);
    }

    public override void Update()
    {

    }
}

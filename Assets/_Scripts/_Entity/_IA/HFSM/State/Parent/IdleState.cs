using UnityEngine;

public class IdleState : IAState
{


    public IdleState(IABrain brain) : base(brain)
    {

    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}

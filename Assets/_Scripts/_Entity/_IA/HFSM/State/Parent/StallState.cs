using UnityEngine;

public class StallState : IAState
{
    public StallState(IABrain brain) : base(brain)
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

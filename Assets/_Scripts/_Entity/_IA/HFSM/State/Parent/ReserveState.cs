using UnityEngine;

public class ReserveState : IAState
{
    public ReserveState(IABrain brain) : base(brain)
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

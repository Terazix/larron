using UnityEngine;

public class GardeWaitChaseState : ChaseState
{
    GardeWaitBrain _garde;

    public GardeWaitChaseState(GardeWaitBrain brain) : base(brain)
    {
        _garde = brain;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        if (_garde.ShowLarron)
        {
            Debug.Log("SetDestination ");
            _garde.MoveController.SetDestination(_garde.LarronPosition);
        }
        base.Start();
    }

    public override void Update()
    {
        if (_garde.ShowLarron)
        {
            _garde.MoveController.SetDestination(_garde.LarronPosition);
        }

        base.Update();
    }
}

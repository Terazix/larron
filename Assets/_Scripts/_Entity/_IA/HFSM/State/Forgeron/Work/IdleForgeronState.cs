using UnityEngine;

public class IdleForgeronState : IdleState
{
    private ForgeronBrain _forgeron;

    private TimeSystem _timer = new();

    public IdleForgeronState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);

        _timer.StartTimer(2f);
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
        {
            if (_forgeron.ToolsSteal.Count  <= 0 && _forgeron.Stall.HaveFullStall == false)
            {
                _forgeron.DetectEmptyElementOnStall();
                _timer.ResetTimer();
            }
        }
    }

    public override void Exit()
    {
        Debug.Log("Exit " + GetType().Name);
    }
}

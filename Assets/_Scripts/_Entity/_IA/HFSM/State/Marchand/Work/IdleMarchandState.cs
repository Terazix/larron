using UnityEngine;

public class IdleMarchandState : IdleState
{
    private MarchandBrain _marchand;

    private TimeSystem _timer = new();

    public IdleMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
    }

    public override void Start()
    {
        _timer.StartTimer(2f);
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
        {
            if (_marchand.ObjsSteal.Count <= 0 && _marchand.Stall.HaveFullStall == false)
            {
                _marchand.DetectEmptyElementOnStall();
                _timer.ResetTimer();
            }
        }
    }

    public override void Exit()
    {
    }
}

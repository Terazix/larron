public class CivilIdleState : IAState
{
    private CivilBrain B => (CivilBrain)brain;

    public CivilIdleState(IABrain brain) : base(brain) { }

    public override void Start()
    {
        B.StopMoving();
        B.ResumeWanderNow();
    }

    public override void Update()
    { 
        B.TickWander();
    }

    public override void Exit() { }
}

public class CivilMoveToTalkState : MoveToState
{
    private CivilBrain B => (CivilBrain)brain;

    public CivilMoveToTalkState(CivilBrain brain) : base(brain) { }

    public override void Start() 
    {
        base.Start();
    }

    public override void Update()
    {
        if (!B.HasTalkTarget())
            return;

        if (B.IsAtTalkZone())
        {
            B.StopMoving();
            return;
        }

        B.MoveTo(B.TalkZoneDiego);
    }

    public override void Exit() 
    {
        base.Exit();
    }
}

public class CivilTalkState : IAState
{
    private CivilBrain B => (CivilBrain)brain;
    private bool _completed;

    public CivilTalkState(IABrain brain) : base(brain) { }

    public override void Start()
    {
        _completed = false;
        B.StopMoving();
        //B.StartActionTimer(B.TalkDuration);

        B.AnimatorControler.ClearEvent();

        B.AnimatorControler.AddEvent(() =>
        {
            B.CompleteTalk();
        });

        B.AnimatorControler.ActiveParameters("BlaBla");

        B.Mimique?.TriggerMimique(MimiqueType.Happy);
    }

    public override void Update()
    {
        //if (_completed) return;

        //if (B.IsActionDone())
        //{
        //    B.CompleteTalk();
        //    _completed = true;
        //}
    }

    public override void Exit()
    {
    }
}

public class CivilMoveToBuyState : MoveToState
{
    private CivilBrain B => (CivilBrain)brain;

    public CivilMoveToBuyState(CivilBrain brain) : base(brain) { }

    public override void Start() 
    {
        base.Start();
    }

    public override void Update()
    {
        if (B.HasBuyQueueTarget())
            B.StopMoving();
    }

    public override void Exit() 
    {
        //base.Exit();
    }
}

public class CivilBuyState : IAState
{
    private CivilBrain B => (CivilBrain)brain;
    private bool _completed;

    public CivilBuyState(IABrain brain) : base(brain) { }

    public override void Start()
    {
        _completed = false;
        B.StopMoving();
        B.StartActionTimer(B.BuyDuration);
    }

    public override void Update()
    {
        if (_completed) return;

        //if (/*B.IsActionDone()*/ B.ValidateOrder)
        //{
        //    B.CompleteBuy();
        //    _completed = true;
        //}
    }

    public override void Exit() { }
}


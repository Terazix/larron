using UnityEngine;

public class MoveToGardeState : MoveToState
{
    private GardeBrain B => (GardeBrain)brain;

    public MoveToGardeState(GardeBrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        B.SetNextPatrolDestination();

        base.Start();
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        base.Exit();
    }
}

public class LookAroundGardeState : IAState
{
    private GardeBrain B => (GardeBrain)brain;

    public LookAroundGardeState(IABrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        B.StartLookAround();

        B.Mimique?.TriggerMimique(MimiqueType.Confused);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}

public class ChaseGardeState : ChaseState
{
    private GardeBrain B => (GardeBrain)brain;

    public ChaseGardeState(GardeBrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        B.SetHasCaughtLarron(false);

        base.Start();
        B.Mimique?.TriggerMimique(MimiqueType.Angry);
    }

    public override void Update()
    {
        base.Update();

        B.UpdateChase();

        if(B.Mimique.Display.IsPlayingMimique == false)
        {
            B.Mimique?.TriggerMimique(MimiqueType.Angry);
        }
    }

    public override void Exit()
    {
        base.Exit();
    }
}

public class CatchGardeState : CatchState
{
    private GardeBrain B => (GardeBrain)brain;
    private float _actionTimer;
    private const float ActionDuration = 1f;
    private bool _actionDone;

    public CatchGardeState(GardeBrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        _actionTimer = 0f;
        _actionDone = false;
        B.SetHasCaughtLarron(false);
        B.StopGuardMovement();

        base.Start();

        StartCatchPrison<ChaseGardeState>(
        () =>
        {
            SceneManager.Instance.LoadByName("Jail");
        });

        _pnj.CatchLarron();
        B.Mimique?.TriggerMimique(MimiqueType.Angry);
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        B.SetHasCaughtLarron(false);
        B.ClearLarron();
    }
}


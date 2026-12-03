using UnityEngine;

public class MoveToForgeronVenteState : MoveToState
{
    private ForgeronBrain _forgeron;

    public MoveToForgeronVenteState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);

        _forgeron.MoveController.SetDestination(_forgeron.IdlePosition);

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

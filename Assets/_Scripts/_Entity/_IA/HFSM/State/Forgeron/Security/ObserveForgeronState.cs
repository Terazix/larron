using System;
using UnityEngine;

public class ObserveForgeronState : ObserveState
{
    private ForgeronBrain _forgeron;
    public ObserveForgeronState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        UpdateState(
            () =>
            {
                _forgeron.ClearFirstStealObj();
            }
        );

        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }
}

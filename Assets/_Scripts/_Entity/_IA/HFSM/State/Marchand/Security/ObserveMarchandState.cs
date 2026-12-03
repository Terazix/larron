using System;
using UnityEngine;

public class ObserveMarchandState : ObserveState
{
    private MarchandBrain _marchand;
    public ObserveMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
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
                _marchand.ClearFirstStealObj();
            }
        );

        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }
}

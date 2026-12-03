using UnityEngine;

public class WaterState : MachineState
{
    public WaterState(ForgeronBrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        base.Start();
    }

    public override void Update()
    {
        UpdateMachineState(() =>
        {
            _forgeron.AnimatorControler.AddEvent(() =>
            {
                _forgeron.TakeToolOfMachine(_machine);
                _forgeron.Tool.CompletTool();
                _forgeron.MachineUse.SetMachineIsUse(false);
            });

            _forgeron.AnimatorControler.ActiveParameters("Take");
        });
    }
    public override void Exit()
    {
        base.Exit();
    }
}

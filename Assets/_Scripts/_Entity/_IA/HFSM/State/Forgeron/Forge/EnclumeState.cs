using UnityEngine;

public class EnclumeState : MachineState
{
    private Enclume _enclume;

    public EnclumeState(ForgeronBrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        if (_forgeron.MachineUse is Enclume enclume)
            _enclume = enclume;


        StartMachineState(
        actionMachineNotHaveTool: () =>
        {
            _machine.TakeTool(_forgeron.Tool);

            _forgeron.ForgeronAnimatorControler.ClearEvent();

            _forgeron.ForgeronAnimatorControler.AddEvent(() => { _enclume.UseStep(_forgeron); });

            _forgeron.ActiveForgeronAnimator();
        },
        actionMachineHaveTool: () =>
        {
            _enclume.UseStep(_forgeron);
        });
    }

    public override void Update()
    {
        base.Update();
    }
    public override void Exit()
    {
        base.Exit();

        _enclume.ResetStep();
    }
}

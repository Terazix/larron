using UnityEngine;

public class GardeWaitCatchState : CatchState
{
    public GardeWaitCatchState(PnjSecurityBrain brain) : base(brain)
    {
    }
    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        base.Start();

        StartCatchPrison<GardeWaitChaseState>(
        () =>
        {
            SceneManager.Instance.LoadByName("Jail");
        });

        _pnj.CatchLarron();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
    }
}

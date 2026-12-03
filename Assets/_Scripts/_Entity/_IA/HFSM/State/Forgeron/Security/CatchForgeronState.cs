using UnityEngine;

public class CatchForgeronState : CatchState
{
    private ForgeronBrain _forgeron;

    public CatchForgeronState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        base.Start();

        StartCatchCage<ChaseVenteState>(() =>
        {
            _pnj.LarronNotCatch();
        },

        escape: () =>
        {
            _pnj.LarronNotCatch();
        },

        () =>
        {
            _pnj.Cage.ActiveCage();
        });

        GameObject obj = _forgeron.Look_SV_Controller.Larron.HoldObj.gameObject;

        Tool tool = obj.GetComponent<Tool>();

        _forgeron.RecupStealObj(tool, true);

        _pnj.CatchLarron();
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        _pnj.MoveController.SetTarget();

        base.Exit();
    }

}

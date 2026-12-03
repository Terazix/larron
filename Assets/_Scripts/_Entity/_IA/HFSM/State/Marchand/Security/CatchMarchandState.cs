using UnityEngine;

public class CatchMarchandState : CatchState
{
    private MarchandBrain _marchand;

    public CatchMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        base.Start();

        StartCatchCage<ChaseVenteState>(() =>
        {
        },

        escape: () =>
        {
            _pnj.LarronNotCatch();
        },

        () =>
        {
            _pnj.Cage.ActiveCage();
        });

        GameObject obj = _marchand.Look_SV_Controller.Larron.HoldObj.gameObject;

        Info_Obj_Stall tool = obj.GetComponent<Info_Obj_Stall>();

        _marchand.RecupStealObj(tool, true);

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

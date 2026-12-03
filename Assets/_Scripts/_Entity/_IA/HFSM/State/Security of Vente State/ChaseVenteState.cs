using UnityEngine;

public class ChaseVenteState : ChaseState
{
    private PnjVenteBrain _pnj;

    public ChaseVenteState(PnjVenteBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        base.Start();
    }

    public override void Update()
    {
        if (_pnj.Look_SV_Controller.ShowLarron)
            _pnj.Move_SV_Controller.SetDestination<CatchForgeronState>(_pnj.Look_SV_Controller.Larron.LarronTransform.position);

        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }
}

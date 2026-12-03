using UnityEngine;

public class CivilChaseState : ChaseState
{
    private CivilBrain _pnj;

    private TimeSystem _timeSystem = new();

    public CivilChaseState(CivilBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        base.Start();
        _timeSystem.RestartTimer(10f);
        _pnj.SetCanPassToPrevious(false);
    }

    public override void Update()
    {
        if (_timeSystem.HaveCompletedTimer())
        {
            _pnj.SetCanPassToPrevious(true);
        }

        _pnj.MoveController.SetDestination(_pnj.Larron.transform.position);

        base.Update();
    }

    public override void Exit()
    {
        _pnj.AnimatorControler.ActiveParameters("Idle");

        base.Exit();
    }
}

using System;
using UnityEngine;

public class ObserveState : IAState
{
    private PnjVenteBrain _pnj;
    private MoveSecurityVenteController _moveController;

    private TimeSystem _timer = new();

    public ObserveState(PnjVenteBrain brain) : base(brain)
    {
        _pnj = brain;

        _moveController = _pnj.Move_SV_Controller;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);
        _timer.RestartTimer(2);

        brain.Mimique.TriggerMimique(MimiqueType.Confused);
    }

    public override void Update()
    {
        if(brain.Mimique.Display.IsPlayingMimique == false)
        {
            brain.Mimique.TriggerMimique(MimiqueType.Confused);
        }
    }

    public override void Exit()
    {
        if (_pnj.HaveCompletedObserve)
        {
            _pnj.SetHaveCompletedObserve(false);
            _moveController.Clear();
        }
    }

    protected void UpdateState(Action tryallObservePoint = null)
    {
        if (_timer.HaveCompletedTimer())
        {
            _timer.ClearTimer();

            if (_moveController.TryAll)
            {
                tryallObservePoint?.Invoke();

                _pnj.SetHaveCompletedObserve(true);

                return;
            }

            _moveController.MoveTo(true);
            _moveController.SetTarget<ObserveState>();

            _pnj.SetPassToObserve(true);
        }
    }
}

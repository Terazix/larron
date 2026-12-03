using System;
using UnityEngine;

public class InteractClientState : IAState
{
    private PnjVenteBrain _pnj;
    private CivilBrain _client;

    public InteractClientState(PnjVenteBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        _pnj.Mimique.TriggerMimique(MimiqueType.Happy);
    }

    public override void Update()
    {
        if (_pnj.Mimique.Display.IsPlayingMimique == false)
        {
            _pnj.Mimique.TriggerMimique(MimiqueType.Happy);
        }
    }
    public override void Exit()
    {
    }

    protected void StartState(Func<bool> putCondition, Action take = null, Action put = null)
    {
        _pnj.AnimatorControler.ClearEvent();

        if (_pnj.HaveOrder && putCondition.Invoke())
        {
            _pnj.AnimatorControler.AddEvent(() =>
            {
                put?.Invoke();
            });

            _pnj.AnimatorControler.ActiveParameters("Put");
        }
        else if (_client == null)
        {
            _pnj.AnimatorControler.AddEvent(() =>
            {
                take?.Invoke();
            });

            _pnj.AnimatorControler.ActiveParameters("Take");
        }
    }
}

using System;
using UnityEngine;

public class CatchState : IAState
{
    protected PnjSecurityBrain _pnj;

    protected TimeSystem _timer = new();

    private Type _type;

    public CatchState(PnjSecurityBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        _pnj.StopSpeed();
        _pnj.AnimatorControler.ActiveParameters("Idle");

        _timer.InitTimer(1f);

        _pnj.Mimique?.TriggerMimique(MimiqueType.Angry);
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
        {
            _pnj.CurrentMode.ChangeStateTo(_type);
        }
        else if (_pnj.Mimique.Display.IsPlayingMimique == false)
        {
            _pnj.Mimique?.TriggerMimique(MimiqueType.Angry);
        }
    }

    public override void Exit()
    {

    }

    protected void StartCatchCage<T>(Action putLarronInCage = null, Action escape = null, Action _catch = null)
    {
        _pnj.Cage.OnExitCage.AddListener(() =>
        {
            if (_pnj is PaysanBrain == false)
            {
                _pnj.LarronNotCatch();
            }
        });

        _pnj.Cage.OnCage.AddListener(() => // Larron pos in cage
        {
            putLarronInCage?.Invoke();
            _pnj.LarronStopIntaract();
            _pnj.AnimatorControler.ActiveParameters("IsCatching", false);

            if(_pnj is PaysanBrain)
            {
                _pnj.LarronNotCatch();
            }
        });


        _pnj.Cage.OnEscape.AddListener(() => // Larron escape pnj
        {
            escape?.Invoke();
            _timer.StartTimer();
            _pnj.AnimatorControler.ActiveParameters("IsCatching", false);
            _pnj.AnimatorControler.ActiveParameters("Idle");
        }
        );

        _type = typeof(T);

        _pnj.AnimatorControler.ClearEvent();

        _pnj.AnimatorControler.AddEvent(() =>
        {
            _catch?.Invoke();
        });

        _pnj.AnimatorControler.ActiveParameters("IsCatching", true);
        _pnj.AnimatorControler.ActiveParameters("Catch");
    }

    protected void StartCatchPrison<T>(Action _catch = null, Action escape = null)
    {
        _pnj.Cage.OnEscape.AddListener(() => // Larron escape pnj
        {
            _timer.StartTimer();
            _pnj.AnimatorControler.ActiveParameters("IsCatching", false);
            _pnj.AnimatorControler.ActiveParameters("Idle");
            escape?.Invoke();
        }
        );

        _type = typeof(T);

        _pnj.AnimatorControler.ClearEvent();

        _pnj.AnimatorControler.AddEvent(() =>
        {
            _catch?.Invoke();

            _pnj.AnimatorControler.ActiveParameters("IsCatching", false);
        });

        _pnj.AnimatorControler.ActiveParameters("IsCatching", true);
        _pnj.AnimatorControler.ActiveParameters("Catch");
    }
}

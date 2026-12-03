using System;
using UnityEngine;

public class ContainerState : IAState
{
    PnjVenteBrain _pnj;

    public ContainerState(PnjVenteBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }

    protected void StartState(string animTake, string animPut, Action take = null, Action put = null)
    {
        _pnj.AnimatorControler.ClearEvent();

        if (_pnj.HaveObject == false)
        {
            _pnj.AnimatorControler.AddEvent(() =>
            {
                take?.Invoke();
            });

            _pnj.AnimatorControler.ActiveParameters(animTake);
        }
        else
        {
            _pnj.AnimatorControler.AddEvent(() =>
            {
                put?.Invoke();
            });

            _pnj.AnimatorControler.ActiveParameters(animPut);
        }
    }
}

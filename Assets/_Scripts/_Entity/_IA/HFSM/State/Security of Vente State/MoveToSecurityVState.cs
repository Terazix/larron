using System;
using UnityEngine;

public class MoveToSecurityVState : MoveToState 
{
    protected PnjVenteBrain _pnj;
    private MoveSecurityVenteController _moveController;

    private PNJ_TargetIs<ObserveState> targetIsObserveState = new();

    private bool targetObj = false;
    private bool startAnimObj = false;
    
    public MoveToSecurityVState(PnjVenteBrain brain) : base(brain)
    {
        _pnj = brain;

        _moveController = _pnj.Move_SV_Controller;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);

        if (targetIsObserveState.Try(_pnj))
            _moveController.MoveTo();
        else
        {
            _pnj.AnimatorControler.ActiveParameters("Idle");
            targetObj = true;
        }

        base.Start();
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        base.Exit(); 
        targetObj = false;
        _pnj.SetPassToObserve(false);
        _moveController.SetTarget();
    }

    protected void UpdateState(Action recupObj = null)
    {
        if (targetObj && _pnj.Look_SV_Controller.ShowToolSteal)
            _moveController.SetDestination(_pnj.Look_SV_Controller.ToolSteal.transform.position);

        if (_moveController.CanMove() == false)
        {
            if (targetIsObserveState.Try(_pnj))
            {
                _pnj.SetPassToObserve(true);
            }
            else
            {
                if (startAnimObj == false)
                {

                    _pnj.AnimatorControler.ClearEvent();

                    _pnj.AnimatorControler.AddEvent(() =>
                    {
                        recupObj?.Invoke();
                    });

                    _pnj.AnimatorControler.ActiveParameters("RécupérerObjGround");
                    startAnimObj = true;
                }
            }
        }
    }
}

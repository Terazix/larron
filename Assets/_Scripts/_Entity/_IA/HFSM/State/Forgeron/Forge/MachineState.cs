using System;
using Unity.VisualScripting;
using UnityEngine;

public class MachineState : IAState
{
    protected ForgeronBrain _forgeron;

    protected Machine _machine;

    private bool _pass = false;

    public MachineState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        StartMachineState(() =>
        {
            _machine.TakeTool(_forgeron.Tool);
            _machine.ActiveMachine();
        });
    }

    public override void Update()
    {
        UpdateMachineState(() =>
        {
            _forgeron.AnimatorControler.AddEvent(() =>
            {
                _forgeron.TakeToolOfMachine(_machine);
                _forgeron.Tool.ChangeToolState();
            });


            _forgeron.AnimatorControler.ActiveParameters("Take");
        });


    }

    public override void Exit()
    {
        _pass = false;

        _forgeron.AnimatorControler.ClearEvent();
    }

    protected void StartMachineState(Action actionMachineNotHaveTool = null, Action actionMachineHaveTool = null)
    {
        _machine = _forgeron.MachineUse;

        if (_machine == null)
        {
            _machine = _forgeron.GetNextMachineToUse();
            _forgeron.SetMachineUse(_machine);
        }

        _forgeron.AnimatorControler.ClearEvent();

        if (_machine.HaveTool == false)
        {
            _forgeron.AnimatorControler.AddEvent(() =>
            {
                actionMachineNotHaveTool?.Invoke();
            });

            _forgeron.AnimatorControler.ActiveParameters("Put");
        }
        else // Use for recucp Tool
        {
            _forgeron.AnimatorControler.AddEvent(() =>
            {
                actionMachineHaveTool?.Invoke();
            });

            if (_machine.HaveUseMachine == false)
            {
                _forgeron.ActiveForgeronAnimator(); // spe for enclume
            }
        }
    }

    protected void UpdateMachineState(Action action = null)
    {
        if (_machine.HaveUseMachine && _pass == false)
        {
            _pass = true;

            _forgeron.AnimatorControler.ClearEvent();

            action?.Invoke();
        }
    }
}

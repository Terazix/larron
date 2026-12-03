using UnityEngine;

public class MoveToMachineState : MoveToState
{
    ForgeronBrain _forgeron;
    Machine _machine;

    public MoveToMachineState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Start()
    {
        if (_forgeron.MachineUse != null)
        {
            if(_forgeron.MachineUse.HaveTool == false)
                _forgeron.MachineUse.SetMachineIsUse(false);
        }

        _machine = _forgeron.HaveToolInMachine();

        if (_machine == null)
        {
            _machine = _forgeron.GetNextMachineToUse();
        }

        _forgeron.MoveController.SetDestination(_machine.TargetPosition);
        _forgeron.SetMachineUse(_machine);

        _forgeron.RotateController.Init();

        _forgeron.MoveController.SetValidateRotation(false);

        base.Start();
    }

    public override void Update()
    {
        // TODO Diego voir pour le rotate to target regarder le forward de la target
        Vector3 dir = _machine.TargetToLook.position - _forgeron.Agent.transform.position;
        dir.y = 0f;

        _forgeron.RotateController.RotateTo(dir);
        //Debug.Log(_forgeron.RotateController.DtAngle);

        if (_forgeron.RotateController.DtAngle < 0.05f)
        {
            _forgeron.MoveController.SetValidateRotation(true);
        }
        else
        {
            //_forgeron.RotateController.RotateElement(_forgeron.Agent.transform);
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}

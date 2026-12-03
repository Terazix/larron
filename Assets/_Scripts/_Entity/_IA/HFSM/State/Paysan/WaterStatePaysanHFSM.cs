using UnityEngine;

public class WaterStatePaysanHFSM : FieldState
{
    public WaterStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        base.Start();

        StartStateField(() =>
        {
            if (_plantation != null)
                _plantation.Water();

            _paysan.SetIsActionCompleted(true);
        });        
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        ExitStateField();        

        _plantation = null;
    }
}

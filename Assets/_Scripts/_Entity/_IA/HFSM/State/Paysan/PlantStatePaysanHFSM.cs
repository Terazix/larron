using UnityEngine;

public class PlantStatePaysanHFSM : FieldState
{
    public PlantStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        base.Start();

        StartStateField(() =>
        {
            if(_plantation != null)
                _plantation.Plant();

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

using UnityEngine;

public class HarvestStatePaysanHFSM : FieldState
{
    public HarvestStatePaysanHFSM(PaysanBrain brain) : base(brain)
    {
        _paysan = brain;
    }

    public override void Start()
    {
        base.Start();

        StartStateField(() =>
        {
            if (_plantation != null)
                _plantation.Harvest();

            _paysan.SetCurrentTarget(PaysanTargetType.Reserve);
            _paysan.SetIsActionCompleted(true);
        });
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        ExitStateField(PaysanTargetType.Reserve);
        
        _plantation = null;
    }
}

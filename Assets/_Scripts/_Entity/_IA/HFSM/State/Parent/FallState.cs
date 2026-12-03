using UnityEngine;

public class FallState : IAState
{
    private PnjInteractBrain _pnj;

    public FallState(PnjInteractBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType().Name);

        _pnj.StopSpeed();

        _pnj.PnjFall();

        _pnj.Mimique.TriggerMimique(MimiqueType.Stun);
    }

    public override void Update()
    {
        if(_pnj.Mimique.Display.IsPlayingMimique == false)
        {
            _pnj.Mimique.TriggerMimique(MimiqueType.Stun);
        }
    }

    public override void Exit()
    {
        Debug.Log("Exit " + GetType().Name);
        _pnj.SetCanPassToPrevious(false);
    }
}

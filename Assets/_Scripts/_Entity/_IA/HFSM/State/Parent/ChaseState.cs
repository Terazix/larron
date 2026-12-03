using UnityEngine;

public class ChaseState : IAState
{
    private PnjBrain _pnj;
    string animChaseRun;

    public ChaseState(PnjBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        string animChase = (_pnj is GardeBrain || _pnj is GardeWaitBrain) ? "ChaseGarde" : "Chase";
        animChaseRun = (_pnj is GardeBrain || _pnj is GardeWaitBrain) ? "CloseToLarronGarde" : "CloseToLarron";

        _pnj.PassToChaseSpeed();
        _pnj.AnimatorControler.ActiveParameters(animChase);

        _pnj.Mimique?.TriggerMimique(MimiqueType.Angry);
    }

    public override void Update()
    {
        if(_pnj.Mimique.Display.IsPlayingMimique == false)
        {
            _pnj.Mimique?.TriggerMimique(MimiqueType.Angry);
        }

        _pnj.AnimatorControler.ActiveParameters(animChaseRun, _pnj.MoveController.GetDistance());
    }

    public override void Exit()
    {
        _pnj.StopSpeed();
    }
}

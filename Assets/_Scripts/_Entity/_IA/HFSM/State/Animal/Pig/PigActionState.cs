using UnityEngine;

public class PigActionState : IAState
{
    private PigBrain _animal;

    private TimeSystem _timer = new();

    public PigActionState(PigBrain brain) : base(brain)
    {
        _animal = brain;
    }

    public override void Start()
    {
        SoundSystem.Instance.PlaySound("Cochon_normal", _animal.transform.position, SoundSystem.Distance.Close);
        _animal.StopSpeed();

        _animal.ActivePigAnimator();

        _timer.InitTimer(2f);
        _timer.StartTimer();

        brain.Mimique.TriggerMimique(MimiqueType.Happy);
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
        {
            _animal.MoveController.SetTarget<IdleAnimalState>();
        }
        else if (brain.Mimique.Display.IsPlayingMimique == false)
        {
            brain.Mimique.TriggerMimique(MimiqueType.Happy);
        }

    }

    public override void Exit()
    {
        _animal.ActiveAnimator();
        _timer.ClearTimer();
        _animal.MoveController.SetTarget();
    }
}

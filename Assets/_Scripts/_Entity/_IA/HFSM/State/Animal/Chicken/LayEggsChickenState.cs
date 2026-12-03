using UnityEngine;

public class LayEggsChickenState : IAState
{
    private ChickenBrain _animal;

    private TimeSystem _timer = new();

    public LayEggsChickenState(ChickenBrain brain) : base(brain)
    {
        _animal = brain;
    }

    public override void Start()
    {
        _animal.StopSpeed();

        _timer.InitTimer(2f);
        _timer.StartTimer();

        brain.Mimique.TriggerMimique(MimiqueType.Happy);
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
        {
            SoundSystem.Instance.PlaySound("Poule_normale", _animal.transform.position,SoundSystem.Distance.Close);
            _animal.SpawnEgg();
            _animal.MoveController.SetTarget<IdleAnimalState>();
        }
        else if (brain.Mimique.Display.IsPlayingMimique == false)
        {
            brain.Mimique.TriggerMimique(MimiqueType.Happy);
        }

    }

    public override void Exit()
    {
        _timer.ClearTimer();
        _animal.MoveController.SetTarget();
    }
}

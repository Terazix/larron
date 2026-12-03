using Unity.VisualScripting;
using UnityEngine;

public class IdleAnimalState : IAState
{
    private AnimalBrain _animal;
    private TimeSystem _timer = new();

    public IdleAnimalState(AnimalBrain brain) : base(brain)
    {
        _animal = brain;
    }

    public override void Start()
    {
        float waitTime = Random.Range(_animal.WaitTime.x, _animal.WaitTime.y);

        _timer.RestartTimer(waitTime    );
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
        {
            _animal.MoveController.SetTarget<IdleAnimalState>();
        }
    }

    public override void Exit()
    {
        _timer.ResetTimer();
    }
}

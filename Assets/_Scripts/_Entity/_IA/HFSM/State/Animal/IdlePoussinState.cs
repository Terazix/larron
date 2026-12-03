using Unity.VisualScripting;
using UnityEngine;
public class IdlePoussinState : IAState
{
    private PoussinBrain _poussin;
    private TimeSystem _timer = new();

    public IdlePoussinState(PoussinBrain brain) : base(brain)
    {
        _poussin = brain;
    }

    public override void Start()
    {
        
        float waitTime = Random.Range(_poussin.WaitTime.x, _poussin.WaitTime.y);

        SoundSystem.Instance.PlaySound("Poussin", _poussin.transform.position, SoundSystem.Distance.Close);
        

        _timer.RestartTimer(waitTime);
    }

    public override void Update()
    {
        if (_timer.HaveCompletedTimer())
            _poussin.MoveController.SetTarget<IdlePoussinState>();
    }

    public override void Exit()
    {
        _timer.ResetTimer();
    }
}


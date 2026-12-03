using UnityEngine;

public class EatStateMangeurHFSM : IAState
{
    private float _eatTimer = 0f;
    private float _eatDuration = 0f;
    private bool _eatDone = false;

    public EatStateMangeurHFSM(IABrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        _eatTimer = 0f;
        _eatDone = false;

        if (brain is MangeurBrain mangeur)
        {
            mangeur.ActiveEat();
            mangeur.SetIsPerformingAction(true);
            mangeur.SetHasArrived(false);
            mangeur.SetIsActionCompleted(false);
            mangeur.SetFoodEmpty(false);
            mangeur.SetHasBeenServed(false);
            _eatDuration = mangeur.GetEatDuration();

            mangeur.GetAnimatorControler().ActiveParameters("IsEating", true);
            mangeur.GetAnimatorControler().ActiveParameters("Eat");
        }

        brain.Mimique?.TriggerMimique(MimiqueType.Happy);
    }

    public override void Update()
    {
        if (_eatDone) return;

        _eatTimer += Time.deltaTime;

        if (_eatTimer >= _eatDuration)
        {
            _eatDone = true;

            if (brain is MangeurBrain mangeur)
            {
                mangeur.SetFoodEmpty(true);
                mangeur.SetIsPerformingAction(false);
            }
        }
    }

    public override void Exit()
    {
        if (brain is MangeurBrain mangeur)
        {
            mangeur.GetAnimatorControler().ActiveParameters("IsEating", false);
        }
    }
}

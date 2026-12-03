using UnityEngine;

public class IdleStateMangeurHFSM : IAState
{
    private MangeurBrain _mangeur;

    public IdleStateMangeurHFSM(MangeurBrain brain) : base(brain)
    {
        _mangeur = brain;
    }

    public override void Start()
    {
        Debug.Log("Mangeur: IdleState Start");

        _mangeur.SetIsPerformingAction(false);
        _mangeur.SetHasArrived(false);
        _mangeur.SetIsActionCompleted(false);
        _mangeur.SetHasBeenServed(false);
        _mangeur.SetFoodEmpty(false);

        _mangeur.DeactiveFood();

    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        Debug.Log("Mangeur: IdleState Exit");
    }
}

using UnityEngine;

public class ReclaimStateMangeurHFSM : IAState
{
    public ReclaimStateMangeurHFSM(IABrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        if (brain is MangeurBrain mangeur)
        {
            mangeur.SetIsPerformingAction(true);
            mangeur.SetHasArrived(false);
            mangeur.SetIsActionCompleted(false);
            mangeur.SetHasBeenServed(false);

            mangeur.DeactiveFood();

            Taverne taverne = mangeur.GetTaverne();

            if (taverne != null)
            {
                taverne.AddToQueue(mangeur);
            }
        }

        brain.Mimique?.TriggerMimique(MimiqueType.Depressed);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        if (brain is MangeurBrain mangeur)
        {
            mangeur.SetHasBeenServed(false);
            mangeur.SetFoodEmpty(false);
            mangeur.SetIsPerformingAction(false);
        }
    }
}

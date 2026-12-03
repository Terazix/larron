using UnityEngine;

public class IdleStateServeurHFSM : IAState
{
    private ServeurBrain _serveur;

    public IdleStateServeurHFSM(ServeurBrain brain) : base(brain)
    {
        _serveur = brain;
    }

    public override void Start()
    {
        _serveur.SetIsPerformingAction(false);
        _serveur.SetHasArrived(false);
        _serveur.SetIsActionCompleted(false);
        _serveur.SetCurrentTarget(ServeurTargetType.None);        }

    public override void Update()
    {
        // Client dequeue is handled in MoveToState.Start()
    }

    public override void Exit()
    {
    }
}

using UnityEngine;

public class ServeStateServeurHFSM : IAState
{
    private ServeurBrain _serveur;

    public ServeStateServeurHFSM(ServeurBrain brain) : base(brain)
    {
        _serveur = brain;
    }

    public override void Start()
    {
        _serveur.SetIsPerformingAction(true);
        _serveur.SetHasArrived(false);
        _serveur.SetIsActionCompleted(false);
        _serveur.GetMoveController().StopMovement();
        

        _serveur.AnimatorControler.ClearEvent();


        _serveur.AnimatorControler.AddEvent(() =>
        {
            MangeurBrain client = _serveur.GetCurrentClient();

            if (client != null)
            {
                client.SetHasBeenServed(true);
            }

            _serveur.AdvanceToNextClient();

            if (_serveur.HasMoreClientsToServe())
            {
                _serveur.SetCurrentTarget(ServeurTargetType.Client);
            }
            else
            {
                _serveur.SetCurrentTarget(ServeurTargetType.IdlePosition);
                _serveur.ClearPlate();
            }

            _serveur.SetIsActionCompleted(true);
        });

        _serveur.AnimatorControler.ActiveParameters("Take");
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        _serveur.SetIsActionCompleted(false);
        _serveur.SetIsPerformingAction(false);        
    }
}

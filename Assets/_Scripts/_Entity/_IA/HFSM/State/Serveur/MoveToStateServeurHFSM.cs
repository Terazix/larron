using UnityEngine;

public class MoveToStateServeurHFSM : MoveToState
{
    private ServeurBrain _serveur;
    private MoveServeurController _moveController;

    public MoveToStateServeurHFSM(ServeurBrain brain) : base(brain)
    {
        _serveur = brain;
    }

    public override void Start()
    {
        _serveur.SetIsPerformingAction(false);
        _serveur.SetHasArrived(false);
        _serveur.SetIsActionCompleted(false);
        _moveController = _serveur.GetMoveController();

        if (_serveur.HasMoreClientsToServe() == false && _serveur.GetCurrentTarget() != ServeurTargetType.IdlePosition)
        {
            _serveur.LoadPlate();

            if (_serveur.HasMoreClientsToServe())
            {
                _serveur.SetCurrentTarget(ServeurTargetType.Client);
            }
        }

        switch (_serveur.GetCurrentTarget())
        {
            case ServeurTargetType.Client:
                MangeurBrain client = _serveur.GetCurrentClient();
                _moveController.SetDestinationToClient(client);
                break;

            case ServeurTargetType.IdlePosition:
                Taverne taverne = _serveur.GetTaverne();
                if (taverne != null)
                {
                    _moveController.SetDestination(taverne.GetIdlePosition());
                }
                break;
        }
        

        base.Start();
    }

    public override void Update()
    {
        if (_moveController == null) return;
        
        if (_moveController.CanMove(_serveur.GetArrivalDistance()) == false)
        {
            _serveur.SetHasArrived(true);
        }
    }

    public override void Exit()
    {
        _serveur.SetHasArrived(false);
        

        base.Exit();
    }
}

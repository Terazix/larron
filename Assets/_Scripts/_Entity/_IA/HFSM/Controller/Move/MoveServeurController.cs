using UnityEngine;

public class MoveServeurController : MoveIAController
{
    [SerializeField] private Taverne _taverne;

    public void SetDestinationToClient(MangeurBrain client)
    {
        if (client == null) return;

        SetDestination(client.GetEatPosition());
    }

    public void SetDestinationToIdlePosition()
    {
        if (_taverne == null) return;

        SetDestination(_taverne.GetIdlePosition());
    }
}

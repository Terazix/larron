using System.Collections.Generic;
using UnityEngine;

public class Taverne : MonoBehaviour
{
    [SerializeField] private Transform _serveurIdlePosition;

    private Queue<MangeurBrain> _waitingClients = new();

    public Vector3 GetIdlePosition()
    {
        return _serveurIdlePosition != null ? _serveurIdlePosition.position : transform.position;
    }

    public void AddToQueue(MangeurBrain client)
    {
        if (_waitingClients.Contains(client) == false)
        {
            _waitingClients.Enqueue(client);
        }
    }

    public MangeurBrain GetNextClient()
    {
        if (_waitingClients.Count > 0)
        {
            return _waitingClients.Dequeue();
        }

        return null;
    }

    public bool HasClientWaiting()
    {
        return _waitingClients.Count > 0;
    }

    public int GetWaitingCount()
    {
        return _waitingClients.Count;
    }
}

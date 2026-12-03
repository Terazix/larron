using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;

public class ClientZone<T> : MonoBehaviour where T : UnityEngine.Object
{
    [SerializeField] protected Reserve<T> _reserve;
    [SerializeField] private List<CivilBrain> _clients = new();

    public List<CivilBrain> Clients => _clients;

    public void AddClient(CivilBrain client, int maxOrder)
    {
        Choose(client, ref maxOrder);

        _clients.Add(client);

        client.StopMoving();
    }

    public void RemoveClient(CivilBrain client)
    {
        _clients.Remove(client);

        client.ResetSpeed();
    }

    public CivilBrain GetClient()
    {
        if (_clients.Count <= 0) return null;

        return _clients[0];
    }

    protected virtual void Choose(CivilBrain civil, ref int max)
    {
        max = Random.Range(1, max +1);
    }

    
}

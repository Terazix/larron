using System.Collections.Generic;
using UnityEngine;

public class CivilBuyQueueZone : MonoBehaviour
{
    [Header("Queue")]
    [SerializeField] private Transform _buySpot;
    [SerializeField] private List<Transform> _queueSpots = new();
    [SerializeField] private int _maxQueueSize = 4;

    [Header("Vente")]
    [SerializeField] private ForgeZone _forgeVente;
    [SerializeField] private MarchandZone _marchandVente;

    [Header("Join")]
    [SerializeField] private float _joinRadius = 3f;

    private readonly List<CivilBrain> _queue = new();

    public bool IsInJoinRange(Vector3 position)
    {
        return (position - transform.position).sqrMagnitude <= _joinRadius * _joinRadius;
    }

    public bool CanJoin(CivilBrain civil)
    {
        if (civil == null) return false;
        if (_queue.Contains(civil)) return true;

        int maxSize = Mathf.Max(1, _maxQueueSize);
        return _queue.Count < maxSize;
    }

    public bool TryJoin(CivilBrain civil)
    {
        if (!CanJoin(civil)) return false;
        if (_queue.Contains(civil)) return true;

        if(_forgeVente != null)
        {
            _forgeVente.AddClientInForgeron(civil);
        }
        else if(_marchandVente != null)
        {
            _marchandVente.AddClientInMarchand(civil);
        }

        civil.StopMoving();

        _queue.Add(civil);
        return true;
    }

    public void Leave(CivilBrain civil)
    {
        if (civil == null) return;

        if (_forgeVente != null)
        {
            _forgeVente.RemoveClient(civil);
        }
        else if (_marchandVente != null)
        {
            _marchandVente.RemoveClient(civil);
        }

        _queue.Remove(civil);
    }

    public bool IsFirst(CivilBrain civil)
    {
        return _queue.Count > 0 && _queue[0] == civil;
    }

    public bool IsInQueue(CivilBrain civil)
    {
        return _queue.Contains(civil);
    }

    public Vector3 GetTargetPositionFor(CivilBrain civil)
    {
        int index = _queue.IndexOf(civil);
        if (index < 0)
            return GetDefaultPoint();

        if (index == 0)
            return GetBuyPoint();

        int queueIndex = index - 1;
        if (queueIndex < _queueSpots.Count && _queueSpots[queueIndex] != null)
            return _queueSpots[queueIndex].position;

        Vector3 basePoint = GetBuyPoint();
        Vector3 backward = -transform.forward;
        return basePoint + backward * (index * 1.25f);
    }

    private Vector3 GetBuyPoint()
    {
        if (_buySpot != null) return _buySpot.position;
        return transform.position;
    }

    private Vector3 GetDefaultPoint()
    {
        if (_queueSpots.Count > 0 && _queueSpots[0] != null)
            return _queueSpots[0].position;

        return GetBuyPoint();
    }
}


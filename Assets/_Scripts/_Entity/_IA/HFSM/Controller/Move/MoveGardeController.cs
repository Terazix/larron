using System.Collections.Generic;
using UnityEngine;

public class MoveGardeController : MoveIAController
{
    [SerializeField] private List<Transform> positions = new();

    private int _idxCurrentDestination = -1;

    public void SetNextDestination()
    {
        if (positions == null || positions.Count == 0) return;

        int count = positions.Count;
        int nextIndex = _idxCurrentDestination;

        for (int i = 0; i < count; i++)
        {
            nextIndex = (nextIndex + 1) % count;
            Transform point = positions[nextIndex];

            if (point == null) continue;

            _idxCurrentDestination = nextIndex;
            SetDestination(point.position);
            return;
        }
    }

    public Transform GetNextDestination()
    {
        if (positions == null || positions.Count == 0) return null;

        int count = positions.Count;
        int nextIndex = _idxCurrentDestination;

        for (int i = 0; i < count; i++)
        {
            nextIndex = (nextIndex + 1) % count;
            Transform point = positions[nextIndex];
            if (point != null) return point;
        }

        return null;
    }

    public Transform GetCurrentDestination()
    {
        if (positions == null || positions.Count == 0) return null;
        if (_idxCurrentDestination < 0 || _idxCurrentDestination >= positions.Count) return null;

        return positions[_idxCurrentDestination];
    }
}

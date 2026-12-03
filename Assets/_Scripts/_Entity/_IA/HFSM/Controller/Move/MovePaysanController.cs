using System.Collections.Generic;
using UnityEngine;

public class MovePaysanController : MoveIAController
{
    [SerializeField] private List<Plantation> _plantations = new();
    [SerializeField] private ReserveR _reserve;

    private int _currentPlantationIndex = -1;

    public ReserveR GetReserve() { return _reserve; }

    public Plantation GetNextPlantation()
    {
        if (_plantations.Count == 0) return null;

        for (int i = 0; i < _plantations.Count; i++)
        {
            int idx = (_currentPlantationIndex + 1 + i) % _plantations.Count;
            Plantation plantation = _plantations[idx];

            if (plantation.GetCurrentState() != PlantationState.Watered)
            {
                _currentPlantationIndex = idx;
                return plantation;
            }
        }

        return null;
    }

    public Plantation GetCurrentPlantation()
    {
        if (_currentPlantationIndex < 0 || _currentPlantationIndex >= _plantations.Count)
            return null;

        return _plantations[_currentPlantationIndex];
    }

    public void SetDestinationToPlantation(Plantation plantation)
    {
        if (plantation == null) return;

        SetDestination(plantation.GetWorkPosition());
    }

    public void SetDestinationToReserve()
    {
        if (_reserve == null) return;

        SetDestination(_reserve.GetDepositPosition());
    }

    public void SetDestinationToTool()
    {
        if (_reserve == null) return;

        SetDestination(_reserve.GetToolPosition());
    }

    public int GetPlantationCount()
    {
        return _plantations.Count;
    }

    public Vector3 GetPlantationPositionByIndex(int index)
    {
        if (index < 0 || index >= _plantations.Count) return Vector3.zero;

        return _plantations[index].GetWorkPosition();
    }
}

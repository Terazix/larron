using System.Collections.Generic;
using UnityEngine;

public class ServeurBrain : PnjBrain
{
    [SerializeField] private MoveServeurController _moveServeurController;
    [SerializeField] private Taverne _taverne;
    [SerializeField] private int _maxMeals = 3;
    
    [SerializeField] private float _arrivalDistance = 0.2f;


    private List<MangeurBrain> _clientsToServe = new();
    private int _currentClientIndex = 0;
    private ServeurTargetType _currentTarget = ServeurTargetType.None;
    private bool _isPerformingAction = false;
    private bool _isActionCompleted = false;
    private bool _hasArrived = false;

    // ============================
    // GETTERS
    // ============================

    public MoveServeurController GetMoveController() { return _moveServeurController; }
    public Taverne GetTaverne() { return _taverne; }
    public int GetMaxMeals() { return _maxMeals; }
    public float GetArrivalDistance() { return _arrivalDistance; }
    public ServeurTargetType GetCurrentTarget() { return _currentTarget; }
    public bool GetIsPerformingAction() { return _isPerformingAction; }
    public bool GetIsActionCompleted() { return _isActionCompleted; }
    public bool GetHasArrived() { return _hasArrived; }

    public MangeurBrain GetCurrentClient()
    {
        if (_currentClientIndex < _clientsToServe.Count)
            return _clientsToServe[_currentClientIndex];

        return null;
    }

    public bool HasMoreClientsToServe()
    {
        return _currentClientIndex < _clientsToServe.Count;
    }

    // ============================
    // SETTERS
    // ============================

    public void SetCurrentTarget(ServeurTargetType target) { _currentTarget = target; }
    public void SetIsPerformingAction(bool value) { _isPerformingAction = value; }
    public void SetIsActionCompleted(bool value) { _isActionCompleted = value; }
    public void SetHasArrived(bool value) { _hasArrived = value; }

    // ============================
    // PLATE MANAGEMENT
    // ============================

    public void LoadPlate()
    {
        _clientsToServe.Clear();
        _currentClientIndex = 0;

        if (_taverne == null) return;

        int count = Mathf.Min(_maxMeals, _taverne.GetWaitingCount());

        for (int i = 0; i < count; i++)
        {
            MangeurBrain client = _taverne.GetNextClient();

            if (client != null)
            {
                _clientsToServe.Add(client);
            }
        }

        Debug.Log("Serveur: Loaded plate with " + _clientsToServe.Count + " meals");
    }

    public void AdvanceToNextClient()
    {
        _currentClientIndex++;
    }

    public void ClearPlate()
    {
        _clientsToServe.Clear();
        _currentClientIndex = 0;
    }

    // ============================
    // INITIALIZATION
    // ============================

    protected override void Awake()
    {
        base.Awake();

        AddMode<ServeurWorkModeHFSM>();
        ChangeMode(typeof(ServeurWorkModeHFSM));
    }
}

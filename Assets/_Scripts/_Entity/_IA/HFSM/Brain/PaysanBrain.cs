using System.Collections.Generic;
using UnityEngine;

public class PaysanBrain : PnjObjectBrain
{
    [SerializeField] private MovePaysanController _movePaysanController;
    [SerializeField] private LookPaysanController _lookPaysanController;

    [Header("Ransack Detection")]
    [SerializeField] private float _ransackedDetectionRadius = 5f;


    // Work + Field flags
    private ToolType _currentTool = ToolType.None;
    private PaysanTargetType _currentTarget = PaysanTargetType.None;
    private bool _hasArrived = false;
    private bool _isActionCompleted = false;
    private bool _isPerformingAction = false;

    // Security flags
    private bool _isLarronDetected = false;
    private bool _isFieldRansacked = false;
    private Transform _larronTransform = null;
    private bool _isNearLarron = false;
    private bool _isCatchCompleted = false;
    private bool _isChaseTimedOut = false;
    private bool _isPatrolCompleted = false;


    private List<Plantation> _ransackedPlantations = new();

    // ============================
    // GETTERS
    // ============================

    public MovePaysanController GetMoveController() { return _movePaysanController; }
    public LookPaysanController GetLookController() { return _lookPaysanController; }
    public ToolType GetCurrentTool() { return _currentTool; }
    public PaysanTargetType GetCurrentTarget() { return _currentTarget; }
    public bool GetHasArrived() { return _hasArrived; }
    public bool GetIsActionCompleted() { return _isActionCompleted; }
    public bool GetIsPerformingAction() { return _isPerformingAction; }

    public bool GetIsLarronDetected() { return _isLarronDetected; }
    public bool GetIsFieldRansacked() { return _isFieldRansacked; }
    public Transform GetLarronTransform() { return _larronTransform; }
    public bool GetIsNearLarron() { return _isNearLarron; }
    public bool GetIsCatchCompleted() { return _isCatchCompleted; }
    public bool GetIsChaseTimedOut() { return _isChaseTimedOut; }
    public bool GetIsPatrolCompleted() { return _isPatrolCompleted; }

    public Plantation GetCurrentPlantation()
    {
        return _movePaysanController.GetCurrentPlantation();
    }


    public bool IsLarronNearRansackedPlantation()
    {
        if (_larronTransform == null)
            return false;

        if (_ransackedPlantations.Count == 0)
            return false;

        for (int i = 0; i < _ransackedPlantations.Count; i++)
        {
            Plantation plantation = _ransackedPlantations[i];
            if (plantation == null)
                continue;

            float distance = Vector3.Distance(_larronTransform.position, plantation.GetWorkPosition());
            if (distance <= _ransackedDetectionRadius)
                return true;
        }

        return false;
    }

    // ============================
    // SETTERS
    // ============================

    public void SetCurrentTool(ToolType tool) { _currentTool = tool; }
    public void SetCurrentTarget(PaysanTargetType target) { _currentTarget = target; }
    public void SetHasArrived(bool value) { _hasArrived = value; }
    public void SetIsActionCompleted(bool value) { _isActionCompleted = value; }
    public void SetIsPerformingAction(bool value) { _isPerformingAction = value; }

    public void SetIsLarronDetected(bool value) { _isLarronDetected = value; }
    public void SetIsFieldRansacked(bool value) { _isFieldRansacked = value; }
    public void SetLarronTransform(Transform value) { _larronTransform = value; }
    public void SetIsNearLarron(bool value) { _isNearLarron = value; }
    public void SetIsCatchCompleted(bool value) { _isCatchCompleted = value; }
    public void SetIsChaseTimedOut(bool value) { _isChaseTimedOut = value; }
    public void SetIsPatrolCompleted(bool value) { _isPatrolCompleted = value; }

    // ============================
    // EVENTS
    // ============================

    private void OnEnable()
    {
        Plantation.OnPlantationDestroyed += HandlePlantationDestroyed;
        Plantation.OnStateChanged += HandlePlantationStateChanged;
    }

    private void OnDisable()
    {
        Plantation.OnPlantationDestroyed -= HandlePlantationDestroyed;
        Plantation.OnStateChanged -= HandlePlantationStateChanged;
    }

    private void HandlePlantationDestroyed(Plantation plantation)
    {
        _isFieldRansacked = true;

        if (plantation != null && _ransackedPlantations.Contains(plantation) == false)
            _ransackedPlantations.Add(plantation);

        Debug.Log("Paysan: Field ransacked! Tracking plantation for crime-scene check.");
    }

    private void HandlePlantationStateChanged(Plantation plantation)
    {
        if (plantation == null) return;

        if (plantation.GetCurrentState() != PlantationState.Empty
            && _ransackedPlantations.Contains(plantation))
        {
            _ransackedPlantations.Remove(plantation);
        }
    }

    // ============================
    // INITIALIZATION
    // ============================

    protected override void Awake()
    {
        base.Awake();

        //  Any → Security 
        Transition anyToSecurity = new(0);

        Condition larronDetectedCondition = new();
        larronDetectedCondition.AddOperation(new LarronDetectedCondition(), OPERATION_HFSM.NULL);
        //anyToSecurity.AddCondition(larronDetectedCondition);

        Condition fieldRansackedCondition = new();
        fieldRansackedCondition.AddOperation(new FieldRansackedCondition(), OPERATION_HFSM.NULL);
        anyToSecurity.AddCondition(fieldRansackedCondition);

        AddModeTransition<PaysanSecurityModeHFSM>(anyToSecurity);

        //  Work → Field
        Transition workToField = new(0);
        Condition workToFieldCondition = new();
        workToFieldCondition.AddOperation(new ArrivedAtDestinationCondition(), OPERATION_HFSM.NULL);
        workToFieldCondition.AddOperation(new HasPlantationCondition(), OPERATION_HFSM.AND);
        workToFieldCondition.AddOperation(new HasCorrectToolCondition(), OPERATION_HFSM.AND);
        workToFieldCondition.AddOperation(new TargetIsReserveCondition(false), OPERATION_HFSM.AND);
        workToFieldCondition.AddOperation(new TargetIsPickupToolCondition(false), OPERATION_HFSM.AND);
        workToField.AddCondition(workToFieldCondition);
        AddModeTransition<PaysanFieldModeHFSM>(workToField);

        AddMode<PaysanWorkModeHFSM>();
        ChangeMode(typeof(PaysanWorkModeHFSM));
    }
}

using UnityEngine;

public class ChickenBrain : AnimalBrain
{
    [Header("Chicken Interaction Flags")]
    [SerializeField] private bool _isCarried = false;
    [SerializeField] private bool _isReleased = false;
    [SerializeField] private bool _isOnGround = false;

    [Header("Chicken egg")]
    [SerializeField] private ChikenEggEffect _eggPrefab;
    [SerializeField, Range(0f, 1f)] private float _spawnEgg;
    [SerializeField, Range(0, 10)] private int _maxEgg;

    public bool GetIsCarried() { return _isCarried; }
    public bool GetIsReleased() { return _isReleased; }
    public bool GetIsOnGround() { return _isOnGround; }

    public void SetIsCarried(bool value) { _isCarried = value; }
    public void SetIsReleased(bool value) { _isReleased = value; }
    public void SetIsOnGround(bool value) { _isOnGround = value; }

    public bool CanSpawnEgg => _maxEgg > 0;

    protected override void Awake()
    {
        AddMode<Chicken_Work>();
        AddMode<Chicken_Interaction>();

        base.Awake();

        ChangeMode(typeof(Chicken_Work));

        // ============================
        // GLOBAL TRANSITIONS
        // ============================

        // Work -> Interaction 
        Transition workToInteraction = new(0);

        Condition carriedCondition = new();
        carriedCondition.AddOperation(new Chicken_IsCarried(), OPERATION_HFSM.NULL);
        workToInteraction.AddCondition(carriedCondition);

        AddModeTransition<Chicken_Interaction>(workToInteraction);

        // Interaction -> Work 
        Transition interactionToWork = new(0);

        Condition groundCondition = new();
        groundCondition.AddOperation(new Chicken_IsOnGround(), OPERATION_HFSM.NULL);
        interactionToWork.AddCondition(groundCondition);

        AddModeTransition<Chicken_Work>(interactionToWork);
    }

    public void SpawnEgg()
    {
        if (Random.Range(0f, 1f) < _spawnEgg) return;

        ChikenEggEffect egg = Instantiate(_eggPrefab);

        _maxEgg--;

        egg.AddFielfComponent(FieldArea);
        egg.SetAreaMask(FieldAreaMask);

        egg.transform.SetPositionAndRotation(transform.position, Quaternion.identity);
    }
}

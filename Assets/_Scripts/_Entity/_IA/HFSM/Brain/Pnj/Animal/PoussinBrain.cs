using UnityEngine;
using UnityEngine.AI;
using UnityEngine.VFX;

public class PoussinBrain : AnimalBrain
{
    [Header("Grow Up")]
    [SerializeField] private bool _enableGrowUp = false;
    [SerializeField] private float _growUpDelay = 20f;
    [SerializeField] private GameObject _chickenPrefab;
    [SerializeField] private VisualEffect _effect;

    public GameObject ChickenPrefab => _chickenPrefab;

    [Header("Idle")]
    [SerializeField] private float _idleDuration = 2f;

    [Header("Move Area")]
    [SerializeField] private float _moveRadius = 4f;
    [SerializeField] private float _minMoveDistance = 1f;
    [SerializeField] private int _sampleAttempts = 8;

    private float _growUpAtTime;
    private bool _hasGrownUp;

    public bool HasGrownUp => _hasGrownUp;
    public float IdleDuration => _idleDuration;

    public VisualEffect GrowUpEffect => _effect;

    protected override void Awake()
    {
        base.Awake();

        _growUpAtTime = Time.time + Mathf.Max(0f, _growUpDelay);

        AddMode<Poussin_Work>();
        ChangeMode(typeof(Poussin_Work));
    }

    public bool CanGrowUp()
    {
        if (_enableGrowUp == false)
            return false;

        if (_hasGrownUp)
            return false;

        return Time.time >= _growUpAtTime;
    }

    public void MarkGrownUp()
    {
        _hasGrownUp = true;
    }

    public bool TryGetRandomMovePointAroundSelf(out Vector3 target)
    {
        target = transform.position;

        if (Agent == null)
            return false;

        int attempts = Mathf.Max(1, _sampleAttempts);
        float radius = Mathf.Max(0.5f, _moveRadius);
        float minDistSqr = Mathf.Max(0f, _minMoveDistance * _minMoveDistance);
        Vector3 center = Agent.transform.position;

        for (int i = 0; i < attempts; i++)
        {
            Vector2 random2D = Random.insideUnitCircle * radius;
            Vector3 candidate = center + new Vector3(random2D.x, 0f, random2D.y);

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1.5f, FieldAreaMask))
                continue;

            if ((hit.position - center).sqrMagnitude < minDistSqr)
                continue;

            target = hit.position;
            return true;
        }

        return false;
    }
}



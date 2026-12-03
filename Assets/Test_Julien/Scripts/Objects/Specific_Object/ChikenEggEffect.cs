using UnityEngine;
using UnityEngine.AI;

public class ChikenEggEffect : Object_SpecialEffect
{
    [Header("Chiken Egg")]
    [SerializeField] private PoussinBrain _chickPrefab;
    [SerializeField, Range(0f, 1f)] private float _spawnChance;

    [Header("Impact Spawn")]
    [SerializeField] private Instanciate_DataGameObject _spawnedObjectsOnImpact;

    [Header("Script")]
    [SerializeField] private Object_BreakableBehaviour _breakable;

    private FieldAreaAnimal _fieldArea;
    int _areaMask = 0;

    public FieldAreaAnimal FieldArea => _fieldArea;

    private void Awake()
    {
        
    }

    public void AddFielfComponent(FieldAreaAnimal fieldArea)
    {
        _fieldArea = gameObject.AddComponent<FieldAreaAnimal>();

        FieldArea.SetCollider(fieldArea.AreaCollider);
    }

    public void SetAreaMask(int value)
    {
        _areaMask = value;
    }

    public override void OnBroken()
    {
        if (Random.Range(0f, 1f) <= _spawnChance)
        {
            PoussinBrain chick = Instantiate(_chickPrefab, transform.position, Quaternion.identity);

            chick.SetAreaMask(_areaMask);
            chick.ChangeAreaMask();

            chick.Agent.enabled = true;

            chick.AddFieldArea(_fieldArea);

            ChaosSystem.Instance.CreateChaosPoint(ChaosAction.ChickenSpawn,transform.position);

            AllSuccess.Instance?.AddCounter(EnumSuccess.OEUF_OU_POULE);
        }
        else
        {
            Instanciate_DataGameObject data = _spawnedObjectsOnImpact;

            GameObject prefab = data.GetPrefab();

            GameObject spawnedObject = _breakable.SpawnPrefabWithOffsets(
                prefab,
                data.GetPositionOffset(),
                data.GetRotationOffset(),
                true
            );

            float destroyDelay = data.GetDestroyAfterSeconds();

            if (destroyDelay > 0f)
            {
                Destroy(spawnedObject, destroyDelay);
            }

            ChaosSystem.Instance.CreateChaosPoint(ChaosAction.CreateDecal, transform.position);
        }
    }
}

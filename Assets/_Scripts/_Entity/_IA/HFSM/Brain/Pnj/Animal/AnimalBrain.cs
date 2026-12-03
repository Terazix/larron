using Unity.VisualScripting;
using UnityEngine;

public class AnimalBrain : PnjBrain
{
    [Header("Animal")]
    //[SerializeField] private sound // TODO Diego ajouter sound animal
    [SerializeField] protected FieldAreaAnimal _field;

    [Header("Idle Delay")]
    [SerializeField] private Vector2 _waitTime;


    protected int _fieldAreaMask = 0;

    public int FieldAreaMask => _fieldAreaMask;

    public FieldAreaAnimal FieldArea => _field;

    public Vector2 WaitTime => _waitTime;

    public void SetFieldArea(FieldAreaAnimal fieldArea) { _field = fieldArea; }
    public void AddFieldArea(FieldAreaAnimal fieldArea) 
    {
        if (_field.IsUnityNull() == false) return;

        _field = gameObject.AddComponent<FieldAreaAnimal>();

        _field.SetCollider(fieldArea.AreaCollider);
    }


    protected override void Awake()
    {
        AddMode<Animal_Work>();

        ChangeMode(typeof(Animal_Work));

        base.Awake();

        _fieldAreaMask = Agent.areaMask;
        Agent.areaMask += 1; // Add walkable
    }

    protected void BaseAwake()
    {
        base.Awake();
    }

    public void SetAreaMask(int value)
    {
        _fieldAreaMask = value;
        Agent.areaMask = _fieldAreaMask;
    }

    public void ChangeAreaMask()
    {
        Agent.areaMask = _fieldAreaMask;
        Agent.areaMask += 1;
    }
}

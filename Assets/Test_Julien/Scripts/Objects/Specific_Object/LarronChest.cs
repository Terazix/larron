using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public enum Enum_LarronChest
{
    None = -1,

    Tacos = 0,
    Tasse,
    Oeuf,
    Emeraude,
    Teemo,
    Gandalf,
    Enceinte,
    Lunettes,
    Canard,
    Issun,
    Bouclier,

    COUNT
}

public class LarronChest : Object_SpecialEffect
{
    [Header("Particle Effect")]
    [SerializeField]  GameObject _effectPrefab;
    [SerializeField] Enum_LarronChest _larronChest;

    GameObject _instanciateEffect;

    [SerializeField] UnityEvent _onCollect;

    [Header("Succes")]
    [SerializeField] EnumSuccess _success;

    public int IndexChest => (int)_larronChest;

    public void Awake()
    {
        if (SavingLocal.Instance.LocalSave.ChestData.LarronChest[(int)_larronChest])
            Destroy(gameObject);
    }

    public override void OnPickedUp()
    {
        SavingLocal.Instance.LocalSave.LarronData.SetHoldingChest((int)_larronChest);
        if (_effectPrefab != null)
        {
            _instanciateEffect = Instantiate(_effectPrefab, transform.position, Quaternion.identity,transform);
        }
    }

    public override void OnDropped()
    {
        SavingLocal.Instance.LocalSave.LarronData.SetHoldingChest(-1);
        if (_instanciateEffect != null)
        {
            Destroy(_instanciateEffect);
        }
    }

    public override void OnThrown()
    {
        SavingLocal.Instance.LocalSave.LarronData.SetHoldingChest(-1);
        if (_instanciateEffect != null)
        {
            Destroy(_instanciateEffect);
        }
    }

    public Enum_LarronChest GetEnumLarronChest() => _larronChest;

    public void CollectLarronChest()
    {
        ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.LarronChest,transform.position);

        AllSuccess.Instance.AddCounter(EnumSuccess.CHASSEUR_DE_TRESOR);
        AllSuccess.Instance.AddCounter(_success);

        Destroy(gameObject);
    }
}

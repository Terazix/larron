using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

[System.Serializable]
public enum EnumSuccess
{
    PRISON_CASSE,               // PLACED
    HOUDINI,                    // PLACED
    KOOOOBE,                    // PLACED
    TERREUR_DU_VILLAGE,         // PLACED
    TERREUR_DU_MARCHE,          // PLACED
    DEBROUSSAILLEUR,            // NOT PLACED
    OEUF_OU_POULE,              // PLACED
    LIBERE_DELIVRE,             // PLACED
    LE_BALAYEUR,                // PLACED
    LINK_SERAIT_FIERE,          // PLACED
    ATTENTION_PICKPOCKET,       // PLACED
    VIEUX_GAG,                  // PLACED
    LARRON_PATISSIER,           // PLACED
    PEINTRE_DANS_L_AME,         // PLACED
    CHASSEUR_DE_TRESOR,         // PLACED
    SALADE_TOMATES_OIGNONS,     // PLACED
    NO_GODS_PLEASE_NO,          // PLACED
    YAAAAAAAH,                  // PLACED
    FOR_SURE,                   // PLACED
    CHITJUTSU,                   // NOT PLACED

    COUNT
};

public class Success : MonoBehaviour
{
    [SerializeField] GameObject _visualSucces;
    [SerializeField] GameObject _lockSucces;

    [Header("Counter")]
    [SerializeField] int _currentCounter = 0;
    [SerializeField] int _successCounter = 1;

    [Header("Counter")]
    [SerializeField] UnityEvent OnSuccess = new UnityEvent();

    [Header("Text")]
    [SerializeField] LocalizeStringEvent _title;
    [SerializeField] LocalizeStringEvent _description;
    [SerializeField] UIAnimationSimple _gif;


    bool _success = false;

    private void Awake()
    {
        _lockSucces.SetActive(true);
        _visualSucces.SetActive(false);
    }

    public void LoadFromSave(SerializeTuple<bool,int> successData)
    {
        _success = successData.Item1;
        _currentCounter = successData.Item2;
        
        if (_success)
        {
            _lockSucces.SetActive(false);
            _visualSucces.SetActive(true);
        }
    }

    public void AddCounter(EnumSuccess typeSuccess)
    {
        if(_success) return;

        _currentCounter++;
        if (_currentCounter >= _successCounter)
        {
            _success = true;
            _lockSucces.SetActive(false);
            _visualSucces.SetActive(true);
            OnSuccess?.Invoke();

            AllSuccess.Instance.ActivePopUp(_title.StringReference, _description.StringReference, _gif);

            SavingLocal.Instance.LocalSave.SuccessData.SetSuccess((int)typeSuccess, true, _successCounter);

            SavingLocal.Instance.SaveLocalData();
        }
    }
}

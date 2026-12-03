using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

public class AllSuccess : MonoBehaviour
{
    static AllSuccess _instance;
    public static AllSuccess Instance => _instance;

    [SerializeField] SerializeDictionary<EnumSuccess, Success> _success;

    [Header("PopUp Info")]
    [SerializeField] LocalizeStringEvent _popUpTitle;
    [SerializeField] LocalizeStringEvent _popUpDescription;
    [SerializeField] UIAnimationSimple _popUpGIF;
    [SerializeField] Animator _popUpAnimator;

    private void Awake()
    {
        if (_instance == null)
            _instance = this;
        else
            Destroy(this);
    }

    public void Start()
    {
        for(int i = 0; i < _success.Count; i++)
        {
            if(_success[(EnumSuccess)i] == null) return;
            _success[(EnumSuccess)i].LoadFromSave(SavingLocal.Instance.LocalSave.SuccessData.SuccessList[i]);
        }
    }

    public void AddCounter(EnumSuccess typeSuccess)
    {
        _success[typeSuccess].AddCounter(typeSuccess);
    }

    public void ActivePopUp(LocalizedString title, LocalizedString description, UIAnimationSimple gif)
    {
        _popUpTitle.StringReference = title;
        _popUpDescription.StringReference = description;

        _popUpGIF.ChangeFrames(gif.frames);

        SoundSystem.Instance.PlaySound("Succes", SoundSystem.Instance.transform.position, SoundSystem.Distance.Infiny);

        Debug.Log("PLAY SFX");

        _popUpAnimator.SetTrigger("PopUp");
    }

}

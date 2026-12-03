using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

public class SkinUI : MonoBehaviour
{
    [SerializeField] Button _button;

    [Header("Painting Info")]
    [SerializeField] Image _paintingUI;
    [SerializeField] LocalizeStringEvent _skinNameUI;

    [Header("Info Skin")]
    [SerializeField] Enum_LarronChest _associateLarronChest;
    [SerializeField] Sprite _skinButton;
    [SerializeField] Sprite _skinPainting;
    [SerializeField] LocalizedString _skinName;

    [Header("function to swap skin")]
    [SerializeField] UnityEvent _onSkinApply;

    private void OnEnable()
    {
        if(_associateLarronChest == Enum_LarronChest.None)
        {
            _button.interactable = true;
            _button.image.sprite = _skinButton;

            if (SavingLocal.Instance.LocalSave.LarronData.IdSkin == (int)_associateLarronChest)
            {
                _skinNameUI.StringReference = _skinName;
                _paintingUI.sprite = _skinPainting;
            }
        }

        else if (SavingLocal.Instance.LocalSave.ChestData.LarronChest[(int)_associateLarronChest] == true)
        {
            _button.interactable = true;
            _button.image.sprite = _skinButton;

            if (SavingLocal.Instance.LocalSave.LarronData.IdSkin == (int)_associateLarronChest)
            {
                _skinNameUI.StringReference = _skinName;
                _paintingUI.sprite = _skinPainting;
            }
        }
        else
            _button.interactable = false;

    }

    public void ActiveSkin()
    {
        if (_associateLarronChest == Enum_LarronChest.None)
        {
            _skinNameUI.StringReference = _skinName;
            _paintingUI.sprite = _skinPainting;

            _onSkinApply?.Invoke();


        }
        else if (SavingLocal.Instance.LocalSave.ChestData.LarronChest[(int)_associateLarronChest] == true)
        {
            _skinNameUI.StringReference = _skinName;
            _paintingUI.sprite = _skinPainting;

            _onSkinApply?.Invoke();  
        }
    }

}

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ListGameObject
{
    [SerializeField] List<GameObject> _list;
    public List<GameObject> list => _list;

    public GameObject this[int index] { get { return _list[index]; } }
}

[System.Serializable]
public class SkinController : MonoBehaviour
{
    [SerializeField] SerializeDictionary<Enum_LarronChest, ListGameObject> _skinForChest = new SerializeDictionary<Enum_LarronChest, ListGameObject>();

    Enum_LarronChest _currentSkin = Enum_LarronChest.None;

    private void Start()
    {
        _currentSkin = (Enum_LarronChest)SavingLocal.Instance.LocalSave.LarronData.IdSkin;

        if (_currentSkin == Enum_LarronChest.None)
            return;

        foreach (GameObject skinPart in _skinForChest[_currentSkin].list)
        {
            skinPart.SetActive(true);
        }
    }
    public void ActivateSkin(Enum_LarronChest skinID)
    {
        if (!SavingLocal.Instance.LocalSave.ChestData.LarronChest[(int)skinID])
            return;
        
        foreach (GameObject skinPart in _skinForChest[_currentSkin].list)
        {
            skinPart.SetActive(false);
        }
    
        _currentSkin = skinID;
        SavingLocal.Instance.LocalSave.LarronData.SetIdSkin((int)_currentSkin);

        Debug.Log("Load New Skin" +_currentSkin); 

        foreach (GameObject skinPart in _skinForChest[_currentSkin].list)
        {
            skinPart.SetActive(true);
        }
    }

    public void ActivateSkinNone()
    {
        foreach (GameObject skinPart in _skinForChest[_currentSkin].list)
        {
            skinPart.SetActive(false);
        }
        _currentSkin = Enum_LarronChest.None;
        SavingLocal.Instance.LocalSave.LarronData.SetIdSkin((int)_currentSkin);
    }
    public void ActivateSkinKebab() => ActivateSkin(Enum_LarronChest.Tacos);
    public void ActivateSkinTheOffice() => ActivateSkin(Enum_LarronChest.Tasse);
    public void ActivateSkinZelda() => ActivateSkin(Enum_LarronChest.Emeraude);
    public void ActivateSkinLunettes() => ActivateSkin(Enum_LarronChest.Lunettes);
}

using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class TemplateSaveSuccessData
{
    [SerializeField] List<SerializeTuple<bool,int>> _successList;
    public List<SerializeTuple<bool, int>> SuccessList => _successList;

    public void SetSuccess(int index, bool haveSuccess, int counter)
    {
        _successList[index].SetItem1(haveSuccess);
        _successList[index].SetItem2(counter);
    }

    public TemplateSaveSuccessData() 
    {
        _successList = new List<SerializeTuple<bool, int>>();
    }

    public TemplateSaveSuccessData(int nbSuccess)
    {
        _successList = new List<SerializeTuple<bool, int>>();
        for (int i = 0; i < nbSuccess; i++) 
        {
            _successList.Add(new SerializeTuple<bool, int>(false,0));
        }
    }
}

[System.Serializable]
public class TemplateSaveLarronChestData
{
    [SerializeField] List<bool> _larronChest;

    public List<bool> LarronChest => _larronChest;

    public void SetLarronChest(int index, bool value) => _larronChest[index] = value;

    public TemplateSaveLarronChestData()
    {
        _larronChest = new List<bool>();
    }

    public TemplateSaveLarronChestData(int nbChest)
    {
        _larronChest = new List<bool>();
        for (int i = 0; i < nbChest; i++)
        {
            _larronChest.Add(false);
        }
    }
}

[System.Serializable]
public class TemplateSaveSettingsData
{
    // music, sfx, Langue, vibration, opacity, joystick, button
    [SerializeField] float _musicVolume;
    [SerializeField] float _sfxVolume;
    [SerializeField] bool _vibration;

    [SerializeField] float _opacity;

    [SerializeField] int _language;

    public float MusicVolume => _musicVolume;    
    public float SfxVolume => _sfxVolume;        
    public bool Vibration => _vibration;         
    public float Opacity => _opacity;               
    public int Language => _language;   
    

    public void SetMusicVolume(float volume) => _musicVolume = volume;
    public void SetSFXVolume(float volume) => _sfxVolume = volume;
    public void SetVibration(bool value) => _vibration = value;
    public void SetOpacity(float value) => _opacity = value;
    public void SetLanguage(int language) => _language = language;



    public TemplateSaveSettingsData()
    {
        _musicVolume = 0.5f;
        _sfxVolume = 0.5f;
        _vibration = true;

        _opacity = 1f;

        _language = 1;

    }
}

[System.Serializable]
public class TemplateSaveLarronData
{
    [SerializeField] int _idSkin;
    [SerializeField] int _chaosPoint;
    [SerializeField] int _score;
    [SerializeField] int _maxChaosPoint;
    [SerializeField] bool _haveFinishTuto;
    [SerializeField] bool _discoverTavern;

    [SerializeField] bool _canClimb;
    [SerializeField] bool _canMoveObject;
    [SerializeField] string _areaLarron;

    int _holdingChest;

    public int IdSkin => _idSkin;
    public int ChaosPoint => _chaosPoint;
    public int Score => _score;
    public int MaxChaosPoint => _maxChaosPoint;
    public bool HaveFinishTuto => _haveFinishTuto;
    //Todo Julien dialogue tavern
    public bool DiscoverTavern => _discoverTavern;
    public bool CanClimb => _canClimb;
    public bool CanMoveObject => _canMoveObject;
    public string AreaLarron => _areaLarron;

    public int HoldingChest => _holdingChest;

    public void SetIdSkin(int value) => _idSkin = value;
    public void SetChaosPoint(int value) => _chaosPoint = value;
    public void SetScore(int value) => _score = value;
    public void SetMaxChaosPoint(int value) => _maxChaosPoint = value;
    public void SetHaveFinishTuto(bool value) => _haveFinishTuto = value;
    public void SetDiscoverTavern(bool value) => _discoverTavern = value;
    public void SetCanClimb(bool value) => _canClimb = value;
    public void SetCanMoveObject(bool value) => _canMoveObject = value;
    public void SetHoldingChest(int value) => _holdingChest = value;
    public void SetAreaLarron(string value) => _areaLarron = value;

    public TemplateSaveLarronData()
    {
        _idSkin = (int) Enum_LarronChest.None;
        _chaosPoint = 0;
        _score = 0;
        _maxChaosPoint = (int)Enum_MaxChaosPoint.VILLAGE;
        _haveFinishTuto = false;
        _discoverTavern = false;

        _canClimb = false;
        _canMoveObject = false;

        _holdingChest = -1;
        _areaLarron = "Village";
    }
}


[System.Serializable]
public class TemplateLocalSave
{
    [SerializeField] TemplateSaveSuccessData _successData;
    [SerializeField] TemplateSaveLarronChestData _chestData;
    [SerializeField] TemplateSaveLarronData _larronData;
    [SerializeField] TemplateSaveSettingsData _settingsData;

    public TemplateSaveSuccessData SuccessData => _successData;
    public TemplateSaveLarronChestData ChestData => _chestData;
    public TemplateSaveLarronData LarronData => _larronData;
    public TemplateSaveSettingsData SettingsData => _settingsData;

    public TemplateLocalSave()
    {
        _successData = new TemplateSaveSuccessData((int)EnumSuccess.COUNT);
        _chestData = new TemplateSaveLarronChestData((int)Enum_LarronChest.COUNT);
        _larronData = new TemplateSaveLarronData();
        _settingsData = new TemplateSaveSettingsData();
    }
}




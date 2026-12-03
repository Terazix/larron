using UnityEngine;

public class VibrationManager : MonoBehaviour
{
    private string _vibrationKey = "VibrationEnabled";
    private bool _vibrationEnabled = false;

    public bool IsVibrationEnabled => _vibrationEnabled;

    private void Start()
    {
        InitializeVibrationSettings();
    }

    private void InitializeVibrationSettings()
    {
        _vibrationEnabled = SavingLocal.Instance.LocalSave.SettingsData.Vibration;


        if (!PlayerPrefs.HasKey(_vibrationKey))
        {
            PlayerPrefs.SetInt(_vibrationKey, 1);
            PlayerPrefs.Save();
        }
    }

    public void SetVibrationOn()
    {
        _vibrationEnabled = true;
        SavingLocal.Instance.LocalSave.SettingsData.SetVibration(_vibrationEnabled);
        PlayerPrefs.SetInt(_vibrationKey, 1);
        PlayerPrefs.Save();
    }

    public void SetVibrationOff()
    {
        _vibrationEnabled = false;
        SavingLocal.Instance.LocalSave.SettingsData.SetVibration(_vibrationEnabled);
        PlayerPrefs.SetInt(_vibrationKey, 0);
        PlayerPrefs.Save();
    }

    public bool GetIsVibrationEnabled()
    {
        return PlayerPrefs.GetInt(_vibrationKey) == 1;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// SFX
/// 
/// UI :
/// Succes      // PLACED
/// 
/// Larron : 
/// Step        // PLACED (NEED TO BE IN ANIMATION) check
/// Porter      // PLACED check
/// Pousser     // PLACED
/// Jeter       // PLACED check
/// Spin        // PLACED check
/// D�gat       // PLACED check
/// 
/// PNJ : 
/// Step        // 
/// Abattue     // 
/// Col�re      // 
/// Hit         // 
/// Joie        // 
/// Sifflement  // 
/// 
/// Animaux :
/// PouleEnerve // PLACED
/// Poussin     // PLACED
/// PoulePoud   // PLACED
/// CochonNormal// PLACED
/// CochonProut //
/// 
/// 
/// 
/// </summary>


public class SoundSystem : MonoBehaviour
{

    [SerializeField] private float _sfxVolume;
    [SerializeField] private float _musicVolume;

    [SerializeField] private Slider SfxVolumeSlider;
    [SerializeField] private Slider BgmVolumeSlider;

    public static SoundSystem Instance;

    [Header("Clip")]
    public AudioClip[] SfxList;
    public AudioClip[] SoundtrackList;
    public AudioClip AmbientClip;

    [Header("Source")]
    public AudioSource AudioSourceTemplate;
    public AudioSource soundtrackSource;
    public AudioSource ambientSource;
    public AudioSource[] sfxSources = new AudioSource[32];

    [SerializeField] string _musicStart = "";
    [SerializeField] bool _playAmbient;

    float ambientVolumeRatio = 0.5f;


    Coroutine _transition;

    public enum Distance
    {
        Infiny,
        Far,
        Medium,
        Close
    }

    private void Awake()
    {
        if(Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        soundtrackSource = Instantiate(AudioSourceTemplate, transform);
        ambientSource = Instantiate(AudioSourceTemplate, transform);

        for (int i = 0; i < sfxSources.Length; i++)
        {
            sfxSources[i] = Instantiate(AudioSourceTemplate, transform);
        }

        SetMusicVolume(SavingLocal.Instance.LocalSave.SettingsData.MusicVolume);
        SetSfxVolume(SavingLocal.Instance.LocalSave.SettingsData.SfxVolume);
    }

    private void Start()
    {
        if(SavingLocal.Instance == null)
            return;
        TemplateSaveSettingsData settings = SavingLocal.Instance.LocalSave.SettingsData;

        _sfxVolume = settings.SfxVolume;
        _musicVolume = settings.MusicVolume;

        SfxVolumeSlider.value = _sfxVolume;
        BgmVolumeSlider.value = _musicVolume;

        if(_musicStart != string.Empty)
            PlayMusic(_musicStart);
        if (_playAmbient)
            PlayAmbient();
    }

    public void PlayAmbient()
    {
        ambientSource.spatialBlend = 0f;
        ambientSource.loop = true;

        ambientSource.clip = AmbientClip;
        ambientSource.volume = _musicVolume * ambientVolumeRatio;
        ambientSource.Play();
    }

    public void StopAmbient()
    {
        ambientSource.Stop();
    }

    public void PlayMusic(string clipName, bool transition = true)
    {
        if (clipName == soundtrackSource.clip?.name)
            return;

        AudioClip audioClip = null;
        foreach (AudioClip clip in SoundtrackList)
        {
            if (clip.name == clipName)
            {
                audioClip = clip;
                break;
            }
        }
        if (audioClip == null)
        {
            return;
        }
        AudioSource musicSource = soundtrackSource;
        musicSource.spatialBlend = 0f;
        musicSource.loop = true;

        if(_transition != null)
            StopCoroutine(_transition);

        if (transition)
        {
            _transition = StartCoroutine(TransitionMusic(musicSource, audioClip));
        }
        else
        {
            musicSource.clip = audioClip;
            musicSource.volume = _musicVolume;
            musicSource.Play();
        }
    }

    public string GetRandomClip(List<string> clipNames)
    {
        return clipNames[Random.Range(0, clipNames.Count)];
    }

    IEnumerator TransitionMusic(AudioSource musicSource, AudioClip music, float duration = 0.2f)
    {
        if(duration <= 0f || musicSource.clip == null)
        {
            musicSource.clip = music;
            musicSource.volume = _musicVolume;
            musicSource.Play();
            yield break;
        }

        TimeSystem ts = new TimeSystem();
        ts.StartTimer(duration / 2);
        while (!ts.HaveCompletedTimer())
        {
            float volume = Mathf.Lerp(musicSource.volume, 0, ts.GetPercent());
            Debug.Log(volume);
            soundtrackSource.volume = volume;
            yield return new WaitForFixedUpdate();
        }

        musicSource.clip = music;
        musicSource.Play();

        ts = new TimeSystem();
        ts.StartTimer(duration / 2);
        while (!ts.HaveCompletedTimer())
        {
            float volume = Mathf.Lerp(0, _musicVolume, ts.GetPercent());
            Debug.Log(volume);
            musicSource.volume = volume;
            yield return new WaitForFixedUpdate();
        }

        musicSource.volume = _musicVolume;
        yield return null;
    }
    public void PlaySound(string clipName, Vector3 position, Distance soundDistance)
    {
        AudioSource audioSource = null;
        AudioClip audioClip = null;

        foreach (AudioSource source in sfxSources)
        {
            if (!source.isPlaying)
            {
                audioSource = source;
                break;
            }
        }

        if (audioSource == null)
        {
            return;
        }

        foreach (AudioClip clip in SfxList)
        {
            if (clip.name == clipName)
            {
                audioClip = clip;
                break;
            }
        }

        if (audioClip == null)
        {
            return;
        }

        audioSource.transform.position = position;


        audioSource.spatialBlend = 1f;
        audioSource.minDistance = SetObjectMinDistance (soundDistance);
        audioSource.maxDistance = SetObjectMaxDistance (soundDistance);

        audioSource.clip = audioClip;
        audioSource.volume = _sfxVolume;
        audioSource.Play();
    }

    private float SetObjectMinDistance(Distance soundDistance)
    {
        switch (soundDistance)
        {
            case Distance.Far: return 0f;
            case Distance.Medium: return 0f;
            case Distance.Close: return 0f;
            case Distance.Infiny: return 0f;
            default: return 0f;
        }
    }
    private float SetObjectMaxDistance(Distance soundDistance)
    {
        switch (soundDistance)
        {
            case Distance.Far: return 10f;
            case Distance.Medium: return 10f;
            case Distance.Close: return 10f;
            case Distance.Infiny: return 10000f;
            default: return 0f;
        }
    }

    private void OnSfxTest1()
    {
        SoundSystem.Instance.PlaySound("quack", new Vector3(5f, 0, 0f), Distance.Far);
    }
    private void OnSfxTest2()
    {
        SoundSystem.Instance.PlaySound("quack", new Vector3(20f, 0, 0f), Distance.Medium);
    }
    private void OnSfxTest3()
    {
        SoundSystem.Instance.PlaySound("quack", new Vector3(45f, 0, 0f), Distance.Close);
    }
    private void OnSfxTest4()
    {
        SoundSystem.Instance.PlaySound("qu4ck", new Vector3(5f, 0, 0f), Distance.Far);
    }
    private void OnSfxTest5()
    {
        SoundSystem.Instance.PlaySound("qu4ck", new Vector3(10f, 0, 0f), Distance.Medium);
    }
    private void OnSfxTest6()
    {
        SoundSystem.Instance.PlaySound("qu4ck", new Vector3(60f, 0, 0f), Distance.Close);
    }
    private void OnBgmTest()
    {
        SoundSystem.Instance.PlayMusic("rr");
    }

    public void SetSfxVolume(float value)
    {
        _sfxVolume = value;
        SavingLocal.Instance.LocalSave.SettingsData.SetSFXVolume(_sfxVolume);
    }
    public void SetMusicVolume(float value)
    {
        _musicVolume = value;
        ambientSource.volume = _musicVolume * ambientVolumeRatio;
        UpdateMusicVolume();
        SavingLocal.Instance.LocalSave.SettingsData.SetMusicVolume(_musicVolume);
    }
    private void UpdateMusicVolume()
    {
        soundtrackSource.volume = _musicVolume;
    }
}

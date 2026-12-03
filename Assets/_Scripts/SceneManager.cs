using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;
using UnityEngine.SceneManagement;

[System.Serializable]
public struct SceneSetup
{
    [SerializeField] private string _sceneName;
    [SerializeField] private bool _requiresUI;

    public string SceneName { get => _sceneName; set => _sceneName = value; }
    public bool RequiresUI { get => _requiresUI; set => _requiresUI = value; }
}

public class SceneManager : MonoBehaviour
{
    private static SceneManager _instance;
    private System.Action<float> _onProgressUpdated;

    public static SceneManager Instance { get => _instance; private set => _instance = value; }
    public System.Action<float> OnProgressUpdated { get => _onProgressUpdated; set => _onProgressUpdated = value; }

    [Header("System Scenes")]
    [SerializeField] private string _sceneStart = "Scene_MainMenu";
    [SerializeField] private string _sceneLoading = "Scene_Loading";
    [SerializeField] private string _sceneUI = "Scene_UI";

    [Header("Game Entry Scenes")]
    [SerializeField] private string _tutorialSceneName = "Jail_2";
    [SerializeField] private string _citySceneName = "Map_2_Bis";

    [Header("Levels Configuration")]
    [SerializeField] private string _firstSceneToLoad = "Scene_MainMenu";
    [SerializeField] private List<SceneSetup> _gameLevels = new List<SceneSetup>();

    private bool _isTransitioning = false;
    private Dictionary<string, SceneSetup> _levelConfigDict = new Dictionary<string, SceneSetup>();

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        foreach (var level in _gameLevels)
        {
            if (!_levelConfigDict.ContainsKey(level.SceneName))
            {
                _levelConfigDict.Add(level.SceneName, level);
            }
        }
    }

    private void Start()
    {
        bool onlyPersistentLoaded = true;

        for (int i = 0; i < UnitySceneManager.sceneCount; i++)
        {
            var scene = UnitySceneManager.GetSceneAt(i);
            if (scene.isLoaded && scene.name != _sceneStart)
            {
                onlyPersistentLoaded = false;
                break;
            }
        }

        if (onlyPersistentLoaded && !string.IsNullOrEmpty(_firstSceneToLoad))
        {
            LoadByName(_firstSceneToLoad);
        }
    }

    public void LoadByName(string targetSceneName)
    {
        if (string.IsNullOrEmpty(targetSceneName)) return;

        if (!_isTransitioning)
        {
            StartCoroutine(TransitionRoutine(targetSceneName));
        }
    }

    private IEnumerator TransitionRoutine(string targetSceneName)
    {
        _isTransitioning = true;

        _levelConfigDict.TryGetValue(targetSceneName, out SceneSetup setup);

        _onProgressUpdated?.Invoke(0f);
        yield return LoadSceneAdditively(_sceneLoading, true);

        List<string> scenesToUnload = new List<string>();
        for (int i = 0; i < UnitySceneManager.sceneCount; i++)
        {
            var scene = UnitySceneManager.GetSceneAt(i);
            if (scene.isLoaded && scene.name != _sceneStart && scene.name != _sceneLoading)
            {
                scenesToUnload.Add(scene.name);
            }
        }

        foreach (var sceneName in scenesToUnload)
        {
            var unloadOp = UnitySceneManager.UnloadSceneAsync(sceneName);
            while (unloadOp != null && !unloadOp.isDone) yield return null;
        }

        yield return Resources.UnloadUnusedAssets();
        yield return LoadSceneAdditively(targetSceneName, true, true);

        if (setup.RequiresUI)
        {
            yield return LoadSceneAdditively(_sceneUI, false);
        }

        var loadingScene = UnitySceneManager.GetSceneByName(_sceneLoading);
        if (loadingScene.IsValid() && loadingScene.isLoaded)
        {
            yield return UnitySceneManager.UnloadSceneAsync(_sceneLoading);
        }

        _isTransitioning = false;
    }

    private IEnumerator LoadSceneAdditively(string sceneName, bool setAsActive, bool trackProgress = false)
    {
        var scene = UnitySceneManager.GetSceneByName(sceneName);
        if (!scene.IsValid() || !scene.isLoaded)
        {
            var loadOp = UnitySceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            while (loadOp != null && !loadOp.isDone)
            {
                if (trackProgress) _onProgressUpdated?.Invoke(Mathf.Clamp01(loadOp.progress / 0.9f));
                yield return null;
            }
            scene = UnitySceneManager.GetSceneByName(sceneName);
        }
        if (setAsActive && scene.IsValid() && scene.isLoaded) UnitySceneManager.SetActiveScene(scene);
    }

    public void LoadGame()
    {
        if (SavingLocal.Instance == null || SavingLocal.Instance.LocalSave == null)
        {
            Debug.LogWarning("SceneManager : SavingLocal introuvable, chargement de la scène tuto par défaut.");
            LoadByName(_tutorialSceneName);
            return;
        }

        bool haveFinishTuto = SavingLocal.Instance.LocalSave.LarronData.HaveFinishTuto;

        if (haveFinishTuto)
        {
            LoadByName(_citySceneName);
        }
        else
        {
            LoadByName(_tutorialSceneName);
        }
    }
}
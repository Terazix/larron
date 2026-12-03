using UnityEngine;

public class SavingLocal : MonoBehaviour
{
    static SavingLocal _instance;

    [SerializeField] TemplateLocalSave _localSave;
    string _fileName = "Data";

    [SerializeField] float _timeBetweenEachSave = 60f;
    TimeSystem _timeSystem;

    public static SavingLocal Instance {  get { return _instance; } }
    public TemplateLocalSave LocalSave { get { return _localSave; } }

    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        LoadData();
        _timeSystem = new TimeSystem();
        _timeSystem.StartTimer(_timeBetweenEachSave);

        //Time.timeScale = 2f;
    }

    public void FixedUpdate()
    {
        if (_timeSystem.HaveCompletedTimer())
        {
            SaveLocalData();
            _timeSystem.StartTimer(_timeBetweenEachSave);
        }
    }

    public void SaveLocalData()
    {
        JsonManager.Save(_fileName, _localSave);
        Debug.Log("Data Saved");
    }

    void LoadData()
    {
        if (JsonManager.HaveJson(_fileName))
        {
            Debug.Log("Load Data");
            _localSave = JsonManager.Load<TemplateLocalSave>(_fileName);
        }
        else
        {
            Debug.Log("Create Data");
            _localSave = new TemplateLocalSave();
            SaveLocalData();
        }
    }

    public void ResetData()
    {
        Debug.Log("Reset Data");
        _localSave = new TemplateLocalSave();
        SaveLocalData();
    }
}

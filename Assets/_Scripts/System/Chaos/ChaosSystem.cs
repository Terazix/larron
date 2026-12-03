using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum Enum_MaxChaosPoint
{
    VILLAGE = 100,
    MARCHE = 250,
    CHATEAU = 500
}

public class ChaosSystem : MonoBehaviour
{
    private int _currentChaos;
    [SerializeField] private int _maxChaos = 100;

    private float _lastActionTime;
    [SerializeField] private float _decayDelay = 30f;
    private float _decayTimer;
    [SerializeField] private float _decayInterval = 5f;
        
    private int _score;

    [SerializeField] GameObject _chaosPoint;

    private Slider _slider;
    public RectTransform SliderPosition => (RectTransform)_slider.transform;

    static ChaosSystem _instance;
    public static ChaosSystem Instance => _instance;

    [Header("Dialogues")]
    [SerializeField] private TriggerDialogue_Condition _UnlockSkill1;
    [SerializeField] private TriggerDialogue_Condition _UnlockSkill2;
    [SerializeField] private GameObject _playerController;

    private void Awake()
    {
        _instance = this;
    }

    private void Start()
    {
        _currentChaos = SavingLocal.Instance.LocalSave.LarronData.ChaosPoint;
        _maxChaos = SavingLocal.Instance.LocalSave.LarronData.MaxChaosPoint;
        _score = SavingLocal.Instance.LocalSave.LarronData.Score;
    }

    public void SetSlider(Slider s) { _slider = s; }

    public int GetCurrentChaos()
    {
        return _currentChaos;
    }

    public int GetMaxChaos()
    {
        return _maxChaos;
    }

    public int GetScore()
    {
        return _score;
    }

    public void AddPoints(int amount)
    {
        _lastActionTime = _decayDelay;

        if (_maxChaos >= (int)Enum_MaxChaosPoint.CHATEAU && _currentChaos >= _maxChaos)
        {
            _score += amount;
            return;
        }

        SetCurrentChaos(_currentChaos + amount);

        CheckMaxThreshold();
    }

    public void TriggerAction(ChaosAction action)
    {
        int points = GetPoints(action);
        AddPoints(points);
        _decayTimer = _decayInterval;
    }

    public void TriggerAction(int points)
    {
        AddPoints(points);
        _decayTimer = _decayInterval;
    }

    private int GetPoints(ChaosAction action)
    {
        switch (action)
        {   // Basic Action

            case ChaosAction.BreakObject: return 3;             // PLACED
            case ChaosAction.DestroyCrops: return 3;            // PLACED
            case ChaosAction.ChickenSpawn: return 5;            // PLACED
            case ChaosAction.VillagerFall: return 3;            // PLACED
            case ChaosAction.Fusion: return 8;                  // PLACED
            case ChaosAction.LarronChest: return 20;            // PLACED
            case ChaosAction.PerfectThrow: return 1;            // PLACED

            // Bonus Action

            case ChaosAction.ThrowObjectOnVillager: return 3;   // PLACED
            case ChaosAction.ActiveTrap: return 3;              // PLACED
            case ChaosAction.ThrowMoney: return 10;             // PLACED
            case ChaosAction.CreateDecal: return 2;             // PLACED

            // BONUS SCORE

            case ChaosAction.Bonus1: return 1;                  //
            case ChaosAction.Bonus2: return 2;                  //
            case ChaosAction.Bonus3: return 3;                  //

            // case ChaosAction.BellRun: return 1;
            // case ChaosAction.BreakVase: return 1;
            //case ChaosAction.BananaSlip: return 10;           
            //case ChaosAction.VillagerWalkOnRake: return 10;   
            // case ChaosAction.ThrowChickenOnVillager: return 10;
            // case ChaosAction.ThrowChickenOnCrops: return 10;
            //case ChaosAction.ScareVillager: return 10;
            // case ChaosAction.HideObject: return 10;
            // case ChaosAction.HideInBush: return 10;
            // case ChaosAction.MakeVillagerDrink: return 10;
            // case ChaosAction.BlindVillager: return 10;

            // case ChaosAction.Explosion: return 100;
            // case ChaosAction.EscapePrison: return 100;
            // case ChaosAction.PushCart: return 100;
            //case ChaosAction.FreeChicken: return 5;

            default: return 0;
        }
    }

    private void FixedUpdate()
    {
        HandleDecay();
    }

    private void HandleDecay()
    {
        if (_lastActionTime > 0)
        {
            _lastActionTime -= Time.deltaTime;
        }
        else
        {
            if (_currentChaos > 0)
            {
                _decayTimer -= Time.deltaTime;
            }

            if (_decayTimer <= 0f)
            {
                _decayTimer = _decayInterval;

                if (_currentChaos > 0)
                {
                    if (_score > 0)
                        SetScore(_score - 1);
                    else
                        SetCurrentChaos(_currentChaos - 1);
                }
            }
        }
    }

    private void CheckMaxThreshold()
    {
        if (_maxChaos == (int)Enum_MaxChaosPoint.VILLAGE && _currentChaos >= (int)Enum_MaxChaosPoint.VILLAGE)
        {
            _maxChaos = (int)Enum_MaxChaosPoint.MARCHE;


            //Appel dialogue

            //Effect dialogue
            //Save climb true
            //Save maxchaospoint = 250
            _UnlockSkill1.TryTriggerDialogue(_playerController);

            _playerController.GetComponent<PlayerMovement>().UnlockClimb();
            AllSuccess.Instance?.AddCounter(EnumSuccess.TERREUR_DU_VILLAGE);

        }
        else if (_maxChaos == (int)Enum_MaxChaosPoint.MARCHE && _currentChaos >= (int)Enum_MaxChaosPoint.MARCHE)
        {
            _maxChaos = (int)Enum_MaxChaosPoint.CHATEAU;

            // TODO Cedric
            // Unlock MovableObject

            //Save movable true
            //Save maxchaospoint = 500
            
            _UnlockSkill2.TryTriggerDialogue(_playerController);

            _playerController.GetComponent<PlayerInteractions>().UnlockPush();
            AllSuccess.Instance?.AddCounter(EnumSuccess.TERREUR_DU_MARCHE);

        }

        SavingLocal.Instance.LocalSave.LarronData.SetMaxChaosPoint(_maxChaos);

        if (_currentChaos > _maxChaos)
        {
            SetCurrentChaos(_maxChaos);
        }
    }

    public void SetCurrentChaos(int newChaos)
    {
        _currentChaos = Mathf.Clamp(newChaos, 0, _maxChaos);

        SavingLocal.Instance.LocalSave.LarronData.SetChaosPoint(_currentChaos);
    }

    public void SetScore(int newScore)
    {
        _score = newScore;

        SavingLocal.Instance.LocalSave.LarronData.SetScore(_score);
    }

    public void CreateChaosPoint(ChaosAction chaosAction, Transform transformPos)
    {
        int nbPoints = GetPoints(chaosAction);


        for (int i = 0; i < nbPoints; i++)
        {
            float rdm = Random.Range(-0.1f, 0.1f);
            Instantiate(_chaosPoint, new Vector3(transformPos.position.x + rdm, transformPos.position.y + 0.01f * i, transformPos.position.z + rdm), transformPos.rotation);
        } 
    }

    public void CreateChaosPoint(ChaosAction chaosAction, Vector3 pos)
    {
        int nbPoints = GetPoints(chaosAction);


        for (int i = 0; i < nbPoints; i++)
        {
            float rdm = Random.Range(-0.1f, 0.1f);
            Instantiate(_chaosPoint, new Vector3(pos.x + rdm, pos.y + 0.01f * i, pos.z + rdm), Quaternion.identity);
        }
    }

    public void CreateDelayChaosPoint(ChaosAction chaosAction, Vector3 pos, float delay)
    {
        StartCoroutine(CreateDelay(chaosAction, pos, delay));
    }

    IEnumerator CreateDelay(ChaosAction chaosAction, Vector3 pos, float delay)
    {
        int nbPoints = GetPoints(chaosAction);

        yield return new WaitForSeconds(delay);

        for (int i = 0; i < nbPoints; i++)
        {
            float rdm = Random.Range(-0.1f, 0.1f);
            Instantiate(_chaosPoint, new Vector3(pos.x + rdm, pos.y + 0.01f * i, pos.z + rdm), Quaternion.identity);
        }
    }
}
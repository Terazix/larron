using System.Collections;
using System.Threading.Tasks;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum Enum_Cage
{
    Village, Market
}

public class Cage : MonoBehaviour
{
    [Header("Cage Settings")]
    Vector3 _startPosition;
    Quaternion _startRotation;
    [SerializeField] Enum_Cage _cage;
    [SerializeField] Animator _animator;
    [SerializeField] CinemachineImpulseSource _impulseSource;
    string _areaName;
    string _nextAreaName;

    [Header("")]
    [SerializeField] Image _blackScreen;
    [SerializeField] float _blackScreenTime = 4f;
    [SerializeField] float _blackScreenRemoveTime = 0.5f;
    [SerializeField] GameObject _tutoCage;

    [Header("Explosion")]
    [SerializeField] Rigidbody _rb;
    [SerializeField] int _powerLinear = 100;
    [SerializeField] int _angularVelocity = 100;

    [Header("Larron Settings")]
    [SerializeField] GameObject _larron;
    [SerializeField] Transform _spawnLarron;
    [SerializeField] PlayerSpinMove _spinAction;
    [SerializeField] PlayerMovement _moveAction;

    [Header("Event")]
    [SerializeField] UnityEvent _onEscape = new UnityEvent();
    public UnityEvent OnEscape => _onEscape;
    [SerializeField] UnityEvent _onCage = new UnityEvent();
    public UnityEvent OnCage => _onCage;


    UnityEvent _onExitCage = new UnityEvent();
    public UnityEvent OnExitCage => _onExitCage;

    [Header("Escape")]
    [SerializeField] int _countToBreak = 10;
    [SerializeField] int _countToEscape = 1;
    [SerializeField] int _currentCount = 0;

    private void Start()
    {
        _startPosition = transform.position;
        _startRotation = transform.rotation;
        _areaName = _cage == Enum_Cage.Village ? "CageVillage" : "CageMarket";
        _nextAreaName = _cage == Enum_Cage.Village ? "Village" : "Market";

        if (SavingLocal.Instance.LocalSave.LarronData.AreaLarron == _areaName)
        {
            EnterCage();
            return;
        }
        
        //ActiveCage();
    }

    private void FixedUpdate()
    {
        //if(_spinAction.isInCage) 
        //    _larron.transform.position = _spawnLarron.position;
    }

    public void ActiveCage()
    {
        _moveAction.CanMove = false;
        _spinAction.SetCaptured(true);
        _spinAction.SetCurrentCage(this);
        StartCoroutine(LaunchBlackScreen());
        _spinAction.InputActions.Player.Attack.started += OnSpinEscape;
    }

    public void EscapePNJ()
    {
        _moveAction.CanMove = true;
        _spinAction.SetCaptured(false);
        _spinAction.SetCurrentCage(null);
        _spinAction.InputActions.Player.Attack.started -= OnSpinEscape;
        StopAllCoroutines();
        StartCoroutine(RemoveBlackScreen());

        OnEscape?.Invoke();

        _spinAction.SetInCage(false);
    }

    public void EnterCage()
    {
        ResetCage();
        _moveAction.CanMove = false;
        _spinAction.SetCaptured(false);
        _spinAction.SetInCage(true);
        _spinAction.SetCurrentCage(this);
        _spinAction.InputActions.Player.Attack.started -= OnSpinEscape;
        _spinAction.InputActions.Player.Attack.started += OnSpinCage;

        _larron.transform.position = _spawnLarron.position;

        _tutoCage.SetActive(true);

        SavingLocal.Instance?.LocalSave.LarronData.SetAreaLarron(_areaName); // 1 TODO Diego remove comment
        SavingLocal.Instance?.SaveLocalData();
    }

    public void OnSpinEscape(InputAction.CallbackContext context)
    {
        OnEscapePNJ();
    }
    public void OnEscapePNJ()
    {
        _currentCount++;
        _impulseSource.GenerateImpulse();

        if (_countToEscape <= _currentCount)
        {
            EscapePNJ();
            return;
        }
    }
    public void SpinCage()
    {
        _currentCount++;
        _impulseSource.GenerateImpulse();

        if (_countToBreak <= _currentCount)
        {
            ExitCage();
            return;
        }

        _animator.SetTrigger("Hit");
    }

    public void OnSpinCage(InputAction.CallbackContext context)
    {
        SpinCage();
    }

    public void ExitCage()
    {
        _moveAction.CanMove = true;
        _spinAction.SetInCage(false);
        _spinAction.SetCurrentCage(null);
        _spinAction.InputActions.Player.Attack.started -= OnSpinCage;
        _rb.AddForce(new Vector3(0, _powerLinear, 0));

        int rndAngularForce = Random.Range(0, _angularVelocity);
        _rb.angularVelocity = new Vector3(rndAngularForce, 0, rndAngularForce - _angularVelocity);

        _animator.SetTrigger("Disappear");

        OnExitCage?.Invoke();

        _tutoCage.SetActive(false);

        AllSuccess.Instance?.AddCounter(EnumSuccess.PRISON_CASSE);

        SavingLocal.Instance.LocalSave.LarronData.SetAreaLarron(_nextAreaName);
        SavingLocal.Instance.SaveLocalData();
    }
    private void ResetCage()
    {
        _animator.SetTrigger("Restore");

        transform.position = _startPosition;
        transform.rotation = _startRotation;

        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        _currentCount = 0;
    }

    IEnumerator LaunchBlackScreen()
    {
        TimeSystem ts = new TimeSystem();
        ts.StartTimer(_blackScreenTime);
        while (!ts.HaveCompletedTimer())
        {
            float alphaValue = Mathf.Lerp(0,1,ts.GetPercent());
            _blackScreen.color = new Color(0,0,0,alphaValue);
            yield return new WaitForFixedUpdate();
        }

        _blackScreen.color = new Color(0, 0, 0, 1);
        OnCage?.Invoke();
        EnterCage();
        yield return new WaitForFixedUpdate();
        StartCoroutine(RemoveBlackScreen());
    }

    IEnumerator RemoveBlackScreen()
    {
        TimeSystem ts = new TimeSystem();
        float alphaStart = _blackScreen.color.a;
        ts.StartTimer(_blackScreenRemoveTime);
        while (!ts.HaveCompletedTimer())
        {
            float alphaValue = Mathf.Lerp(alphaStart, 0, ts.GetPercent());
            _blackScreen.color = new Color(0, 0, 0, alphaValue);
            yield return new WaitForFixedUpdate();
        }

        _blackScreen.color = new Color(0, 0, 0, 0);
        yield return new WaitForFixedUpdate();
    }
}

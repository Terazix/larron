
using UnityEngine;

public class PnjInteractBrain : PnjBrain
{
    [Header("PnjInteract")]
    [SerializeField] private Collider _pnjCollider; 
    [SerializeField] private bool _fall; // TODO Diego Debug

    private bool _canPassToPrevious = false;

    private IAState _previousState = null;
    private Mode _previousMode = null;

    private TimeSystem _invincibility = new();

    public IAState PreviousState => _previousState;
    public Mode PreviousMode => _previousMode;

    public bool Fall => _fall;
    public bool CanPassToPrevious => _canPassToPrevious;


    protected override void Awake()
    {
        base.Awake();

        _invincibility.InitTimer(4f);

        PNJ_CanFall canFall = new();

        Transition transition = new(0);

        Condition condition1 = new();
        condition1.AddOperation(canFall, OPERATION_HFSM.NULL);

        transition.AddCondition(condition1);

        AddModeTransition<InteractMode>(transition);
    }

    private void FixedUpdate()
    {
        if (_invincibility.HaveStartTimer() == false) return;

        if (_invincibility.HaveCompletedTimer())
        {
            _invincibility.StopTimer();

            _pnjCollider.isTrigger = false;
        }
    }

    public void PnjFall()
    {
        AnimatorControler.ClearEvent();

        AnimatorControler.AddEvent(() =>
        {
            SetCanPassToPrevious(true);
            SetFall(false);
        });

        AnimatorControler.ActiveParameters("Fall");

        _pnjCollider.isTrigger = true;

        ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.VillagerFall, transform);

        _invincibility.StartTimer();
    }

    public void SetFall(bool value)
    {
        if (value && _pnjCollider.isTrigger) return;

        if (_currentMode is SecurityMode) return;

        if(value)
            SoundSystem.Instance.PlaySound("Homme_frappé2", transform.position, SoundSystem.Distance.Close);

        _fall = value;
    }

    public void SetCanPassToPrevious(bool value)
    {

        _canPassToPrevious = value;
    }

    public void ClearPrevious()
    {
        _previousMode = null;
        _previousState = null;
    }    



    /// Override Arch IA

    public override void TryGlobalTransition()
    {
        if (_currentMode is SecurityMode)
        {
            return;
        }

        if (_currentMode.GetType() == typeof(InteractMode))
            return;
    
        base.TryGlobalTransition();
    }

    public override void ChangeMode(Mode mode)
    {
        if(mode.GetType() == typeof(InteractMode))
        {
            _previousMode = _currentMode;
            _previousState = _currentMode.CurrentState;
        }
        else if(_currentMode.GetType() == typeof(InteractMode))
        {
            _previousMode.SetCurrentState(_currentMode.CurrentState);
            _currentMode = _previousMode;

            _currentMode.ChangeState(_previousState);

            ClearPrevious();
            return;
        }

        base.ChangeMode(mode);
    }

    private void OnCollisionEnter(Collision collision)
    {
        collision.gameObject.GetComponent<I_Trap>()?.TrapEffect();
        
        if(collision.gameObject.GetComponent<I_Trap>()?.GetTrapEffect == TrapEffectType.Fall)
        {
            SetFall(true);
        }
        
    }
}

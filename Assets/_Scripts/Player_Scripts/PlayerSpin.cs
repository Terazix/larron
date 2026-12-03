using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class PlayerSpinMove : MonoBehaviour
{
    [SerializeField] private BoxCollider tailCollider;
    [SerializeField] private VisualEffect spinVfx;
    [SerializeField] private PlayerAnimation _playerAnimation;

    [SerializeField] private float _shakeThreshold = 0.5f;
    [SerializeField] private float _shakeCooldown = 0.1f;
    [SerializeField] private PlayerMovement _moveAction;
    [SerializeField] private bool _isInCage;
    [SerializeField] private Cage _currentCage;

    public bool isInCage => _isInCage;
    [SerializeField] private bool _isCaptured;
    private int _captureCount;
    [SerializeField] private int _captureEscapeCount = 1;
    public void SetInCage(bool value)
    {
        _isInCage = value;
    }
    public void SetCurrentCage(Cage cage)
    {
        _currentCage = cage;
    }
    public void SetCaptured(bool value)
    {
        _isCaptured = value;
    }

    private float _lastShakeTime;

    private InputSystem_Actions _inputActions;
    private bool _spinning = false;
    public bool CanSpin { get; set; } = true;
    public bool InteractCanSpin { get; set; } = true;

    public InputSystem_Actions InputActions { get { return _inputActions; } }

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        if (Accelerometer.current != null)
            InputSystem.EnableDevice(Accelerometer.current);
        _inputActions.Player.Enable();
        _inputActions.Player.Attack.started += OnAttack;
    }

    private void OnDisable()
    {
        _inputActions.Player.Attack.started -= OnAttack;
        _inputActions.Player.Disable();
    }

    private void OnAttack(InputAction.CallbackContext context)
    {
        Attack();
    }

    private void Attack()
    {
        if (!_spinning && !_moveAction.Climbing && CanSpin && InteractCanSpin)
        {
            _spinning = true;
            _playerAnimation.AnimEvent.SetAnimEvent(StopSpin);
            _playerAnimation.Spin();
            spinVfx.Play();

            string nameSound = SoundSystem.Instance.GetRandomClip(new List<string>() { "Larron_spin1", "Larron_spin2", "Larron_spin3" });

            SoundSystem.Instance.PlaySound(nameSound,transform.position, SoundSystem.Distance.Infiny);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!_spinning)
            return;

        if (other.TryGetComponent(out PnjInteractBrain PIB))
        {
            PIB.SetFall(true); 
            AllSuccess.Instance?.AddCounter(EnumSuccess.LE_BALAYEUR);
        }

        other.GetComponent<Object_BreakableBehaviour>()?.BreakObject();
        other.GetComponent<TrashCan>()?.Hit();
        other.GetComponent<Fence>()?.BreakFence();
    }

    void OnTriggerStay(Collider other)
    {
        if (!_spinning)
            return;

        other.GetComponent<Plantation>()?.Ransack();
    }

    private void StopSpin()
    {
        _spinning = false;
    }

    private void Update()
    {
        DetectShake();
        if (_moveAction.Falling)
        {
            CanSpin = false;
            _spinning = false;
        }
        else
        {
            CanSpin = true;
        }
    }

    private void DetectShake()
    {
        if (Time.time - _lastShakeTime < _shakeCooldown)
            return;

        if (Accelerometer.current == null)
            return;

        Vector3 accel = Accelerometer.current.acceleration.ReadValue();

        if (accel.magnitude > 1.2f)
        {
            _lastShakeTime = Time.time;

            if (_isCaptured)
            {
                _currentCage?.OnEscapePNJ();
            }

            if (_isInCage)
            {
                _currentCage?.SpinCage();
            }

            Attack();
        }
    }
}

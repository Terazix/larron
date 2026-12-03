using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerInteractions : MonoBehaviour
{
    [SerializeField] private Transform objectLock;
    [SerializeField] private LaunchSlider launchSlider;
    [SerializeField] private BoxCollider mainCollider;
    [SerializeField] private BoxCollider interactCollider;
    [SerializeField] private MimiqueController _mimiqueController;
  
    private InputSystem_Actions _inputActions;
    private IInteractable _availableInteract;
    private InteractType _holdMask = InteractType.Carry;
    [SerializeField] private Holdable _heldItem;
    private float _holdTime = 0;
    private bool _holdingItem = false;
    private PlayerMovement _playerMovement;
    private PlayerAnimation _playerAnimation;
    [SerializeField] private PlayerSpinMove _playerSpin;

    private bool _isCatch = false;
    
    public Holdable HoldObj => _heldItem;
    public bool HaveObj => _heldItem.IsUnityNull() == false;
    public bool CanInteract { get; set; } = true;

    public bool IsCatch => _isCatch;

    public Transform LarronTransform => mainCollider.transform;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _playerMovement = transform.GetComponent<PlayerMovement>();
        _playerAnimation = transform.GetComponent<PlayerAnimation>();
        launchSlider.FailedLaunch = () => Throw(_playerAnimation.FailedThrow);
        Grabable grabable = LarronTransform.GetComponent<Grabable>();
        grabable.GrabbedAction = Grabbed;
        grabable.UngrabbedAction = Ungrabbed;
    }

    private void Start()
    {
        if (SavingLocal.Instance.LocalSave.LarronData.CanMoveObject)
            UnlockPush();
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.Interact.started += OnInteract;
        _inputActions.Player.Interact.performed += OnInteract;
        _inputActions.Player.Interact.canceled += OnInteract;
    }

    private void OnDisable()
    {
        _inputActions.Player.Interact.started -= OnInteract;
        _inputActions.Player.Interact.performed -= OnInteract;
        _inputActions.Player.Interact.canceled -= OnInteract;
        _inputActions.Player.Disable();
    }

    public void LooseObj()
    {
        if (_heldItem == null) return;

        Destroy(_heldItem.Self);
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (!CanInteract)
            return;

        if (context.started && _heldItem?.InteractType == InteractType.Carry)
        {
            _playerAnimation.Throw();
            launchSlider.StartLaunch();
            _playerMovement.CanMove = false;
            _playerMovement.CanClimb = false;
        }

        if (!context.canceled)
            return;

        Debug.Log("salope");
        if (_heldItem != null)
        {
            CanInteract = false;
            _holdTime = launchSlider.StopLaunch();
            if (_holdTime >= 0.86f)
            {
                Throw(_playerAnimation.PerfectThrow);
                _mimiqueController.TriggerMimique(MimiqueType.Perfect);
            }
            else
                Throw(_playerAnimation.StopThrow);
        }
        else if (_availableInteract != null)
        {
            if ((_availableInteract.InteractType & _holdMask) > 0)
            {
                _heldItem = (Holdable)_availableInteract;
                _playerMovement.CanMove = false;
                _playerAnimation.AnimEvent.SetAnimEvent(HeldInteract);
                _playerAnimation.AnimateHold(_heldItem.HoldType, true);
                _availableInteract = null;
                SoundSystem.Instance.PlaySound("Larron_attraper_objet", transform.position, SoundSystem.Distance.Infiny);
            }
            else if ((_availableInteract.InteractType & InteractType.Simple) > 0)
            {
                _availableInteract.Interact();
            }
            else
            {
                return;
            }
            CanInteract = false;
            _playerSpin.InteractCanSpin = false;
            _playerMovement.Climbing = false;
        }
    }

    public void Throw(Action throwType = null)
    {
        throwType?.Invoke();
        _playerMovement.CanMove = false;
        _playerMovement.CanClimb = false;
        _playerAnimation.ThrowStopBase();
    }

    public void HeldStopInteract()
    {
        if (_heldItem != null)
        {
            _heldItem.StopInteract(_holdTime, transform.forward);
            _heldItem = null;
        }
        _playerAnimation.ResetHoldAnim();
        _holdTime = 0f;
        _holdingItem = false;
        _playerMovement.CurrentItemType = HoldType.None;
        _playerMovement.CanClimb = true;
    }

    public void EndStopHeld()
    {
        EndHeld();
        _playerSpin.InteractCanSpin = true;
    }

    public void HeldInteract()
    {
        _heldItem.Interact(objectLock);
        _holdingItem = true;
        _playerMovement.CurrentItemType = _heldItem.HoldType;
        _playerMovement.CanClimb = false;
        _availableInteract = null;
    }

    public void EndHeld()
    {
        _playerMovement.CanMove = true; 
        CanInteract = true;
    }

    void OnTriggerEnter(Collider other)
    {
        IInteractable interactable;
        if(other.TryGetComponent(out interactable) && other.TryGetComponent(out Info_Object obj) && obj.HaveObj)
        {
            _availableInteract?.Outline?.DisableOutline();
            _availableInteract = interactable;
            _availableInteract.Outline?.EnableOutline();
        }
        else if(other.TryGetComponent(out interactable) && other.TryGetComponent(out Info_Object _obj) == false)
        {
            _availableInteract?.Outline?.DisableOutline();
            _availableInteract = interactable;
            _availableInteract.Outline?.EnableOutline();
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out _availableInteract))
        {
            _availableInteract.Outline?.DisableOutline();
        }
        _availableInteract = null;
    }

    void Update()
    {
        interactCollider.center = new Vector3(mainCollider.center.x, 
                                            mainCollider.center.y, 
                                            mainCollider.center.z + Vector3.Scale(mainCollider.bounds.extents, transform.forward).magnitude + interactCollider.bounds.extents.z);

        if (!_holdingItem)
            return;
        
        if (objectLock.childCount == 0)
        {
            _playerAnimation.AnimateHold(_heldItem.HoldType, false);
            _heldItem = null;
            HeldStopInteract();
        }
        if (_playerMovement.Falling)
        {
            _heldItem?.StopInteract(0, transform.forward);
            _playerAnimation.AnimateHold(_heldItem.HoldType, false);
            _playerMovement.CanClimb = true;
            _holdingItem = false;
            _playerMovement.CurrentItemType = HoldType.None;
            _playerSpin.InteractCanSpin = true;
            CanInteract = true;
            _heldItem = null;
            _playerAnimation.StopThrow();
            _playerAnimation.ThrowStopBase();
        }
    }

    private void Grabbed()
    {
        _playerAnimation.Catched = true;
        _heldItem?.StopInteract(0, transform.forward);

        if (_heldItem != null)
        {
            _playerAnimation.AnimateHold(_heldItem.HoldType, false);
        }

        _playerMovement.CurrentItemType = HoldType.None;
        _holdingItem = false;
        _heldItem = null;
        _playerSpin.InteractCanSpin = true;
        CanInteract = true;
        _playerMovement.CanClimb = true;
        _playerAnimation.LightItem = false;
        _playerAnimation.StopThrow();
        _playerAnimation.ThrowStopBase();
    }

    private void Ungrabbed()
    {
        _playerAnimation.Catched = false;
    }

    public void SetLarronCatch(bool value)
    {
        _isCatch = value;
    }
    public void UnlockPush()
    {
        _holdMask = InteractType.Carry | InteractType.Move;
    }
}
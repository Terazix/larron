using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float climbSpeed = 4f;
    [SerializeField] private float sprintThreshold = 0.8f;
    [SerializeField] private float rotationSpeed = 720f;

    [Header("Transforms")]
    [SerializeField] private Transform viewPoint;
    [SerializeField] private GameObject larron;

    [Header("Script")]
    [SerializeField] private MimiqueController mimiqueController;

    private InputSystem_Actions _inputActions;
    private Vector2 _moveInput;
    private BoxCollider _colliderLarron;
    private Rigidbody _rigidLarron;
    private PlayerAnimation _playerAnimation;
    private bool _wasFalling = false;
    private bool _unlockedClimb = false;

    public bool Climbing { get; set; } = false;
    public bool CanClimb { get; set; } = true;
    public HoldType CurrentItemType { get; set; } = HoldType.None;
    public bool CanMove { get; set; } = true;
    public bool Falling { get {
            if (_rigidLarron.isKinematic)
                return false;
            Vector3 rayOrigin = transform.position + new Vector3(0, _colliderLarron.center.y, 0);
            if (_rigidLarron.linearVelocity.y < -3f && !Physics.Raycast(rayOrigin, new Vector3(0, -0.5f, 0), 1f))
            {
                _playerAnimation.Falling = true;
                CanMove = false;
                _wasFalling = true;
                return _wasFalling;
            }
            else
            {
                if (_wasFalling){
                    _playerAnimation.AnimEvent.SetAnimEvent(() => { CanMove = true; _wasFalling = false; });
                            
                }
                _playerAnimation.Falling = false;
                return _wasFalling;
            }
        } 
    }


    private void Awake()
    {
        UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
        _inputActions = new InputSystem_Actions();
        _colliderLarron = larron.GetComponent<BoxCollider>();
        _rigidLarron = larron.GetComponent<Rigidbody>();
        _playerAnimation = transform.GetComponent<PlayerAnimation>();
    }

    private void Start()
    {
        _unlockedClimb = SavingLocal.Instance.LocalSave.LarronData.CanClimb;
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
        _inputActions.Player.Move.performed += OnMove;
        _inputActions.Player.Move.canceled += OnMove;
    }

    private void OnDisable()
    {
        _inputActions.Player.Move.performed -= OnMove;
        _inputActions.Player.Move.canceled -= OnMove;
        _inputActions.Player.Disable();
    }
    
    private void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        if (Falling || !CanMove || _moveInput.magnitude < 0.1f)
        {
            _playerAnimation.Running = false;
            _playerAnimation.Moving = false;
            return;
        }

        _playerAnimation.Moving = true;
        Vector3 movement = viewPoint.forward * _moveInput.y + viewPoint.right * _moveInput.x;
        movement.Normalize();
        movement = new Vector3(movement.x, 0f, movement.z);

        float speed = walkSpeed;
        if (_moveInput.magnitude >= sprintThreshold)
        {
            speed = sprintSpeed;
            _playerAnimation.Running = true;
        }
        else
        {
            _playerAnimation.Running = false;
        }
        
        movement *= speed * HoldTypeMoveMultiplier.GetMultiplier(CurrentItemType) * Time.deltaTime;

        RaycastHit hit;
        Vector3 direction = (transform.position + movement - transform.position).normalized;
        Vector3 rayOrigin = transform.position + (transform.forward * _colliderLarron.center.z) + Vector3.Scale(_colliderLarron.bounds.extents, direction);
        if (_unlockedClimb && CanClimb && Physics.Raycast(rayOrigin, direction, out hit, movement.magnitude))
        {
            if (hit.transform.GetComponent<Climbable>() != null)
            {
                Climbing = true;
                CanMove = false;
                _rigidLarron.isKinematic = true;
                _colliderLarron.isTrigger = true;
                _playerAnimation.AnimEvent.SetAnimEvent(() => {StartClimb(hit);});
                _playerAnimation.Climbing();
                SoundSystem.Instance.PlaySound("Larron_grimper", transform.position, SoundSystem.Distance.Infiny);
            }
            else
            {
                _rigidLarron.MovePosition(_rigidLarron.position + movement);
            }
        }
        else
        {
            _rigidLarron.MovePosition(_rigidLarron.position + movement);
        }
        if (!Climbing || !CanClimb)
        {
            _rigidLarron.isKinematic = false;
            _colliderLarron.isTrigger = false;
        }

        if (CurrentItemType != HoldType.SuperHeavy)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            larron.transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void StartClimb(RaycastHit hit)
    {
        _playerAnimation.AnimEvent.SetAnimEvent(EndClimb);
        StartCoroutine(Climb(hit));
    }

    private IEnumerator Climb(RaycastHit hit)
    {
        float duration = 0.10f / 0.6f;
        float elapsed = 0;
        Collider climbedCollider = hit.transform.GetComponent<BoxCollider>();
        Vector3 startPos = transform.position;
        Vector3 climbedColliderOffset = climbedCollider.bounds.center;
        Vector3 endPos = Vector3.Scale(climbedColliderOffset + climbedCollider.bounds.extents, new Vector3(0, 1, 0)) + Vector3.Scale(hit.point, new Vector3(1, 0, 1));
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            larron.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
        larron.transform.position = endPos;
    }

    private void EndClimb()
    {
        Climbing = false;
        CanMove = true;
        _rigidLarron.isKinematic = false;
        _colliderLarron.isTrigger = false;
    }

    public void UnlockClimb()
    {
        _unlockedClimb = true;
    }
}


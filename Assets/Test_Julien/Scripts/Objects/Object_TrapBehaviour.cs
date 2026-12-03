using System;
using UnityEngine;

public class Object_TrapBehaviour : MonoBehaviour, I_Trap
{
    [SerializeField] Dissolve _dissolve;

    [Header("Trap Trigger")]
    [SerializeField] private Collider _trapTriggerCollider;

    [Header("Trap Effect Type")]
    [SerializeField] private TrapEffectType _trapEffectType = TrapEffectType.None;

    [Header("Animator")]
    [SerializeField] private Animator _objectAnimator;
    [SerializeField] private string _trapTriggerName = "TrapTrigger";

    [Header("Particle Prefab")]
    [SerializeField] private GameObject _trapParticlePrefab;
    [SerializeField] private Vector3 _trapParticlePositionOffset;
    [SerializeField] private Vector3 _trapParticleRotationOffset;

    [Header("Trap Settings")]
    [SerializeField] private bool _canTrigger = true;
    [SerializeField] private bool _canTriggerMultipleTimes = false;
    [SerializeField] private bool _disableTrapAfterTrigger = true;
    [SerializeField] private bool _destroyTrapAfterTrigger = false;
    [SerializeField] private float _destroyDelay = 1f;

    // Est-ce que le piège a déjà été activé une première fois ?
    private bool _hasAlreadyTriggered;

    // Cible actuelle qui a déclenché le piège
    private GameObject _currentTarget;

    // Script qui reçoit l'effet du piège
    private I_TrapReceiver _currentTrapReceiver;

    // Event pour prévenir d'autres scripts qu'un piège a été activé
    // Exemple, compteur de point pour la barre de chaos plus tard
    public event Action<GameObject, TrapEffectType> OnTrapTriggered;

    private Object_SpecialEffect _specialEffect;

    public TrapEffectType GetTrapEffect => _trapEffectType;

    private void Awake()
    {
        _specialEffect = GetComponent<Object_SpecialEffect>();
    }

    public void SetCanTrigger(bool canTrigger)
    {
        _canTrigger = canTrigger;
    }

    public bool GetCanTrigger()
    {
        return _canTrigger;
    }

    public bool GetHasAlreadyTriggered()
    {
        return _hasAlreadyTriggered;
    }

    public GameObject GetCurrentTarget()
    {
        return _currentTarget;
    }

    public TrapEffectType GetTrapEffectType()
    {
        return _trapEffectType;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (CanTriggerTrap(other) == false)
        {
            return;
        }

        CacheTrapTarget(other);
        ExecuteTrap();
    }

    // Vérifie si le piège a le droit de s'activer
    private bool CanTriggerTrap(Collider other)
    {
        if (_canTrigger == false)
        {
            return false;
        }

        if (_canTriggerMultipleTimes == false && _hasAlreadyTriggered == true)
        {
            return false;
        }

        I_TrapReceiver trapReceiver = GetTrapReceiver(other);

        if (trapReceiver == null)
        {
            return false;
        }

        Collider receiverCollider = trapReceiver.GetTrapReceiverCollider();

        // Le piège ne s'active que si c'est bien le collider prévu
        if (receiverCollider != other)
        {
            return false;
        }
        return true;
    }

    // Stocke la cible et le receiver pour les utiliser ensuite
    private void CacheTrapTarget(Collider other)
    {
        _currentTrapReceiver = GetTrapReceiver(other);

        MonoBehaviour receiverBehaviour = _currentTrapReceiver as MonoBehaviour;

        if (receiverBehaviour != null)
        {
            _currentTarget = receiverBehaviour.gameObject;
        }
        else
        {
            _currentTarget = null;
        }
    }

    // Fonction principale : le piège se déclenche
    private void ExecuteTrap()
    {
        _hasAlreadyTriggered = true;

        TrapEffect();
        EffectAfterActivation();

        _specialEffect?.OnTrapTriggered(_currentTarget, _trapEffectType);

        ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.ActiveTrap, transform.position);
    }

    // =========================
    // I_Trap
    // =========================

    // Effet principal du piège
    public void TrapEffect()
    {
        PlayAnimatorTrigger(_trapTriggerName);
        SpawnTrapParticle();

        if (_currentTrapReceiver == null)
        {
            return;
        }

        // Envoie le type d'effet à la cible
        _currentTrapReceiver.ReceiveTrapEffect(_trapEffectType);

        // Event optionnel pour d'autres systèmes
        if (_currentTarget != null)
        {
            OnTrapTriggered?.Invoke(_currentTarget, _trapEffectType);
        }
    }

    // Comportement du piège après activation
    public void EffectAfterActivation()
    {
        if (_disableTrapAfterTrigger == true)
        {
            DisableTrap();
        }

        if (_destroyTrapAfterTrigger == true)
        {
            _dissolve?.DissolveObject();
            Destroy(gameObject, _destroyDelay);
        }
    }

    // =========================
    // UTILITAIRES
    // =========================

    // Récupère le receiver sur l'objet touché ou sur son parent
    private I_TrapReceiver GetTrapReceiver(Collider other)
    {
        return other.GetComponentInParent<I_TrapReceiver>();
    }

    // Désactive le piège sans le détruire
    private void DisableTrap()
    {
        _canTrigger = false;

        if (_trapTriggerCollider != null)
        {
            _trapTriggerCollider.enabled = false;
        }
    }

    // Lance un trigger Animator
    private void PlayAnimatorTrigger(string triggerName)
    {
        if (_objectAnimator == null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(triggerName))
        {
            return;
        }

        _objectAnimator.SetTrigger(triggerName);
    }

    // Spawn la particule du piège
    private void SpawnTrapParticle()
    {
        if (_trapParticlePrefab == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position + transform.TransformDirection(_trapParticlePositionOffset);
        Quaternion spawnRotation = transform.rotation * Quaternion.Euler(_trapParticleRotationOffset);

        Instantiate(_trapParticlePrefab, spawnPosition, spawnRotation);
    }
}
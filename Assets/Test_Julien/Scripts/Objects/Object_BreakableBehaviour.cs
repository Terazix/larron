using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Dissolve))]
public class Object_BreakableBehaviour : MonoBehaviour, I_Breakable
{
    [SerializeField] Dissolve _dissolve;

    [Header("Main References")]
    [SerializeField] private Info_Object _infoObject;     // Position de base pour le respawn
    [SerializeField] private Rigidbody _rigidbody;        // Gestion de la physique
    [SerializeField] private GameObject _visualRoot;      // Visuel à activer/désactiver
    [SerializeField] private Collider _collider;          // Collider à activer/désactiver

    [Header("Animator")]
    [SerializeField] private Animator _objectAnimator;
    [SerializeField] private string _impactTriggerName = "Impact";

    [Header("Impact Particle Prefab")]
    [SerializeField] private GameObject _impactParticlePrefab;
    [SerializeField] private Vector3 _impactParticlePositionOffset;
    [SerializeField] private Vector3 _impactParticleRotationOffset;

    [Header("Impact Spawn")]
    [SerializeField] private Instanciate_DataGameObject[] _spawnedObjectsOnImpact;

    [Header("Break Settings")]
    [SerializeField] private bool _canBreakOnImpact = true;
    [SerializeField] private bool _canBreakByDirectCall = true;

    [Header("Surface Alignment")]
    [SerializeField] private bool _alignSpawnedObjectsToImpactNormal = true;
    [SerializeField] private bool _alignImpactParticleToImpactNormal = true;

    [Header("Respawn")]
    [SerializeField] private bool _useRespawn = true;
    [SerializeField] private float _respawnDelay = 3f;

    // Event appelé quand l'objet se casse
    // Utile pour la barre de chaos par exemple, pour ajouter du score à chaque casse
    public event Action<Object_BreakableBehaviour> OnObjectBroken;

    private Coroutine _respawnCoroutine;
    private bool _canReceiveImpact;
    private bool _isBroken;

    private Object_SpecialEffect _specialEffect;
    private FusionIdentity _fusionIdentity;

    // Récupérer la normal du point d'impact pour orienter les particules, ou les morceaux qui spawn
    private Vector3 _lastImpactPoint;
    private Vector3 _lastImpactNormal = Vector3.up;

    private void Reset()
    {
        _infoObject = GetComponent<Info_Object>();
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
    }

    private void Awake()
    {
        if (_infoObject == null)
        {
            _infoObject = GetComponent<Info_Object>();
        }

        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        if (_collider == null)
        {
            _collider = GetComponent<Collider>();
        }

        _specialEffect = GetComponent<Object_SpecialEffect>();
        _fusionIdentity = GetComponent<FusionIdentity>();
    }

    // Active/désactive la possibilité de casser sur impact
    public void SetCanReceiveImpact(bool canReceiveImpact)
    {
        _canReceiveImpact = canReceiveImpact;
    }

    public bool GetCanReceiveImpact()
    {
        return _canReceiveImpact;
    }

    public bool GetIsBroken()
    {
        return _isBroken;
    }

    // =========================
    // ACTIONS PRINCIPALES
    // =========================

    public void ObjectImpact()
    {
        if (CanBreakFromImpact() == false)
        {
            return;
        }

        ExecuteBreak();
    }

    public void BreakObject()
    {
        if (CanBreakFromDirectCall() == false)
        {
            return;
        }
        _lastImpactPoint = transform.position;
        _lastImpactNormal = Vector3.up;

        ExecuteBreak();
    }

    // =========================
    // CONDITIONS
    // =========================

    private bool CanBreakFromImpact()
    {
        return _canBreakOnImpact == true && _canReceiveImpact == true;
    }

    private bool CanBreakFromDirectCall()
    {
        return _canBreakByDirectCall == true;
    }

    // =========================
    // COLLISION
    // =========================

    private void OnCollisionEnter(Collision collision)
    {
        if (_canReceiveImpact == false)
        {
            return;
        }

        if (ShouldIgnoreBreakBecauseFusionExists(collision) == true)
        {
            return;
        }

        SaveImpactData(collision);
        ObjectImpact();
    }

    private void SaveImpactData(Collision collision)
    {
        if (collision.contactCount <= 0)
        {
            _lastImpactPoint = transform.position;
            _lastImpactNormal = Vector3.up;
            return;
        }

        ContactPoint contact = collision.GetContact(0);

        _lastImpactPoint = contact.point;
        _lastImpactNormal = contact.normal.normalized;
    }

    // =========================
    // Comportement de la casse
    // =========================

    private void ExecuteBreak()
    {
        if (_isBroken == true)
        {
            return;
        }

        _canReceiveImpact = false;
        _isBroken = true;

        ResetPhysicsVelocity();

        // Animation + particule
        PlayAnimatorTrigger(_impactTriggerName);
        SpawnImpactParticle();

        // Spawn des morceaux
        SpawnImpactObjects();

        // Cache le visuel et desactive le collider
        SetObjectVisibleAndInteractive(false);

        // Notifie les autres systèmes
        OnObjectBroken?.Invoke(this);

        // Effet spécial si présent
        if (_specialEffect != null)
        {
            _specialEffect.OnBroken();
        }

        // Respawn optionnel
        if (_useRespawn == true)
        {
            StopRespawnCoroutine();
            _respawnCoroutine = StartCoroutine(RespawnObjectCoroutine());
        }

        ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.BreakObject, transform.position);
        AllSuccess.Instance?.AddCounter(EnumSuccess.LINK_SERAIT_FIERE);
    }

    // =========================
    // PHYSIQUE
    // =========================

    // Stop le mouvement de l'objet
    private void ResetPhysicsVelocity()
    {
        if (_rigidbody == null)
        {
            return;
        }

        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _rigidbody.Sleep();
    }

    // =========================
    // VFX
    // =========================

    private void SpawnImpactParticle()
    {
        SpawnPrefabWithOffsets(
            _impactParticlePrefab,
            _impactParticlePositionOffset,
            _impactParticleRotationOffset,
            _alignImpactParticleToImpactNormal
        );
    }

    private void SpawnImpactObjects()
    {
        if (_spawnedObjectsOnImpact == null)
        {
            return;
        }

        for (int i = 0; i < _spawnedObjectsOnImpact.Length; i++)
        {
            Instanciate_DataGameObject data = _spawnedObjectsOnImpact[i];

            if (data == null)
            {
                continue;
            }

            GameObject prefab = data.GetPrefab();

            if (prefab == null)
            {
                continue;
            }
            else if(prefab.name.Contains("Decal"))
            {
                ChaosSystem.Instance.CreateChaosPoint(ChaosAction.CreateDecal, transform.position);
            }

                GameObject spawnedObject = SpawnPrefabWithOffsets(
                    prefab,
                    data.GetPositionOffset(),
                    data.GetRotationOffset(),
                    _alignSpawnedObjectsToImpactNormal
                );

            float destroyDelay = data.GetDestroyAfterSeconds();

            if (destroyDelay > 0f)
            {
                Destroy(spawnedObject, destroyDelay);
            }
        }


    }

    // Instancie un prefab avec offset local + orientation selon la surface d'impact
    public GameObject SpawnPrefabWithOffsets(
        GameObject prefab,
        Vector3 positionOffset,
        Vector3 rotationOffset,
        bool alignToImpactNormal)
    {
        if (prefab == null)
        {
            return null;
        }

        Vector3 referencePosition =  _lastImpactPoint;
        Vector3 referenceNormal =  _lastImpactNormal;

        Quaternion baseRotation = GetBaseSpawnRotation(referenceNormal, alignToImpactNormal);

        Vector3 spawnPosition = referencePosition + (baseRotation * positionOffset);
        Quaternion spawnRotation = baseRotation * Quaternion.Euler(rotationOffset);

        return Instantiate(prefab, spawnPosition, spawnRotation);
    }

    private Quaternion GetBaseSpawnRotation(Vector3 impactNormal, bool alignToImpactNormal)
    {
        if (alignToImpactNormal == false)
        {
            return transform.rotation;
        }

        if (impactNormal == Vector3.zero)
        {
            return transform.rotation;
        }

        return Quaternion.FromToRotation(Vector3.up, impactNormal);
    }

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

    // =========================
    // RESPAWN
    // =========================

    private IEnumerator RespawnObjectCoroutine()
    {
        yield return new WaitForSeconds(_respawnDelay);

        _respawnCoroutine = null;
        RespawnObject();
    }

    public void RespawnObject()
    {
        StopRespawnCoroutine();

        transform.SetParent(null);

        if (_infoObject != null)
        {
            transform.position = _infoObject.GetObjectPosition();
            transform.rotation = _infoObject.GetObjectRotation();
        }

        ResetPhysicsVelocity();

        SetObjectVisibleAndInteractive(true);

        _canReceiveImpact = false;
        _isBroken = false;
        _lastImpactPoint = Vector3.zero;
        _lastImpactNormal = Vector3.up;

        _dissolve?.InstanteDissolve();
        _dissolve?.UnDissolveObject();
    }

    private void StopRespawnCoroutine()
    {
        if (_respawnCoroutine == null)
        {
            return;
        }

        StopCoroutine(_respawnCoroutine);
        _respawnCoroutine = null;
    }

    private bool ShouldIgnoreBreakBecauseFusionExists(Collision collision)
    {
        if (_fusionIdentity == null)
        {
            return false;
        }

        FusionIdentity otherFusionIdentity = collision.collider.GetComponent<FusionIdentity>();

        if (otherFusionIdentity == null)
        {
            otherFusionIdentity = collision.collider.GetComponentInParent<FusionIdentity>();
        }

        if (otherFusionIdentity == null)
        {
            return false;
        }

        return FusionManager.Instance.CanFuse(_fusionIdentity, otherFusionIdentity);
    }

    private void SetObjectVisibleAndInteractive(bool isActive)
    {
        if (_visualRoot != null)
        {
            _visualRoot.SetActive(isActive);
        }

        if (_collider != null)
        {
            _collider.enabled = isActive;
        }
    }
}
using UnityEngine;

[RequireComponent(typeof(Grabable))]
public class Object_PortableBehaviour : MonoBehaviour, I_Portable
{
    [Header("Object")]
    [SerializeField] private Info_Object _infoObj;
    [SerializeField] private Rigidbody _rigidbody;

    [Header("Animator")]
    [SerializeField] private Animator _objectAnimator;
    [SerializeField] private string _pickUpTriggerName = "PickUp";
    [SerializeField] private string _dropTriggerName = "Drop";
    [SerializeField] private string _shootTriggerName = "Shoot";

    [Header("Particle Prefabs")]
    [SerializeField] private GameObject _pickUpParticlePrefab;
    [SerializeField] private Vector3 _pickUpParticlePositionOffset;
    [SerializeField] private Vector3 _pickUpParticleRotationOffset;

    [SerializeField] private GameObject _dropParticlePrefab;
    [SerializeField] private Vector3 _dropParticlePositionOffset;
    [SerializeField] private Vector3 _dropParticleRotationOffset;

    [SerializeField] private GameObject _shootParticlePrefab;
    [SerializeField] private Vector3 _shootParticlePositionOffset;
    [SerializeField] private Vector3 _shootParticleRotationOffset;

    [Header("Shoot Loop (Trail)")]
    [SerializeField] private GameObject _shootLoopParticlePrefab;
    [SerializeField] private Vector3 _shootLoopParticlePositionOffset;
    [SerializeField] private Vector3 _shootLoopParticleRotationOffset;

    // Instance actuelle du trail pendant le lancer
    private GameObject _currentShootLoopInstance;

    // Référence optionnelle (si l’objet est aussi cassable)
    private Object_BreakableBehaviour _breakableBehaviour;
    private Object_SpecialEffect _specialEffect;

    private void Awake()
    {
        _breakableBehaviour = GetComponent<Object_BreakableBehaviour>();
        _specialEffect = GetComponent<Object_SpecialEffect>();

        if (_breakableBehaviour != null)
        {
            _breakableBehaviour.OnObjectBroken += HandleObjectBroken;
        }
    }

    private void OnDestroy()
    {
        if (_breakableBehaviour != null)
        {
            _breakableBehaviour.OnObjectBroken -= HandleObjectBroken;
        }
    }

    // Réagit avec BreakableBehaviour pour arrêter le trail
    private void HandleObjectBroken(Object_BreakableBehaviour brokenObject)
    {
        StopShootLoopEffect();
    }

    // =========================
    // ACTIONS PRINCIPALES
    // =========================

    public void ObjectPickUp()
    {
        _rigidbody.constraints = RigidbodyConstraints.None;

        if(_infoObj is Info_Obj_Stall stall)
        {
            stall.SetIsSteal(true);
        }

        PlayAction(_pickUpTriggerName, _pickUpParticlePrefab, _pickUpParticlePositionOffset, _pickUpParticleRotationOffset);

        StopShootLoopEffect();

        if (_breakableBehaviour != null)
        {
            _breakableBehaviour.SetCanReceiveImpact(false);
        }

        // Effet spécial si présent
        if (_specialEffect != null)
        {
            _specialEffect.OnPickedUp();
        }
    }

    public void ObjectDrop()
    {
        PlayAction(_dropTriggerName, _dropParticlePrefab, _dropParticlePositionOffset, _dropParticleRotationOffset);

        StopShootLoopEffect();

        if (_breakableBehaviour != null)
        {
            _breakableBehaviour.SetCanReceiveImpact(false);
        }

        // Effet spécial si présent
        if (_specialEffect != null)
        {
            _specialEffect.OnDropped();
        }
    }

    public void ObjectShoot()
    {
        PlayAction(_shootTriggerName, _shootParticlePrefab, _shootParticlePositionOffset, _shootParticleRotationOffset);

        StartShootLoopInstance();

        if (_breakableBehaviour != null)
        {
            _breakableBehaviour.SetCanReceiveImpact(true);
        }

        // Effet spécial si présent
        if (_specialEffect != null)
        {
            _specialEffect.OnThrown();
        }
    }

    // =========================
    // FONCTION GENERIQUE
    // =========================

    /// Joue une animation + spawn un effet visuel
    private void PlayAction(string trigger, GameObject particle, Vector3 posOffset, Vector3 rotOffset)
    {
        PlayAnimatorTrigger(trigger);
        SpawnParticlePrefab(particle, posOffset, rotOffset);
    }

    // =========================
    // TRAIL
    // =========================

    public void StopShootLoopEffect()
    {
        if (_currentShootLoopInstance == null)
        {
            return;
        }

        Destroy(_currentShootLoopInstance);
        _currentShootLoopInstance = null;
    }

    private void StartShootLoopInstance()
    {
        StopShootLoopEffect();

        if (_shootLoopParticlePrefab == null)
        {
            return;
        }

        _currentShootLoopInstance = Instantiate(
            _shootLoopParticlePrefab,
            transform.position + transform.TransformDirection(_shootLoopParticlePositionOffset),
            transform.rotation * Quaternion.Euler(_shootLoopParticleRotationOffset),
            transform
        );
    }

    // =========================
    // UTILITAIRES
    // =========================

    // A verifier avec un Animator Controller si tout fonctionne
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

    private void SpawnParticlePrefab(GameObject particlePrefab, Vector3 positionOffset, Vector3 rotationOffset)
    {
        if (particlePrefab == null)
        {
            return;
        }

        Vector3 spawnPosition = transform.position + transform.TransformDirection(positionOffset);
        Quaternion spawnRotation = transform.rotation * Quaternion.Euler(rotationOffset);

        Instantiate(particlePrefab, spawnPosition, spawnRotation);
    }

    public void SpinEffect()
    {
        throw new System.NotImplementedException();
    }

    // =========================
    // Collision
    // =========================

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.isTrigger) return;

        if (_rigidbody.linearVelocity.x > 1 || _rigidbody.linearVelocity.y > 1 || _rigidbody.linearVelocity.y > 1)
        {

            if (collision.gameObject.TryGetComponent(out PnjInteractBrain pnj) && pnj.Fall == false)
            {
                Debug.Log("PNJ");

                ChaosSystem.Instance?.CreateChaosPoint(ChaosAction.ThrowObjectOnVillager, transform.position);

                AllSuccess.Instance?.AddCounter(EnumSuccess.KOOOOBE);

                pnj.SetFall(true);
            }
        }
    }
}
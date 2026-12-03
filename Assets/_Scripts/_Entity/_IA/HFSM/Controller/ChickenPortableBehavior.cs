using UnityEngine;
using UnityEngine.AI;


[RequireComponent(typeof(Grabable))]
public class ChickenPortableBehavior : MonoBehaviour, I_Portable
{
    [SerializeField] private ChickenBrain _brain;
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Rigidbody _rigidbody;

    private void Start()
    {

        if (_rigidbody != null)
            _rigidbody.isKinematic = true;
    }

    public void ObjectPickUp()
    {
        Debug.Log("ChickenPortableBehavior: ObjectPickUp");

        if (_brain != null)
        {
            SoundSystem.Instance.PlaySound("Poule_normale2", transform.position, SoundSystem.Distance.Close);

            _brain.SetIsCarried(true);
            _brain.SetIsReleased(false);
            _brain.SetIsOnGround(false);


            if (_agent != null && _agent.enabled && _agent.isOnNavMesh)
            {
                _agent.ResetPath();
                _agent.velocity = Vector3.zero;
            }
        }
    }

    public void ObjectDrop()
    {
        Debug.Log("ChickenPortableBehavior: ObjectDrop");

        if (_brain != null)
        {
            _brain.SetIsCarried(false);
            _brain.SetIsReleased(true);
        }
    }

    public void ObjectShoot()
    {
        Debug.Log("ChickenPortableBehavior: ObjectShoot");

        if (_brain != null)
        {
            _brain.SetIsCarried(false);
            _brain.SetIsReleased(true);
        }
    }

    public void SpinEffect()
    {
        // No spin
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_brain == null) return;

        if (!_brain.GetIsReleased()) return;

        if (collision.collider.CompareTag("Player")) return;

        Debug.Log("ChickenPortableBehavior: Ground touched");

        _brain.AnimatorControler.ActiveParameters("IsDebating", false);

        if (NavMesh.SamplePosition(_brain.transform.position, out NavMeshHit hit, 2f, _brain.FieldAreaMask) == false)
        {
            AllSuccess.Instance?.AddCounter(EnumSuccess.LIBERE_DELIVRE);
        }


        _brain.SetIsOnGround(true);
    }

    private void LateUpdate()
    {
        if (_brain == null || _agent == null) return;

        bool isInteracting = _brain.GetIsCarried() || _brain.GetIsReleased();

        if (isInteracting && _agent.enabled)
        {
            _agent.enabled = false;
        }
        else if (!isInteracting && !_agent.enabled)
        {
            _agent.enabled = true;

            if (_agent.isOnNavMesh == false)
                _agent.Warp(transform.position);
        }

        if (_rigidbody != null)
        {
            _rigidbody.isKinematic = !_brain.GetIsReleased();
        }
    }
}

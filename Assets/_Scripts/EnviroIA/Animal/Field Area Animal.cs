using UnityEngine;
using UnityEngine.AI;

public class FieldAreaAnimal : MonoBehaviour
{
    [SerializeField] private BoxCollider _areaCollider;

    public BoxCollider AreaCollider => _areaCollider;

    public void SetCollider(BoxCollider areaCollider)
    {
        _areaCollider = areaCollider;
    }

    public Vector3 GetRdmPointInArea(AnimalBrain brain)
    {
        if (_areaCollider == null)
        {
            Debug.LogWarning($"ChickenFieldArea on '{gameObject.name}': no BoxCollider assigned.");
            return transform.position;
        }

        Bounds bounds = _areaCollider.bounds;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector3 candidate = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                bounds.center.y,
                Random.Range(bounds.min.z, bounds.max.z)
            );

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, brain.FieldAreaMask)
                && Vector3.Distance(brain.Agent.transform.position, hit.position) > 1f)
            {
                return hit.position;
            }
        }

        Vector3 awayDir = (bounds.center - brain.Agent.transform.position).normalized;
        Vector3 fallback = bounds.center + awayDir * bounds.extents.magnitude * 0.5f;

        if (NavMesh.SamplePosition(fallback, out NavMeshHit fallbackHit, 3f, brain.FieldAreaMask))
            return fallbackHit.position;

        return bounds.center;
    }
}

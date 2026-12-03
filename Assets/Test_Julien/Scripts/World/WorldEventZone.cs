// TODO remove script
using UnityEngine;

public class WorldEventZone : MonoBehaviour
{
    [SerializeField] private GameObject _sourceObject;
    [SerializeField] private WorldEventType _eventType = WorldEventType.None;
    [SerializeField] private WorldEventActionType _actionType = WorldEventActionType.None;
    [SerializeField] private float _radius = 3f;
    [SerializeField] private float _lifetime = -1f;
    [SerializeField] private bool _destroyAfterLifetime = true;

    [Header ("Event Zone")]
    [SerializeField] private SphereCollider _sphereCollider;

    private void Start()
    {
        if (_destroyAfterLifetime == true && _lifetime > 0f)
        {
            Destroy(gameObject, _lifetime);
        }
        WorldEventManager.RegisterEvent(this);
    }

    private void OnValidate()
    {
        SphereCollider sphereCollider = GetComponent<SphereCollider>();

        if (sphereCollider != null)
        {
            sphereCollider.isTrigger = true;
            sphereCollider.radius = _radius;
        }
    }

    public WorldEventType GetEventType()
    {
        return _eventType;
    }

    public void SetEventType(WorldEventType eventType)
    {
        _eventType = eventType;
    }

    public float GetRadius()
    {
        return _radius;
    }

    public void SetRadius(float radius)
    {
        _radius = radius;

        if (_sphereCollider != null)
        {
            _sphereCollider.radius = _radius;
        }
    }

    public float GetLifetime()
    {
        return _lifetime;
    }

    public void SetLifetime(float lifetime)
    {
        _lifetime = lifetime;
    }

    public bool GetDestroyAfterLifetime()
    {
        return _destroyAfterLifetime;
    }

    public void SetDestroyAfterLifetime(bool destroyAfterLifetime)
    {
        _destroyAfterLifetime = destroyAfterLifetime;
    }

    private void OnDrawGizmos()
    {
        Color color = Color.white;

        switch (_eventType)
        {
            case WorldEventType.Impact:
                color = Color.red;
                break;

            case WorldEventType.PersistentZone:
                color = Color.yellow;
                break;
        }

        Gizmos.color = new Color(color.r, color.g, color.b, 0.25f);
        Gizmos.DrawSphere(transform.position, _radius);

        Gizmos.color = color;
        Gizmos.DrawWireSphere(transform.position, _radius);
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public GameObject GetSourceObject()
    {
        return _sourceObject;
    }

    public void SetSourceObject(GameObject sourceObject)
    {
        _sourceObject = sourceObject;
    }

    public void OnDestroy()
    {
        WorldEventManager.UnregisterEvent(this);
    }

    public WorldEventActionType GetActionType()
    {
        return _actionType;
    }

    public void SetActionType(WorldEventActionType actionType)
    {
        _actionType = actionType;
    }
}
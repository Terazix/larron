using UnityEngine;

[System.Serializable]
public class Instanciate_DataGameObject
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Vector3 _positionOffset;
    [SerializeField] private Vector3 _rotationOffset;
    [SerializeField] private float _destroyAfterSeconds = -1f;

    public GameObject GetPrefab()
    {
        return _prefab;
    }

    public Vector3 GetPositionOffset()
    {
        return _positionOffset;
    }

    public Vector3 GetRotationOffset()
    {
        return _rotationOffset;
    }

    public float GetDestroyAfterSeconds()
    {
        return _destroyAfterSeconds;
    }
}
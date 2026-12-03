using UnityEngine;

public class Reserve<T> : Container<T> where T : UnityEngine.Object
{
    [Header("Reserve")]
    [SerializeField] private Transform _target;

    public Vector3 TargetPosition => _target.position;

    public T TakeObj(string name = "")
    {
        if (name.Length <= 0)
            return RecupElement();
        else
            return RecupElement(name);
    }
}

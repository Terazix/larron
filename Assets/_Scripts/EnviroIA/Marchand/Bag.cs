using System.Collections.Generic;
using UnityEngine;

public class Bag : MonoBehaviour
{
    [SerializeField] private Transform _startTransform;
    [SerializeField] private Transform _target;

    [SerializeField] private List<Info_Object> _objects = new();

    [SerializeField] private List<string> _order = new();

    private Vector3 _startpos;

    public Vector3 TargetPosition => _target.position;
    public List<Info_Object> Objects => _objects;


    private void Start()
    {
        _startpos = transform.localPosition;
    }

    public bool HaveCompletedBag()
    {
        return _order.Count <= 0;
    }

    public string GetFirstObjForOrder()
    {
        if(_order.Count > 0)
        {
            return _order[0];
        }

        return "";
    }

    public bool HaveFoodForOrder(Info_Object obj)
    {
        return _order.Contains(obj.GetObjectName());
    }

    public void PutFoodIn(Info_Object obj)
    {
        _objects.Add(obj);

        _order.Remove(obj.GetObjectName());

        obj.transform.SetParent(transform);
        obj.transform.position = Vector3.zero;
    }

    public void SetOrder(List<string> order)
    {
        _order = new(order);
    }

    public void ResetPosBag()
    {
        transform.SetParent(_startTransform);

        transform.SetLocalPositionAndRotation(_startpos, Quaternion.identity);

        _objects.Clear();
    }
}

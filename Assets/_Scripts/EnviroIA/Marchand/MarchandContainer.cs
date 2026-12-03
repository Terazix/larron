using System.Collections.Generic;
using UnityEngine;

public class MarchandContainer : MonoBehaviour
{
    [SerializeField] private string _objInContainerName;
    [SerializeField] private Info_Obj_Stall _objInContainer;
    [SerializeField] private int _sizeMax;

    [SerializeField] private List<Info_Obj_Stall> _objects = new(); // TODO Diego Debug

    public List<Info_Obj_Stall> Objects => _objects;

    public string ObjName => _objInContainerName;

    public bool HaveSpaceIn()
    {
        bool value = false;

        foreach (var item in _objects)
        {
            if(item.GetObjectName().Length <= 0)
                value = true;
        }

        value = (value = false && _objects.Count >= _sizeMax) ? value = false : true;

        return value;
    }

    public Info_Obj_Stall GetFirstEmpty()
    {
        foreach (var item in _objects)
        {
            if (item.HaveObj == false)
                return item;
        }

        if( _objects.Count < _sizeMax)
        {
            Info_Obj_Stall obj = Instantiate(_objInContainer);
            obj.SetObjectName(_objInContainerName);
            obj.transform.SetParent(transform, false);

            _objects.Add(obj);
            return _objects[_objects.Count - 1];
        }

        return null;
    }
}

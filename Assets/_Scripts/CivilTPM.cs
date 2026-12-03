using System;
using System.Collections.Generic;
using UnityEngine;

// TODO Diego a suppr, tmp pour teste la vente Forgeron

public class CivilTPM : MonoBehaviour 
{
    [SerializeField] List<string> _objsOrder;

    public List<string> Order => _objsOrder;
    public bool ValidateOrder => _objsOrder.Count <= 0;

    public void AddObj(string obj)
    {
        _objsOrder.Add(obj);
    }

    public void RecupObj(Info_Object obj)
    {
        foreach (var item in _objsOrder)
        {
            if (item.Equals(obj.GetObjectName()))
            {
                _objsOrder.Remove(item);
                return;
            }
        }
    }

    public string GetOrderElement()
    {
        return _objsOrder[0];
    }
}

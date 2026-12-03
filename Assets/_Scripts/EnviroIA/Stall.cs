using System;
using System.Collections.Generic;
using UnityEngine;

public class Stall<T> : Container<T> where T : UnityEngine.Object
{
    [Header("Stall")]
    [SerializeField] private Transform _target;
    [SerializeField] private List<string> _elementsName; // TODO Diego debug

    [SerializeField] private bool haveFullStall = false; // TODO Diego debug

    bool _haveLessElement = false;
    bool _haveRecupElement = false;

    public bool HaveFullStall => haveFullStall;
    public Vector3 TargetPosition => _target.position;
    public bool HaveLessElement => _haveLessElement;
    public bool HaveRecupElement => _haveRecupElement;
    
    public void SetHaveLessElement(bool value)
    {
        _haveLessElement = value;
    }

    public void SetHaveRecupElement(bool value)
    {
        _haveRecupElement = value;
    }

    public T TakeTool(string name = "")
    {
        T t = RecupElement(name);

        if (name.Length > 0)
            RemoveName(name);

        return t;
    }

    public void AddName(string name)
    {
        _elementsName.Add(name);
    }

    public void ClearName(int idx)
    {
        _elementsName[idx] = "";
    }

    public void RemoveNameAt(int idx)
    {
        _elementsName.RemoveAt(idx);
    }

    public void RemoveName(string name)
    {
        _elementsName.Remove(name);
    }

    public bool ContainObjName(string name)
    {
        return _elementsName.Contains(name);
    }

    public void SetHaveFullStall(bool value)
    {
        haveFullStall = value;
    }
}

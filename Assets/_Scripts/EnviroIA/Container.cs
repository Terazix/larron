using System;
using System.Collections.Generic;
using UnityEngine;

public class Container<T> : MonoBehaviour where T : UnityEngine.Object
{
    [SerializeField] protected List<T> _elements = new(); // TODO Diego Debug

    public List<T> Elements => _elements;

    protected T RecupElement()
    {
        return GetElementByType<T>();
    }
    protected T RecupElement(string name)
    {
        return GetTByName(name);
    }

    public T PickElement()
    {
        int idx = UnityEngine.Random.Range(0, _elements.Count);

        return _elements[idx];
    }


    public T GetElement(T element)
    {
        return _elements[_elements.IndexOf(element)];
    }

    public void AddElement(T element)
    {
        _elements.Add(element);
    }

    private T GetElementByType<R>()
    {
        Type type = typeof(R);

        foreach (var item in _elements)
        {
            if(item.GetType() == type)
                return item;
        }

        return _elements[0];
    }

    protected virtual T GetTByName(string name)
    {
        foreach (var item in _elements)
        {
            if (item.name.Contains(name))
                return item;
        }

        return _elements[0];
    }
}

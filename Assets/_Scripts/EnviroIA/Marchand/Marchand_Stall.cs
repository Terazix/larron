
using System.Collections.Generic;
using UnityEngine;

public class MarchandStall : Stall<MarchandContainer>, IStall<Info_Object>
{
    private MarchandContainer _container;
    private Info_Object tmpObj;


    public Info_Object TmpObject => tmpObj;

    public bool DetectHaveLessElement()
    {
        return GetFirstEmtpy() != null;
    }

    public Info_Object GetFirstEmtpy()
    {
        List<MarchandContainer> cpyElements = _elements;

        int size = 0;

        size = cpyElements.Count;

        while (size > 0)
        {
            int idx = Random.Range(0, size);

            if (_elements[idx].HaveSpaceIn())
            {
                _container = _elements[idx];
                tmpObj = _elements[idx].GetFirstEmpty();

                if (tmpObj != null)
                    return tmpObj;
            }

            cpyElements.RemoveAt(idx);

            size = cpyElements.Count;

        }

        _container = null;
        tmpObj = null;
        return tmpObj;
    }

    public void PutObj(Info_Object t)
    {
        Info_Object empty = _container.GetFirstEmpty();

        empty.Init(t);

        AddName(empty.GetObjectName());

        Destroy(t.gameObject);

        SetHaveRecupElement(true);
    }


    public Info_Obj_Stall HaveStealElement()
    {
        for (int i = 0; i < _elements.Count; i++)
        {
            if (_elements[i].ObjName.Length <= 0) continue;

            for (int j = 0; j < _elements[i].Objects.Count; j++)
            {
                if (_elements[i].Objects[j].ObjectIsSteal)
                {
                    ClearName(j);

                    return _elements[i].Objects[j];
                }
            }
        }

        return null;
    }


    public void ClearStealObj(Info_Obj_Stall obj)
    {
        for (int i = 0; i < _elements.Count; i++)
        {
            if (_elements[i].ObjName.Length <= 0) continue;

            if (_elements[i].ObjName.Equals(obj.GetObjectName()))
            {
                for (int j = 0; j < _elements[i].Objects.Count; j++)
                {
                    if (_elements[i].Objects[j] == obj)
                    {
                        RemoveNameAt(j);
                        _elements[i].Objects.Remove(obj);
                    }
                }
            }
        }
    }
}

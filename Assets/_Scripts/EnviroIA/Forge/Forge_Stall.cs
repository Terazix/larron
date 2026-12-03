
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ForgeStall : Stall<ForgeContaine>, IStall<ForgeContaine>
{
    [Header("Forge Stall")]
    [SerializeField] private List<Tool> _toolsPrefab;

    int _idxEmptyTool = 0;
    int _idxStealTool = 0;

    public void PutObj(Tool tool)
    {
        ForgeContaine containe = GetFirstEmtpy();

        Tool emptyTool = Instantiate(GetPrefabOfCompletedTool(tool.GetObjectName()), containe.transform);

        emptyTool.transform.SetLocalPositionAndRotation(Vector3.zero, emptyTool.transform.rotation);

        emptyTool.transform.localScale = emptyTool.ToolData.Scale;

        //emptyTool.InitTool(tool);

        containe.SetTool(emptyTool);

        AddName(emptyTool.ToolData.Name);

        tool.ClearTool();

        SetHaveRecupElement(true);
    }

    public bool DetectHaveLessElement()
    {
        ForgeContaine containe = GetFirstEmtpy();

        if(containe == null)
            return false;

        bool value = containe.HavesScriptTool == false;

        return value;
    }


    public ForgeContaine GetFirstEmtpy()
    {
        for(int i = 0; i < _elements.Count; i++)
        {
            if (_elements[i].HavesScriptTool == false)
            {
                _idxEmptyTool = i;
                return _elements[i];
            }
            else if (_elements[i].ToolContaine.ObjectIsSteal == false && _elements[i].ToolContaine.HaveObj == false)
            {
                _idxEmptyTool = i;
                return _elements[i];
            }
        }

        return null;
    }

    public Tool HaveStealElement()
    {
        for (int i = 0; i < _elements.Count; i++)
        {
            if (_elements[i].HavesScriptTool && _elements[i].ToolContaine.ObjectIsSteal)
            {
                _idxStealTool = i;

                ClearName(i);

                return _elements[i].ToolContaine;
            }
        }

        return null;
    }

    private Tool GetPrefabOfCompletedTool(string name)
    {
        foreach (var item in _toolsPrefab)
        {
            if(item.GetObjectName().Equals(name))
                return item;
        }

        return null;
    }

    public void PutObj(ForgeContaine t)
    {
    }

    public void ClearStealTool(Tool tool)
    {
        for(int i = 0; i < _elements.Count; i++)
        {
            if (_elements[i].HavesScriptTool == false) continue;

            if (_elements[i].ToolContaine == tool)
            {
                _elements[i].SetTool(null);
                RemoveNameAt(i);
            }
        }
    }

    protected override ForgeContaine GetTByName(string name)
    {
        foreach (var item in _elements)
        {
            if (item.ToolContaine.GetObjectName().Equals(name))
                return item;
        }

        return _elements[0];
    }
}

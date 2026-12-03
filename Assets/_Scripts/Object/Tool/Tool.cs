using System;
using UnityEngine;

public enum ToolState
{
    ToFour,
    ToEnclume,
    ToWater,
    Completed
}

public class Tool : Info_Obj_Stall
{
    [SerializeField] private int _maxState; // TODO Debug

    [SerializeField] private ToolData _toolData; // TODO Debug
    [SerializeField] private ToolState _state = ToolState.ToFour; // TODO Debug


    public Mesh Mesh => _meshFilter.mesh;
    public Material Material => _meshRenderer.material;
    public ToolData ToolData => _toolData;
    public ToolState State => _state;
    public int MaxState => _maxState;

    public bool IsCompleted => _state == ToolState.Completed;

    private void Start()
    {
        if (_toolData != null)
        {
            InitTool(_toolData);
            CompletTool();
        }
    }

    public void InitTool(ToolData data)
    {
        _toolData = data;
        _state = ToolState.ToFour;
        _maxState = _toolData.MaxUse;
        _meshFilter.mesh = _toolData.Tool;
        _meshRenderer.material = _toolData.BreakMaterial;
        _name = _toolData.Name;

        _meshFilter.mesh.name = _name;


    }

    public void ClearTool()
    {
        _toolData = null;
        _maxState = 0;
        _meshFilter.mesh = null;
        _meshRenderer.material = null;
        _state = ToolState.ToFour;

        _name = "";

        _meshFilter.mesh.name = _name;
    }

    public void InitTool(Tool tool)
    {
        _toolData = tool.ToolData;
        _maxState = tool.MaxState;
        _meshFilter.mesh = tool.Mesh;
        _state = tool.State;
        _meshRenderer.material = tool.Material;

        _name = _toolData.Name;
        
        _meshFilter.mesh.name = _name;
    }

    public void ChangeToolState()
    {
        _maxState--;

        switch (_state)
        {
            case ToolState.ToFour:
                _state = ToolState.ToEnclume;
                break;
            case ToolState.ToEnclume:
                if(_maxState <= 0)
                    _state = ToolState.ToWater;
                else
                    _state = ToolState.ToFour;
                break;
        }
    }

    public void RemoveAction()
    {

    }


    public void CompletTool()
    {
        _state = ToolState.Completed;

        _meshRenderer.material = _toolData.CompletedMaterial;
    }
}

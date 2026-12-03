using UnityEngine;
using UnityEngine.Events;

public class Machine : MonoBehaviour
{
    [SerializeField] private ToolState _toolState;

    [SerializeField] private Transform _targetToLook;
    [SerializeField] private Tool _tool;
    [SerializeField] private Transform _target;
    [SerializeField] private AnimatorControler _animatorController;

    [SerializeField] private bool _machineUse = false;

    [Header("Vfx Event")]
    [SerializeField] private UnityEvent _vfsUseEvent;

    public ToolState ToolState => _toolState;
    public Transform TargetToLook => _targetToLook;
    public Tool Tool => _tool;
    public Vector3 TargetPosition => _target.position;
    public AnimatorControler AnimatorControler => _animatorController;

    public bool HaveUseMachine => _machineUse;

    public bool HaveTool => Tool != null && Tool.HaveObj;

    public void TakeTool(Tool tool)
    {
        if (HaveTool) return;

        _tool.InitTool(tool);

        tool.ClearTool();
    }

    public void ActiveMachine()
    {
        if (AnimatorControler == null) return;

        AnimatorControler.ActiveParameters("Use");
    }

    public void SetMachineIsUse(bool value)
    {
        _machineUse = value;
    }

    public void UseVfx()
    {
        _vfsUseEvent?.Invoke();
    }
}

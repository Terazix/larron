using UnityEngine;

[CreateAssetMenu(fileName = "Tool", menuName = "Scriptable Objects/ToolData")]
public class ToolData : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private Mesh _tool;
    [SerializeField] private Material _breakMaterial;
    [SerializeField] private Material _completedMaterial;
    [SerializeField] private int _maxUse;

    [Header("Transform")]
    [SerializeField] private Vector3 _scale;

    public string Name => _name;
    public Mesh Tool => _tool;
    public Material BreakMaterial => _breakMaterial;
    public Material CompletedMaterial => _completedMaterial;
    public int MaxUse => _maxUse;
    public Vector3 Scale => _scale;
}

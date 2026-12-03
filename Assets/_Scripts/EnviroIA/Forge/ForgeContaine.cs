using Unity.VisualScripting;
using UnityEngine;

public class ForgeContaine : MonoBehaviour
{
    [Header("Containe")]
    [SerializeField] private Tool _toolContaine;

    public Tool ToolContaine => _toolContaine;

    public bool HavesScriptTool => _toolContaine.IsUnityNull() == false;

    public void SetTool(Tool tool)
    {
        _toolContaine = tool;
    }
}

using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public struct Pos
{
    public Vector3 localPos;
    public Quaternion localRotate;
}

public class ReserveR : MonoBehaviour
{
    [SerializeField] private PaysanBrain _paysan;
    [SerializeField] private Transform _depositPosition;
    [SerializeField] private Transform _toolPosition;

    [Header("Tools")]
    [SerializeField] private Info_Obj_Stall _fork;
    [SerializeField] private Info_Obj_Stall _watering;

    [Header("Tools Setting")]
    [SerializeField] private Pos _forkPos;
    [SerializeField] private Pos _wateringPos;


    private Info_Obj_Stall toolUse;

    private Vector3 _forkReservePosition;
    private Vector3 _wateringReservePosition;

    private void Awake()
    {
        _forkReservePosition = _fork.transform.localPosition;
        _wateringReservePosition = _watering.transform.localPosition;
    }


    public Vector3 GetDepositPosition() { return _depositPosition != null ? _depositPosition.position : transform.position; }
    public Vector3 GetToolPosition() { return _toolPosition != null ? _toolPosition.position : transform.position; }

    public bool HasTool(ToolType tool)
    {
        return tool != ToolType.None;
    }

    public ToolType TakeTool(ToolType requested)
    {
        if (HasTool(requested))
        {
            PutObjOnReserve();

            RecupObj(requested);

            return requested;
        }

        PutObjOnReserve();

        return ToolType.None;
    }

    public void DepositHarvest()
    {
        // Crop deposit logic
    }

    private void PutObjOnReserve()
    {
        if (toolUse.IsUnityNull()) return;

        toolUse.transform.SetParent(transform);

        if (toolUse.GetObjectName().Equals(_fork.GetObjectName()))
        {
            toolUse.transform.SetLocalPositionAndRotation(_forkReservePosition, Quaternion.identity);
        }
        else
        {
            toolUse.transform.SetLocalPositionAndRotation(_wateringReservePosition, Quaternion.identity);
        }

        toolUse = null;
    }

    private void RecupObj(ToolType requested)
    {
        switch (requested)
        {
            case ToolType.Rake:
                toolUse = _fork;

                toolUse.transform.SetParent(_paysan.Hand);

                toolUse.transform.SetLocalPositionAndRotation(Vector3.zero, new(0, 0, 180, 1));
                break;
            case ToolType.WateringCan:
                toolUse = _watering;

                toolUse.transform.SetParent(_paysan.Hand);

                toolUse.transform.SetLocalPositionAndRotation(Vector3.zero, new(0, 0, 180, 1));
                break;
        }
    }
}

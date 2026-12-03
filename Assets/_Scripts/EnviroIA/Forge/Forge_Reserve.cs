
using System;
using UnityEngine;

public class ForgeReserve : Reserve<ToolData>, IReserve<Tool>
{
    public void PutObj(Tool tool)
    {
        tool.ClearTool();
    }

    public Tool TakeRandomObj()
    {
        return null;
    }
}

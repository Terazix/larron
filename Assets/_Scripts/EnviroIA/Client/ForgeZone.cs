using System.Collections.Generic;
using UnityEngine;

public class ForgeZone : ClientZone<ToolData>
{
    public void AddClientInForgeron(CivilBrain civil)
    {
        civil.StopMoving();

        AddClient(civil, 1);
    }

    protected override void Choose(CivilBrain civil, ref int max)
    {
        while (max > 0)
        {
            string tmp = _reserve.PickElement().Name;

            civil.AddObj(tmp);

            max--;
        }
    }
}

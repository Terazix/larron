using System.Collections.Generic;
using UnityEngine;

public class MarchandZone : ClientZone<Info_Object>
{
    public void AddClientInMarchand(CivilBrain civil)
    {
        civil.StopMoving();

        AddClient(civil, 3);
    }

    protected override void Choose(CivilBrain civil, ref int max)
    {
        base.Choose(civil, ref max);

        while (max > 0)
        {
            string tmp = _reserve.PickElement().GetObjectName();

            civil.AddObj(tmp);

            max--;
        }
    }
}

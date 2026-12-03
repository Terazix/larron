
using UnityEngine;

public class MarchandReserve : Reserve<Info_Object>, IReserve<Info_Object>
{
    public void PutObj(Info_Object obj)
    {
        Destroy(obj.gameObject);
    }

    public Info_Object TakeRandomObj()
    {
        Info_Object obj =  Instantiate(PickElement());

        return obj;
    }
}

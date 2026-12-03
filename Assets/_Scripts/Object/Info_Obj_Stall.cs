using UnityEngine;

public class Info_Obj_Stall : Info_Object
{
    [Header ("Obj Stall")]
    [SerializeField] bool _isSteal = false; // TODO Diego debug

    public bool ObjectIsSteal => _isSteal;

    public void SetIsSteal(bool value)
    {
        _isSteal = value;
        AllSuccess.Instance.AddCounter(EnumSuccess.ATTENTION_PICKPOCKET);
    }
}

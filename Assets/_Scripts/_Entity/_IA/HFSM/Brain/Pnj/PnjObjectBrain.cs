using UnityEngine;

public class PnjObjectBrain : PnjSecurityBrain
{
    [Header("Pnj Object")]
    [SerializeField] private Info_Object _object; // TODO Diego Debug
    public Info_Object Object => _object;
    public bool HaveObject => _object != null && _object.HaveObj;


    protected override void Awake()
    {
        base.Awake();
    }

    public void SetObject(Info_Object obj)
    {
        _object = obj;
    }
}

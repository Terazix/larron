using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class MarchandBrain : PnjVenteBrain
{
    [Header("Marchand")]
    [SerializeField] private MarchandStall _stall;
    [SerializeField] private MarchandReserve _reserve;
    [SerializeField] private MarchandZone _zone;
    [SerializeField] private Bag _bag;


    [SerializeField] private List<Info_Obj_Stall> _objsSteal = null; // TODO Diego Debug


    public MarchandReserve Reserve => _reserve;
    public MarchandStall Stall => _stall;
    public MarchandZone Zone => _zone;
    public Bag Bag => _bag;
    public List<Info_Obj_Stall> ObjsSteal => _objsSteal;
    public bool HaveBag => _bag.transform.parent == transform;

    public bool HaveLessElement => _stall.HaveLessElement;

    public override bool HaveElementSteal => _objsSteal.Count > 0;


    protected override void Awake()
    {
        base.Awake();

        SetIdlePosition(_stall.TargetPosition);


        /// Conditions
        PNJVente_HaveOrder haveOrder = new();
        Marchand_HaveFoodForClient haveFoodForClient = new();
        PNJVente_HaveNotObject haveNotObj = new();

        Marchand_HaveClientWaiting haveClientWaiting = new();
        PNJVente_HaveNotOrder haveNotOrder = new();

        Marchand_HaveElementStealInStall haveElementStealInStall = new();


        /// Init all conditon in global
        // Mode Vente
        Transition transitionToWork = new(0);

        Condition conditionWork1 = new();
        conditionWork1.AddOperation(haveOrder, OPERATION_HFSM.NULL);
        conditionWork1.AddOperation(haveFoodForClient, OPERATION_HFSM.AND);

        Condition conditionWork2 = new();
        conditionWork2.AddOperation(haveClientWaiting, OPERATION_HFSM.NULL);
        conditionWork2.AddOperation(haveNotOrder, OPERATION_HFSM.AND);

        transitionToWork.AddCondition(conditionWork1);
        transitionToWork.AddCondition(conditionWork2);


        // Mode Security
        Transition transitionToSecurity = new(0);

        Condition conditionSecurity1 = new();
        conditionSecurity1.AddOperation(haveNotObj, OPERATION_HFSM.NULL);
        conditionSecurity1.AddOperation(haveElementStealInStall, OPERATION_HFSM.AND);

        transitionToSecurity.AddCondition(conditionSecurity1);

        AddModeTransition<Marchand_Security>(transitionToSecurity);

        AddMode<Marchand_Work>();

        AddModeTransition<Marchand_Vente>(transitionToWork);

        ChangeMode(typeof(Marchand_Work));
    }

    public void DetectEmptyElementOnStall()
    {
        if (_stall.DetectHaveLessElement())
        {
            _stall.SetHaveLessElement(true);
        }
        else
        {
            _stall.SetHaveFullStall(true);
        }
    }
    public void DetectStealElementOnStall()
    {
        Info_Obj_Stall tmp = _stall.HaveStealElement();

        if (tmp != null)
            _objsSteal.Add(tmp);
    }

    public void TakeObject(Info_Object obj, bool fromReserve = false)
    {
        if (fromReserve)
            SetObject(Instantiate(obj));
        else
            SetObject(obj);

        Object.transform.SetParent(Hand);
        Object.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
    }

    public override void SetClient(CivilBrain client)
    {
        base.SetClient(client);

        if( Client != null)
            _bag.SetOrder(client.Order);
    }

    public bool HaveFoodForClient()
    {
        if(Object == null) return false;

        return _bag.HaveFoodForOrder(Object);
    }

    public bool HaveClientWaiting()
    {
        return _zone.Clients.Count > 0;
    }

    public void ClearFirstStealObj()
    {
        _stall.ClearStealObj(_objsSteal[0]);

        _objsSteal.RemoveAt(0);
    }

    public void ClearStealObj(Info_Obj_Stall obj)
    {
        _stall.ClearStealObj(obj);

        _objsSteal.Remove(obj);
    }

    public void RecupStealObj(Info_Obj_Stall steal, bool larronHaveObj = false)
    {
        steal.transform.transform.SetParent(Hand);

        TakeObject(steal);

        ClearStealObj(steal);

        if (larronHaveObj)
            Look_SV_Controller.Larron.LooseObj();
        
    }
}

using System.Collections.Generic;
using UnityEngine;

public class ForgeronBrain : PnjVenteBrain
{
    [Header("Forgeron")]
    //[SerializeField] private Transform _hand;
    [SerializeField] private ForgeZone _zone;
    [SerializeField] private ForgeReserve _reserve;
    [SerializeField] private ForgeStall _stall;
    [SerializeField] private List<Machine> _machines = new();

    [Header("Anim Forgeron")]
    [SerializeField] private AnimatorControler _forgeronAnimatorControler;
    [SerializeField] private GameObject _hammer;

    [SerializeField] private Machine _currentMachineUse = null; // TODO Diego debug
    private Tool _toolTake;

    [SerializeField] private List<Tool> _toolsSteal = null; // TODO Diego Debug
    [SerializeField] private string eee; // TODO Diego debug

    public ForgeZone Zone => _zone;
    public Tool Tool => _toolTake;
    public List<Tool> ToolsSteal => _toolsSteal;
    public ForgeReserve Reserve => _reserve;
    public ForgeStall Stall => _stall;
    public List<Machine> Machines => _machines;
    public Machine MachineUse => _currentMachineUse;
    public AnimatorControler ForgeronAnimatorControler => _forgeronAnimatorControler;


    public bool HaveCompletedTool => _toolTake.IsCompleted;
    public bool HaveLessTool => _stall.HaveLessElement;

    public override bool HaveElementSteal => ToolsSteal.Count > 0;


    private void FixedUpdate()
    {
        eee = CurrentMode?.CurrentState?.GetType().Name;
    }



    protected override void Awake()
    {
        base.Awake();

        SetIdlePosition(_stall.TargetPosition);

        if (Object is Tool tool)
            _toolTake = tool;


        /// Conditions
        Forgeron_HaveNotCompletedTool haveNotCompletedTool = new();
        Forgeron_HaveToolInMachine haveToolInMachine = new();
        PNJVente_HaveObject haveTool = new();
        PNJVente_HaveNotObject haveNotObj = new();

        Forgeron_HaveCompletedTool haveCompletedTool = new();
        PNJVente_HaveOrder haveOrder = new();
        PNJVente_HaveNotOrder haveNotOrder = new();
        Forgeron_ClientWaiting clientWaiting = new();
        Forgeron_ClientNotWaiting clientNotWaiting = new();
        Forgeron_HaveToolForClient haveToolForClient = new();

        Forgeron_HaveElementStealInStall haveElementStealInStall = new();


        /// Init all conditon in global
        // Mode Forge
        Transition transitionToForge = new(0);
        
        Condition conditionForge1 = new("conditionForge1");
        conditionForge1.AddOperation(haveNotOrder, OPERATION_HFSM.NULL);
        conditionForge1.AddOperation(haveTool, OPERATION_HFSM.AND);
        //conditionForge1.AddOperation(clientNotWaiting, OPERATION_HFSM.AND);
        conditionForge1.AddOperation(haveNotCompletedTool, OPERATION_HFSM.AND);
        
        Condition conditionForge2 = new("conditionForge2");
        conditionForge2.AddOperation(haveOrder, OPERATION_HFSM.NULL);
        conditionForge2.AddOperation(haveToolInMachine, OPERATION_HFSM.AND);
        conditionForge2.AddOperation(haveNotObj, OPERATION_HFSM.AND);
        
        Condition conditionForge3 = new("conditionForge3");
        conditionForge3.AddOperation(haveNotOrder, OPERATION_HFSM.NULL);
        conditionForge3.AddOperation(haveToolInMachine, OPERATION_HFSM.AND);
        conditionForge3.AddOperation(haveNotObj, OPERATION_HFSM.AND);
        conditionForge3.AddOperation(clientNotWaiting, OPERATION_HFSM.AND);
        
        Condition conditionForge4 = new("conditionForge4");
        conditionForge4.AddOperation(haveOrder, OPERATION_HFSM.NULL);
        conditionForge4.AddOperation(clientWaiting, OPERATION_HFSM.AND);
        conditionForge4.AddOperation(haveToolInMachine, OPERATION_HFSM.AND);
        
        Condition conditionForge5 = new("conditionForge5");
        conditionForge5.AddOperation(haveOrder, OPERATION_HFSM.NULL);
        conditionForge5.AddOperation(haveTool, OPERATION_HFSM.AND);
        conditionForge5.AddOperation(haveNotCompletedTool, OPERATION_HFSM.AND);

        transitionToForge.AddCondition(conditionForge1);
        transitionToForge.AddCondition(conditionForge2);
        transitionToForge.AddCondition(conditionForge3);
        //transitionToForge.AddCondition(conditionForge4);
        transitionToForge.AddCondition(conditionForge5);


        // Mode Vente
        Transition transitionToVente = new(0);

        Condition conditionVente1 = new();
        conditionVente1.AddOperation(haveOrder, OPERATION_HFSM.NULL);
        conditionVente1.AddOperation(haveCompletedTool, OPERATION_HFSM.AND);
        conditionVente1.AddOperation(haveToolForClient, OPERATION_HFSM.AND);

        Condition conditionVente2 = new();
        conditionVente2.AddOperation(clientWaiting, OPERATION_HFSM.NULL);
        conditionVente2.AddOperation(haveNotObj, OPERATION_HFSM.AND);
        conditionVente2.AddOperation(haveNotOrder, OPERATION_HFSM.AND);

        transitionToVente.AddCondition(conditionVente1);
        transitionToVente.AddCondition(conditionVente2);


        // Mode Security
        Transition transitionToSecurity = new(0);

        Condition conditionSecurity1 = new();
        conditionSecurity1.AddOperation(haveNotObj, OPERATION_HFSM.NULL);
        conditionSecurity1.AddOperation(haveElementStealInStall, OPERATION_HFSM.AND);

        transitionToSecurity.AddCondition(conditionSecurity1);

        // Mode Work



        AddModeTransition<Forgeron_Security>(transitionToSecurity);
        AddMode<Forgeron_Work>();

        AddModeTransition<Forgeron_Vente>(transitionToVente);

        AddModeTransition<Forgeron_Forge>(transitionToForge);



        ChangeMode(typeof(Forgeron_Work));
    }

    public void TakeTool(Tool tool)
    {
        _toolTake.InitTool(tool);

        tool.ClearTool();
    }

    public void TakeToolOfMachine(Machine machine)
    {
        _toolTake.InitTool(machine.Tool);

        machine.Tool.ClearTool();
    }

    public void TakeTool(ToolData tool)
    {
        _toolTake.InitTool(tool);
    }

    public Machine GetNextMachineToUse()
    {
        return GetMachine(_toolTake.State);
    }
    private Machine GetMachine(ToolState state)
    {
        foreach (var item in _machines)
        {
            if (item.ToolState == state)
            {
                return item;
            }
        }

        return null;
    }

    public void DetectEmptyElementOnStall()
    {
        if (_stall.DetectHaveLessElement())
        {
            Debug.Log("Have place");

            _stall.SetHaveLessElement(true);
        }
        else
        {
            Debug.Log("Stall full");
            _stall.SetHaveFullStall(true);
        }
    }

    public void DetectStealElementOnStall()
    {
        Tool tmp = _stall.HaveStealElement();

        if(tmp != null)
            _toolsSteal.Add(tmp);
    }

    public Machine HaveToolInMachine()
    {
        foreach (var item in _machines)
        {
            if(item.HaveTool)
                return item;
        }

        return null;
    }

    public void SetMachineUse(Machine machine)
    {
        _currentMachineUse = machine;
    }

    public bool HaveClientInZone()
    {
        return _zone.Clients.Count > 0;
    }

    public bool HaveToolForClient()
    {
        if (HaveOrder == false || HaveObject == false) return false;

        return Client.Order.Contains(_toolTake.ToolData.Name);
    }

    public bool HaveToolForClientInStall()
    {
        if(Client == null) return false;

        foreach (var item in Client.Order)
        {
            if(Stall.ContainObjName(item))
                return true;
        }

        return false;
    }

    public void ClearFirstStealObj()
    {
        _stall.ClearStealTool(_toolsSteal[0]);

        _toolsSteal.RemoveAt(0);
    }

    public void ClearStealObj(Tool tool)
    {
        _stall.ClearStealTool(tool);

        _toolsSteal.Remove(tool);
    }

    public void RecupStealObj(Tool steal, bool larronHaveObj = false)
    {
        steal.transform.transform.SetParent(Hand);

        TakeTool(steal);

        ClearStealObj(steal);

        if (larronHaveObj)
            Look_SV_Controller.Larron.LooseObj();
        
    }

    public void ActivePnjAnimator()
    {
        AnimatorControler.Animator.enabled = true;
        _forgeronAnimatorControler.Animator.enabled = false;

        _hammer.SetActive(false);

        AnimatorControler.ActiveParameters("Idle");
    }

    public void ActiveForgeronAnimator()
    {
        AnimatorControler.Animator.enabled = false;
        _forgeronAnimatorControler.Animator.enabled = true;

        _hammer.SetActive(true);

        _forgeronAnimatorControler.ActiveParameters("Enclume");
    }
}

using UnityEngine;
using UnityEngine.Events;

public class StallForgeronState : ContainerState
{
    ForgeronBrain _forgeron;
    ForgeStall _stall;

    public StallForgeronState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
        _stall = _forgeron.Stall;
    }

    public override void Start()
    {
        StartState(animTake: "InteractStall", animPut: "InteractStall",
            take: () =>
            {
                ForgeContaine t = _stall.TakeTool(_forgeron.Client.GetOrderElement());

                if (t.ToolContaine.GetObjectName().Length > 0)
                {
                    _stall.SetHaveFullStall(false);

                    _forgeron.TakeTool(t.ToolContaine);

                    Tool tmp = t.ToolContaine;

                    t.SetTool(null);
                    GameObject.Destroy(tmp.gameObject);
                }
            },

            put: () =>
            {
                _stall.PutObj(_forgeron.Tool);
                _forgeron.MoveController.SetTarget();
            }            
        );
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        _forgeron.AnimatorControler.ClearEvent();
    }
}

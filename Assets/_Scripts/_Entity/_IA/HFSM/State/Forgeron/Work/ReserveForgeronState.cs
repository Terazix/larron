using UnityEngine;

public class ReserveStateForgeron : ContainerState
{
    ForgeronBrain _forgeron;
    ForgeReserve _reserve;

    public ReserveStateForgeron(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
        _reserve = _forgeron.Reserve;
    }

    public override void Start()
    {
        StartState(animTake: "Take", animPut: "Put",
            take: () =>
            {
                ToolData data;

                if (_forgeron.HaveOrder)
                {
                    data = _reserve.TakeObj(_forgeron.Client.GetOrderElement());
                }
                else
                {
                    data = _reserve.PickElement();
                }

                _forgeron.TakeTool(data);
                _forgeron.Stall.SetHaveLessElement(false);
            },

            put: () =>
            {
                _reserve.PutObj(_forgeron.Tool);
            }
        );
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}

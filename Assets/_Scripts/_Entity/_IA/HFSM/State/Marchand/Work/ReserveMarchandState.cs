using UnityEngine;

public class ReserveMarchandState : ContainerState
{
    MarchandBrain _marchand;
    MarchandReserve _reserve;

    public ReserveMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
        _reserve = _marchand.Reserve;
    }

    public override void Start()
    {
        StartState(animTake: "Take", animPut: "Put",

            take: () =>
            {
                Info_Object objet;

                if(_marchand.HaveOrder)
                {
                    objet = _reserve.TakeObj(_marchand.Bag.GetFirstObjForOrder());
                }
                else
                {
                    objet = _reserve.TakeObj(_marchand.Stall.TmpObject.GetObjectName());
                }

                _marchand.TakeObject(objet, true);


                _marchand.Stall.SetHaveLessElement(false);
            },

            put: () =>
            {
                Debug.Log("put");
                _reserve.PutObj(_marchand.Object);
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

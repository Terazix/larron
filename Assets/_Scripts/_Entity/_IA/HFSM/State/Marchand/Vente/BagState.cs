using UnityEngine;

public class BagState : ContainerState
{
    private MarchandBrain _marchand;
    private Bag _bag;

    public BagState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;

        _bag = _marchand.Bag;
    }

    public override void Start()
    {
        StartState(animTake: "Take", animPut: "Put",

            take: () =>
            {
                if (_bag.HaveCompletedBag())
                {
                    _bag.transform.SetParent(_marchand.transform);
                }
            },

            put: () =>
            {
                if (_marchand.HaveObject)
                {
                    _bag.PutFoodIn(_marchand.Object);

                    _marchand.SetObject(null);
                }

                if (_bag.HaveCompletedBag())
                {
                    _bag.transform.SetParent(_marchand.transform);
                }
            }
        );
    }

    public override void Update()
    {

    }
    public override void Exit()
    {
        _marchand.MoveController.SetTarget();
    }
}

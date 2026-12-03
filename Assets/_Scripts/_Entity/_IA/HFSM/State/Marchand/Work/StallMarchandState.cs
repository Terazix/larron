using UnityEngine;
using UnityEngine.Events;

public class StallMarchandState : ContainerState
{
    MarchandBrain _marchand;
    MarchandStall _stall;

    public StallMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
        _stall = _marchand.Stall;
    }

    public override void Start()
    {
        StartState(animTake: "InteractStall", animPut: "InteractStall",
            take: () =>
            {
                //_marchand.TakeObject(_stall.); // TODO Diego voir pour le take spe Client

                _stall.SetHaveFullStall(false);
            },

            put: () =>
            {
                _stall.PutObj(_marchand.Object);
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

using UnityEngine;

public class MoveToState : IAState
{
    private PnjBrain _pnj;

    private string _move;

    public MoveToState(PnjBrain brain) : base(brain)
    {
        _pnj = brain;
    }

    public override void Start()
    {
        _move = (_pnj is GardeBrain) ? "IsWalkingGarde" : "IsWalking";

        if(_pnj is PnjObjectBrain pnjObj && pnjObj.HaveObject)
            _move = "IsWalkingWithElement";


        _pnj.ResetSpeed();
        _pnj.AnimatorControler.ActiveParameters(_move, true);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
        _pnj.AnimatorControler.ActiveParameters(_move, false);
        _pnj.StopSpeed();
    }
}

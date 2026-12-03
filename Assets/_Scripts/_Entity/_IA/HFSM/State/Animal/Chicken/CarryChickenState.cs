using UnityEngine;

public class CarryChickenState : IAState
{
    private ChickenBrain _chiken;
    public CarryChickenState(ChickenBrain brain) : base(brain)
    {
        _chiken = brain;
    }

    public override void Start()
    {
        Debug.Log("Start " + GetType());


        _chiken.AnimatorControler.ActiveParameters("IsDebating", true);
        brain.Mimique?.TriggerMimique(MimiqueType.Depressed);
    }

    public override void Update()
    {
        if (brain.Mimique.Display.IsPlayingMimique == false)
        {
            brain.Mimique?.TriggerMimique(MimiqueType.Depressed);
        }

        // Stays idle constant
    }

    public override void Exit()
    {
        Debug.Log("Exit " + GetType());
    }
}

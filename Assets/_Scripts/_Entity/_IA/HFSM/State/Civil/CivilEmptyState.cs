using UnityEngine;

public class CivilEmptyState : IAState
{

    public CivilEmptyState(IABrain brain) : base(brain)
    {
    }

    public override void Start()
    {
        brain.Mimique.TriggerMimique(MimiqueType.Depressed);
    }

    public override void Update()
    {
    }

    public override void Exit()
    {
    }
}

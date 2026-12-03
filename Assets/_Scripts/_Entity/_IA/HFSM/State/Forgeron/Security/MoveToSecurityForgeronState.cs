using UnityEngine;

public class MoveToSecurityForgeronState : MoveToSecurityVState
{
    private ForgeronBrain _forgeron;

    public MoveToSecurityForgeronState(ForgeronBrain brain) : base(brain)
    {
        _forgeron = brain;
    }

    public override void Update()
    {
        UpdateState(
            () =>
            {
                if (_pnj.Look_SV_Controller.ToolSteal is Tool tool)
                {
                    _forgeron.RecupStealObj(tool);
                    _pnj.Look_SV_Controller.ClearToolSteal();
                }
            }
        );
    }
}

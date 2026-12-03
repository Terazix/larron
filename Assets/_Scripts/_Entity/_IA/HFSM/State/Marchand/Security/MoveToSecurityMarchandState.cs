using UnityEngine;

public class MoveToSecurityMarchandState : MoveToSecurityVState
{
    private MarchandBrain _marchand;

    public MoveToSecurityMarchandState(MarchandBrain brain) : base(brain)
    {
        _marchand = brain;
    }

    public override void Update()
    {
        UpdateState(
            () =>
            { 
                _marchand.RecupStealObj(_pnj.Look_SV_Controller.ToolSteal);
                _pnj.Look_SV_Controller.ClearToolSteal();
            }
        );
    }
}

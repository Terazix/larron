using System;
using UnityEngine;

public class InteractMode : Mode
{
    private PnjInteractBrain _pnj;
    private PNJ_CanReturn canReturn;

    public InteractMode(PnjInteractBrain brain) : base(brain)
    {
        _pnj = brain;

        /// Conditions
        canReturn = new();


        /// Init all state
        FallState fallState = new(_pnj);


        /// Init all conditon in local
        AddStateTransitionIn(fallState);


        /// Init all conditon out local
        Transition transition = new(0);

        Condition condition1 = new();
        condition1.AddOperation(canReturn, OPERATION_HFSM.NULL);

        transition.AddCondition(condition1);


        // Spe pour Mode Interact, we dont know the previous mode or state at this time
        AddModeTransition<Mode>(transition);
    }

    public override void ConditionMode()
    {
        PNJ_CanFall canFall = new();

        if (canFall.Try(_pnj))
            ChangeStateTo(typeof(FallState));
    }


    /// Override Arch IA

    public override void TryOutTransition()
    {
        if(_pnj.PreviousMode != null && _pnj.PreviousState != null)
        {
            foreach (var item in _modesTransition)
            {
                foreach (Transition stateTransition in item.Value)
                {
                    if (stateTransition.ValideConditions(Brain))
                    {
                        if (_pnj is CivilBrain brain)
                        {
                            _pnj.CurrentMode.CurrentState.Exit();

                            _pnj.ChangeMode(typeof(SecurityCivilMode));
                            return;
                        }

                        _pnj.ChangeMode(_pnj.PreviousMode);
                        return;
                    }
                }
            }

        }
        else
        {
            base.TryOutTransition();
        }
    }
}

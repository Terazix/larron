using UnityEngine;

public class IABrainTest_HFSM : IABrain
{
    [SerializeField] public int a; 
    [SerializeField] public int b; 
    [SerializeField] public int c; 
    [SerializeField] public int d;
    [SerializeField] public int e;
    [SerializeField] public int f;
    [SerializeField] public int g;

    protected override void Awake()
    {
        /// Init all conditon In Global
        
        EEgualA_HFSM eEa = new();

        Transition transition = new(0);
        Condition condition = new();

        condition.AddOperation(eEa, OPERATION_HFSM.NULL);
        transition.AddCondition(condition);

        AddModeTransition<Mode2_HFSM>(transition);

        AddMode<Mode1_HFSM>();

        ChangeMode(typeof(Mode1_HFSM));

        //base.Awake();
    }
}

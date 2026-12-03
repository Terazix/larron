public class StateTransition : Transition
{
    private IAState nextState;
    public IAState NextState => nextState;

    public StateTransition(IAState _nextState, int _priority) : base(_priority)
    {
        nextState = _nextState;
    }
}

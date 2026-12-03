
public abstract class IAState
{
    protected IABrain brain;

    public IAState(IABrain brain)
    {
        this.brain = brain;
    }

    public abstract void Start();
    public abstract void Update();
    public abstract void Exit();
}


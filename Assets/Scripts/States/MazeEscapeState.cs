public abstract class MazeEscapeState
{
    protected MazeEscapeNavigator context;

    public MazeEscapeState(MazeEscapeNavigator context)
    {
        this.context = context;
    }

    public abstract string StateName { get; }

    public virtual void Enter()
    {
        UnityEngine.Debug.Log($"{context.name} entered {StateName}.");
    }

    public abstract void ExecuteTurn();

    public virtual void Exit()
    {
        UnityEngine.Debug.Log($"{context.name} exited {StateName}.");
    }
}

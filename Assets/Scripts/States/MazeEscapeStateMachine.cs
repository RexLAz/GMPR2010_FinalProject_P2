public class MazeEscapeStateMachine
{
    private MazeEscapeState currentState;

    public MazeEscapeState CurrentState
    {
        get { return currentState; }
    }

    public void ChangeState(MazeEscapeState newState)
    {
        if (newState == null || newState == currentState)
        {
            return;
        }

        if (currentState != null)
        {
            currentState.Exit();
        }

        currentState = newState;
        currentState.Enter();
    }
}

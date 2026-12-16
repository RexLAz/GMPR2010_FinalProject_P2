using UnityEngine;

public class MazeEscapeIdleState : MazeEscapeState
{
    private MazeEscapeCompanion agent;

    public MazeEscapeIdleState(MazeEscapeCompanion agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Idle"; } }

    public override void ExecuteTurn()
    {
        context.Stop();
    }
}

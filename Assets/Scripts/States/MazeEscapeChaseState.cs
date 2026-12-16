using UnityEngine;

public class MazeEscapeChaseState : MazeEscapeState
{
    private MazeEscapeEnemy agent;

    public MazeEscapeChaseState(MazeEscapeEnemy agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Chase"; } }

    public override void ExecuteTurn()
    {
        agent.pauseTime = 0;
        context.MoveTo(agent.lastSeen);
    }
}

using UnityEngine;

public class MazeEscapeReturnState : MazeEscapeState
{
    private MazeEscapeEnemy agent;

    public MazeEscapeReturnState(MazeEscapeEnemy agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Return"; } }

    public override void ExecuteTurn()
    {
        context.MoveTo(agent.route[agent.routeIndex].position);
    }
}

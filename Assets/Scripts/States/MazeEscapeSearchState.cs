using UnityEngine;

public class MazeEscapeSearchState : MazeEscapeState
{
    private MazeEscapeEnemy agent;

    public MazeEscapeSearchState(MazeEscapeEnemy agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Search"; } }

    public override void ExecuteTurn()
    {
        context.MoveTo(agent.lastSeen);
    }
}

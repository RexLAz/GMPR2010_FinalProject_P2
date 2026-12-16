using UnityEngine;

public class MazeEscapeRegroupState : MazeEscapeState
{
    private MazeEscapeCompanion agent;

    public MazeEscapeRegroupState(MazeEscapeCompanion agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Regroup"; } }

    public override void ExecuteTurn()
    {
        context.MoveTo(agent.savedPosition);
    }
}

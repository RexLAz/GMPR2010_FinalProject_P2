using UnityEngine;

public class MazeEscapeFollowState : MazeEscapeState
{
    private MazeEscapeCompanion agent;

    public MazeEscapeFollowState(MazeEscapeCompanion agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Follow"; } }

    public override void ExecuteTurn()
    {
        context.MoveTo(agent.FollowTarget);
    }
}

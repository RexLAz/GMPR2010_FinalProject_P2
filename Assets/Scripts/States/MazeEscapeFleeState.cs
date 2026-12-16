using UnityEngine;

public class MazeEscapeFleeState : MazeEscapeState
{
    private MazeEscapeCompanion agent;

    public MazeEscapeFleeState(MazeEscapeCompanion agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Flee"; } }

    public override void ExecuteTurn()
    {
        if (context.Reached(agent.safeArea.position))
            context.Stop();
        else
            context.MoveTo(agent.safeArea.position);
    }
}

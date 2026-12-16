using UnityEngine;

public class MazeEscapeRoamState : MazeEscapeState
{
    private MazeEscapeEnemy agent;

    public MazeEscapeRoamState(MazeEscapeEnemy agent) : base(agent.navigator)
    {
        this.agent = agent;
    }

    public override string StateName { get { return "Roam"; } }

    public override void ExecuteTurn()
    {
        if (context.Reached(agent.route[agent.routeIndex].position))
        {
            if (agent.patrol)
            {
                agent.pauseTime += Time.deltaTime;
                if (agent.pauseTime < agent.pauseDuration)
                {
                    context.Stop();
                    return;
                }
                agent.pauseTime = 0;
                agent.routeIndex++;
            }
            else
            {
                agent.routeIndex += Random.Range(1, agent.route.Length);
            }
            agent.routeIndex = agent.routeIndex % agent.route.Length;
        }
        context.MoveTo(agent.route[agent.routeIndex].position);
    }
}

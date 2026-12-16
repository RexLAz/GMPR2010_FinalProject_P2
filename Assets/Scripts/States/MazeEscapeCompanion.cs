using UnityEngine;

public class MazeEscapeCompanion : MonoBehaviour
{
    public MazeEscapeNavigator navigator;
    public Transform player;
    [SerializeField] private Transform pursuer;
    [SerializeField] private Transform guard;
    public Transform safeArea;
    [SerializeField] private float followDistance = 2.4f;
    [SerializeField] private float dangerRange = 3.5f;

    [SerializeField] private float clearRange = 5f;

    public Vector3 savedPosition;
    [SerializeField] private Transform exitZone;
    [SerializeField] private MazeEscapeGrid grid;
    public Vector3 FollowTarget { get; private set; }

    private MazeEscapeStateMachine machine = new MazeEscapeStateMachine();
    private MazeEscapeState idleState;
    private MazeEscapeState followState;
    private MazeEscapeState fleeState;
    private MazeEscapeState regroupState;

    private void Start()
    {
        idleState = new MazeEscapeIdleState(this);
        followState = new MazeEscapeFollowState(this);
        fleeState = new MazeEscapeFleeState(this);
        regroupState = new MazeEscapeRegroupState(this);
        machine.ChangeState(idleState);
    }

    private void FixedUpdate()
    {
        float range = dangerRange;
        if (machine.CurrentState == fleeState)
            range = clearRange;

        float pursuerDistance = Vector3.Distance(transform.position, pursuer.position);
        float guardDistance = Vector3.Distance(transform.position, guard.position);
        float playerDistance = Vector3.Distance(transform.position, player.position);
        bool danger = pursuerDistance <= range
            || guardDistance <= range;
        bool nearby = playerDistance <= followDistance;

        MazeEscapeNode goalNode = grid.NodeAt(exitZone.position);
        bool playerAtExit = grid.NodeAt(player.position) == goalNode;
        FollowTarget = playerAtExit ? exitZone.position : player.position;

        if (playerAtExit)
        {
            machine.ChangeState(grid.NodeAt(transform.position) == goalNode ? idleState : followState);
        }
        else if (danger)
        {
            machine.ChangeState(fleeState);
        }
        else if (machine.CurrentState == fleeState)
        {
            savedPosition = player.position;
            machine.ChangeState(regroupState);
        }
        else if (nearby)
        {
            machine.ChangeState(idleState);
        }
        else if (machine.CurrentState == idleState ||
            (machine.CurrentState == regroupState && navigator.Reached(savedPosition)))
        {
            machine.ChangeState(followState);
        }
        machine.CurrentState.ExecuteTurn();
    }
}

using UnityEngine;
using MazeEscapeAI;

public class MazeEscapeEnemy : MonoBehaviour
{
    public MazeEscapeNavigator navigator;
    [SerializeField] private MazeEscapeAgentContext perception;
    public Transform[] route;
    public bool patrol;
    public float pauseDuration = 1f;

    public int routeIndex;
    public float pauseTime;
    public Vector3 lastSeen;

    private MazeEscapeStateMachine machine = new MazeEscapeStateMachine();
    private MazeEscapeState roamState;
    private MazeEscapeState chaseState;
    private MazeEscapeState searchState;
    private MazeEscapeState returnState;

    private void Start()
    {
        roamState = new MazeEscapeRoamState(this);
        chaseState = new MazeEscapeChaseState(this);
        searchState = new MazeEscapeSearchState(this);
        returnState = new MazeEscapeReturnState(this);
        machine.ChangeState(roamState);
    }

    private void FixedUpdate()
    {
        if (perception.VisiblePlayer != null)
        {
            lastSeen = perception.VisiblePlayer.position;
            machine.ChangeState(chaseState);
        }
        else if (machine.CurrentState == chaseState)
        {
            machine.ChangeState(searchState);
        }
        else if (machine.CurrentState == searchState && navigator.Reached(lastSeen))
        {
            machine.ChangeState(returnState);
        }
        else if (machine.CurrentState == returnState && navigator.Reached(route[routeIndex].position))
        {
            machine.ChangeState(roamState);
        }
        machine.CurrentState.ExecuteTurn();
    }
}

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MazeEscapeNavigator : MonoBehaviour
{
    [SerializeField] private MazeEscapeGrid grid;
    [SerializeField] private float speed = 3f;

    private List<MazeEscapeNode> path = new List<MazeEscapeNode>();
    private MazeEscapeNode goal;
    private int next;
    private Rigidbody rigidBody;
    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.useGravity = false;
        rigidBody.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    public bool Reached(Vector3 point)
    {
        point.y = transform.position.y;
        float distanceToTarget = Vector3.Distance(transform.position, point);
        return distanceToTarget < 0.08f;
    }

    public void Stop()
    {
        goal = null;
        path.Clear();
        next = 0;

    }

    private void OnDisable()
    {
        Stop();
    }

    private bool Blocked()
    {
        for (int i = next; i < path.Count; i++)
        {
            if (grid.IsBlocked(path[i]))
                return true;
        }
        return goal != null && grid.IsBlocked(goal);
    }

    public void MoveTo(Vector3 destination)
    {
        MazeEscapeNode target = grid.NodeAt(destination);
        if (target == null)
        {
            Stop();
            return;
        }

        if (target != goal || Blocked() || path.Count == 0)
        {
            Stop();
            goal = target;
            grid.RefreshGrid();
            MazeEscapeNode start = grid.NodeAt(transform.position);
            path = grid.Pathfinder.FindPath(start, goal);
            if (path.Count == 0)
            {
                return;
            }

            Vector3 flatPosition = transform.position;
            flatPosition.y = 0;
            if (path.Count > 1 && Vector3.Distance(flatPosition, path[1].Position)
                < Vector3.Distance(start.Position, path[1].Position))
                next = 1;

        }

        Vector3 point = destination;
        if (next < path.Count)
            point = path[next].Position;
        point.y = transform.position.y;

        Vector3 direction = point - transform.position;
        float step = speed * Time.fixedDeltaTime;
        if (direction.magnitude <= step)
        {
            rigidBody.MovePosition(point);
            if (next < path.Count)
            {
                next++;
            }
        }
        else
        {
            MoveAgent(direction.normalized);
        }
    }

    private void MoveAgent(Vector3 movementDirection)
    {
        Vector3 nextPosition = rigidBody.position + movementDirection * speed * Time.fixedDeltaTime;
        rigidBody.MovePosition(nextPosition);
    }
}

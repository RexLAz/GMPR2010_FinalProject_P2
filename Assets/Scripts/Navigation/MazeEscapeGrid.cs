using System.Collections.Generic;
using UnityEngine;

public class MazeEscapeGrid : MonoBehaviour
{
    [SerializeField] private int width = 13;
    [SerializeField] private int depth = 9;
    [SerializeField] private float cellSize = 2f;
    [SerializeField] private LayerMask wallMask;

    private MazeEscapeNode[,] nodes;
    public MazeEscapePathfinder Pathfinder { get; private set; }

    private void Awake()
    {
        nodes = new MazeEscapeNode[width, depth];
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                Vector3 position = transform.position + new Vector3((x + 0.5f) * cellSize, 0f, (z + 0.5f) * cellSize);
                nodes[x, z] = new MazeEscapeNode(x, z, position);
            }
        }
        RefreshGrid();
        Pathfinder = new MazeEscapePathfinder(this);
    }

    public void RefreshGrid()
    {
        foreach (MazeEscapeNode node in nodes)
        {
            node.IsWalkable = !IsBlocked(node);
        }
    }

    public bool IsBlocked(MazeEscapeNode node)
    {
        Vector3 halfExtents = new Vector3(cellSize * 0.45f, 0.5f, cellSize * 0.45f);
        return Physics.CheckBox(node.Position, halfExtents, Quaternion.identity, wallMask, QueryTriggerInteraction.Ignore);
    }

    public Vector2Int WorldToCoordinate(Vector3 worldPosition)
    {
        Vector3 relativePosition = worldPosition - transform.position;
        int gridX = Mathf.FloorToInt(relativePosition.x / cellSize);
        int gridY = Mathf.FloorToInt(relativePosition.z / cellSize);
        return new Vector2Int(gridX, gridY);
    }

    public MazeEscapeNode NodeAt(Vector3 worldPosition)
    {
        Vector2Int coordinate = WorldToCoordinate(worldPosition);
        return GetNode(coordinate);
    }

    public void ResetSearch()
    {
        foreach (MazeEscapeNode node in nodes)
            node.ResetSearch();
    }

    public List<MazeEscapeNode> GetConnectedNeighbours(MazeEscapeNode node)
    {
        List<MazeEscapeNode> neighbours = new List<MazeEscapeNode>();
        AddNeighbour(neighbours, node.Coordinate + Vector2Int.up);
        AddNeighbour(neighbours, node.Coordinate + Vector2Int.right);
        AddNeighbour(neighbours, node.Coordinate + Vector2Int.down);
        AddNeighbour(neighbours, node.Coordinate + Vector2Int.left);
        return neighbours;
    }


    private void AddNeighbour(List<MazeEscapeNode> neighbours, Vector2Int coordinate)
    {
        MazeEscapeNode node = GetNode(coordinate);
        if (node != null && node.IsWalkable)
        {
            neighbours.Add(node);
        }
    }

    private MazeEscapeNode GetNode(Vector2Int coordinate)
    {
        if (nodes == null || coordinate.x < 0 || coordinate.x >= width || coordinate.y < 0 || coordinate.y >= depth)
        {
            return null;
        }
        return nodes[coordinate.x, coordinate.y];
    }
}

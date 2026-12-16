using UnityEngine;

public class MazeEscapeNode
{
    public Vector2Int Coordinate;
    public Vector3 Position;
    public bool IsWalkable;
    public int MovementCost = 1;

    #region Public Variables

    public int GCost;

    public int HCost;

    public int FCost;

    public bool IsOpen;

    public bool IsClosed;

    public MazeEscapeNode Parent;

    #endregion

    public MazeEscapeNode(int x, int z, Vector3 position)
    {
        Coordinate = new Vector2Int(x, z);
        Position = position;
        ResetSearch();
    }

    #region Public Methods

    public void CalculateFCost()
    {
        FCost = GCost + HCost;
    }

    public void ResetSearch()
    {
        GCost = int.MaxValue;
        HCost = 0;
        FCost = int.MaxValue;
        IsOpen = false;
        IsClosed = false;
        Parent = null;
    }

    #endregion
}

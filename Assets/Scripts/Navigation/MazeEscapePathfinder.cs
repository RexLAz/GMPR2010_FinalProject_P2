using System.Collections.Generic;
using UnityEngine;

public class MazeEscapePathfinder
{
    #region Private Variables

    private MazeEscapeGrid navigationGrid;

    #endregion

    #region Constructors

    public MazeEscapePathfinder(MazeEscapeGrid navigationGrid)
    {
        this.navigationGrid = navigationGrid;
    }

    #endregion

    #region Student Implementation

    public List<MazeEscapeNode> FindPath(MazeEscapeNode startNode, MazeEscapeNode goalNode)
    {
        List<MazeEscapeNode> openNodes = new List<MazeEscapeNode>();

        if (startNode == null || goalNode == null)
        {
            return new List<MazeEscapeNode>();
        }

        if (!startNode.IsWalkable || !goalNode.IsWalkable)
        {
            return new List<MazeEscapeNode>();
        }

        navigationGrid.ResetSearch();

        startNode.GCost = 0;
        startNode.HCost = CalculateDistance(startNode, goalNode);
        startNode.CalculateFCost();
        startNode.IsOpen = true;

        openNodes.Add(startNode);

        while (openNodes.Count > 0)
        {
            MazeEscapeNode currentNode = GetLowestCostNode(openNodes);

            if (currentNode == goalNode)
            {
                return ReconstructPath(goalNode);
            }

            openNodes.Remove(currentNode);

            currentNode.IsOpen = false;
            currentNode.IsClosed = true;

            List<MazeEscapeNode> connectedNeighbours = navigationGrid.GetConnectedNeighbours(currentNode);

            foreach (MazeEscapeNode neighbourNode in connectedNeighbours)
            {
                if (neighbourNode.IsClosed)
                {
                    continue;
                }

                int candidateGCost = currentNode.GCost + neighbourNode.MovementCost;

                if (candidateGCost < neighbourNode.GCost)
                {
                    neighbourNode.Parent = currentNode;
                    neighbourNode.GCost = candidateGCost;
                    neighbourNode.HCost = CalculateDistance(neighbourNode, goalNode);
                    neighbourNode.CalculateFCost();
                }

                if (!neighbourNode.IsOpen)
                {
                    neighbourNode.IsOpen = true;
                    openNodes.Add(neighbourNode);
                }
            }
        }

        return new List<MazeEscapeNode>();
    }

    private MazeEscapeNode GetLowestCostNode(List<MazeEscapeNode> openNodes)
    {
        MazeEscapeNode bestNode = openNodes[0];

        foreach (MazeEscapeNode candidateNode in openNodes)
        {
            bool hasLowerFCost = candidateNode.FCost < bestNode.FCost;

            bool hasEqualFCostAndLowerHCost = candidateNode.FCost == bestNode.FCost
                && candidateNode.HCost < bestNode.HCost;

            if (hasLowerFCost || hasEqualFCostAndLowerHCost)
            {
                bestNode = candidateNode;
            }
        }

        return bestNode;
    }

    private int CalculateDistance(MazeEscapeNode firstNode, MazeEscapeNode secondNode)
    {
        int qDifference = Mathf.Abs(firstNode.Coordinate.x - secondNode.Coordinate.x);

        int rDifference = Mathf.Abs(firstNode.Coordinate.y - secondNode.Coordinate.y);

        return qDifference + rDifference;
    }

    private List<MazeEscapeNode> ReconstructPath(MazeEscapeNode goalNode)
    {
        List<MazeEscapeNode> path = new List<MazeEscapeNode>();
        MazeEscapeNode currentNode = goalNode;

        while (currentNode != null)
        {
            path.Add(currentNode);
            currentNode = currentNode.Parent;
        }

        path.Reverse();

        return path;
    }

    #endregion
}

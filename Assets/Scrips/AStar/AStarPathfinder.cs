using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class AStarPathfinder
{
    private const int kMoveCost = 1;        // How much does moving cost
    private const int kNearWallCost = 10;   // Add to move cost if near a wall/obstical

/*    private static int m_maxSteps = 10000;  // Adjust as needed
    private static int m_stepCounter;       // Counter*/

    /// <summary>
    /// Finds a path from start to target
    /// </summary>
    public static List<Vector3> FindPath(Vector2Int start, Vector2Int target)
    {
        // Get the start node and the target node
        Node startNode = PathfindingManager.GetNode(start);
        Node targetNode = PathfindingManager.GetNode(target);
        startNode = PathfindingManager.GetNearestWalkableNode(startNode);
        targetNode = PathfindingManager.GetNearestWalkableNode(targetNode);

        if (startNode == null || targetNode == null)
            return null;

        // Open set = nodes to be evaluated
        List<Node> openSet = new() { startNode };

        // Close set = nodes that have already been evaluated
        HashSet<Node> closeSet = new();

        // Initialize the start node
        startNode.gCost = 0;
        startNode.hCost = GetHeuristic(start, target);
       
        while(openSet.Count > 0) // && m_stepCounter < m_maxSteps)
        {
            //m_stepCounter++;

            // Get the node with the lowest F cost (g + h)
            Node current = openSet
                .OrderBy(n => n.FCost)
                .ThenBy(n => n.hCost)   // Tie-breaker
                .First();

            // If we've reached the target, reconstruct the path
            if (current == targetNode)
                return RetracePath(startNode, targetNode);

            openSet.Remove(current);
            closeSet.Add(current);

            // Check each neighbor node
            foreach (var neighbor in PathfindingManager.GetNeighbors(current))
            {
                // Skip if neighbor is out of bounds, not walkable, or already evaluated
                if (!neighbor.isWalkable || closeSet.Contains(neighbor))
                    continue;

                int extraCost = IsNearWall(neighbor) ? kNearWallCost : 0;
                int tentativeG = current.gCost + kMoveCost + extraCost;

                // Only consider this path if it is shorter than the previously known one
                if (!openSet.Contains(neighbor) || tentativeG < neighbor.gCost)
                {
                    neighbor.gCost = tentativeG;
                    neighbor.hCost = GetHeuristic(neighbor.position, target);
                    neighbor.parent = current;

                    if (!openSet.Contains(neighbor))
                        openSet.Add(neighbor);
                }
            }
        }

        return null;    // No path found
    }

    private static int GetHeuristic(Vector2Int a, Vector2Int b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    private static List<Vector3> RetracePath(Node start, Node end)
    {
        List<Vector3> path = new();
        Node current = end;

        while (current != start)
        {
            path.Insert(0, current.worldPosition);
            current = current.parent;
        }

        path.Insert(0, start.worldPosition);
        return path;
    }

    private static bool IsNearWall(Node node)
    {
        Vector2Int pos = node.position;

        for(int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (x == 0 && y == 0)
                    continue;   // Checking self

                Vector2Int checkPos = new Vector2Int(pos.x + x, pos.y + y);
                Node checkNode = PathfindingManager.GetNode(checkPos);
                if (checkNode != null && !checkNode.isWalkable)
                    return true;    // Near a wall
            }
        }

        return false;   // Not near a wall
    }
}

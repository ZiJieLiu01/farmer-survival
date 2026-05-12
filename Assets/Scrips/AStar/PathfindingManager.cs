using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class PathfindingManager
{
    private static Dictionary<Vector2Int, Node> m_grid = new();

    // Check 8 Directions
    private static Vector2Int[] m_directions = new Vector2Int[]
        {
            Vector2Int.up + Vector2Int.right,   // up-right
            Vector2Int.up + Vector2Int.left,    // up-left
            Vector2Int.down + Vector2Int.right, // down-right
            Vector2Int.down + Vector2Int.left,  // down-left
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right,
        };

    public static void AddTilemap(Tilemap floorTilemap, Tilemap collisionTilemap, Vector2Int offset)
    {
        BoundsInt bounds = floorTilemap.cellBounds;

        foreach(var pos in floorTilemap.cellBounds.allPositionsWithin)
        {
            if (!floorTilemap.HasTile(pos) && !collisionTilemap.HasTile(pos))
                continue;   // Only process real tiles

            Vector2Int gridPos = new Vector2Int(pos.x + offset.x, pos.y + offset.y);
            bool hasWall = collisionTilemap.HasTile(pos);
            bool walkable = !hasWall;

            Vector3 worldCenter = floorTilemap.GetCellCenterWorld(pos);
            m_grid[gridPos] = new Node(gridPos, walkable, worldCenter);
        }
    }

    public static Node GetNode(Vector2Int pos)
    {
        m_grid.TryGetValue(pos, out Node node);
        return node;
    }

    public static IEnumerable<Node> GetNeighbors(Node node)
    {
        if (node == null) 
            yield break;

        foreach (var dir in m_directions)
        {
            Vector2Int neighborPos = node.position + dir;
            if (m_grid.TryGetValue(neighborPos, out var neighbor) && neighbor.isWalkable)
                yield return neighbor;
        }
    }

    public static Vector2Int WorldToGrid(Vector2 worldPos)
    {
        Vector3Int cellPos = Vector3Int.FloorToInt(worldPos);
        return new Vector2Int(cellPos.x, cellPos.y);
    }

    public static Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(gridPos.x, gridPos.y, 0f);
    }

    public static Node GetNearestWalkableNode(Node node)
    {
        if (node != null && node.isWalkable)
            return node;

        // If the current node is not walkable, check neighbors
        IEnumerable<Node> neighbors = GetNeighbors(node);
        Node nearest = neighbors
            .Where(n => n.isWalkable)
            .OrderBy(n => Vector2.Distance(node.worldPosition, n.worldPosition))
            .FirstOrDefault();

        return nearest ?? node;
    }

    public static void DebugGrid()
    {
        Debug.Log($"Grid contains {m_grid.Count} nodes.");

        int walkable = m_grid.Values.Count(n => n.isWalkable);
        int unwalkable = m_grid.Count - walkable;

        Debug.Log($"Walkable nodes: {walkable}, Unwalkable nodes: {unwalkable}");
    }

    public static IEnumerable<Node> GetAllNode()
    {
        return m_grid.Values;
    }
}

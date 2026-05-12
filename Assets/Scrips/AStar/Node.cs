using UnityEngine;

public class Node
{
    public Vector2Int position;         // Tile position in gird
    public Vector2 worldPosition;       // World position
    public bool isWalkable;             // True if this tile can be walked on
    public int gCost;                   // Cost from stat to this node
    public int hCost;                   // Estimated cost to target
    public Node parent;                 // Used to trace back the path
    public int moveCost = 1;            // What it cost to move through this node

    public int FCost => gCost + hCost;  // Total cost  


    public Node(Vector2Int pos, bool walkable, Vector2 worldPosition)
    {
        position = pos;
        isWalkable = walkable;
        this.worldPosition = worldPosition;
    }
}

using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomPathfindingLoader : MonoBehaviour
{
    [SerializeField] private Tilemap m_floorTilemap;        // Walkable Tiles
    [SerializeField] private Tilemap m_collisionTilemap;    // Obstacles

    private void Start()
    {
        Vector2Int offset = PathfindingManager.WorldToGrid(transform.position);
        PathfindingManager.AddTilemap(m_floorTilemap, m_collisionTilemap, offset);
    }
}

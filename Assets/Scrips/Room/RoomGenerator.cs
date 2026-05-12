using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RoomGenerator : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject m_startingRoomPrefab;
    [SerializeField] private GameObject m_chestRoomPrefab;
    [SerializeField] private GameObject m_bossRoomPrefab;
    [SerializeField] private GameObject m_shopRoomPrefab;
    [SerializeField] private GameObject m_hallwayPrefab;
    [SerializeField] private GameObject[] m_regRoomPrefabs;

    [Header("Room Settings")]
    [SerializeField] private int m_regRoomCount = 5;                    // Number of regular rooms to generate
    [SerializeField] private Vector2Int m_roomSize = new(30, 30);       // Room size
    [SerializeField] private int m_hallwayLength = 16;
    [SerializeField] private Vector2Int m_startingPos = new(0, 0);

    private Dictionary<Vector2Int, GameObject> m_placedRooms = new();   // Keep track of existing rooms
    private Vector2Int m_lastPlaceRoom;                                 // Store the last placed reg room
    private Transform m_transform;

    private static readonly List<Vector2Int> kPossibleDirections = new()
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Awake()
    {
        m_transform = transform;
        m_lastPlaceRoom = m_startingPos;
    }

    private void Start()
    {
        GenerateRoom(m_startingRoomPrefab, m_startingPos);

        for (int i = 0; i < m_regRoomCount; i++)
            GenerateRoom(m_regRoomPrefabs[Random.Range(0, m_regRoomPrefabs.Length)]);

        GenerateRoom(m_chestRoomPrefab);
        GenerateRoom(m_shopRoomPrefab);
        GenerateRoom(m_bossRoomPrefab);
    }

    /// <summary>
    /// Generated the room with random direction with last placed room, 
    /// will return if successed or failed
    /// </summary>
    private bool GenerateRoom(GameObject roomPrefab)
    {
        if (roomPrefab == null)
            return false;       // Unknown room

        List<Vector2Int> shuffledDirections = new(kPossibleDirections);
        Shuffle(shuffledDirections);

        foreach (var direction in shuffledDirections)
        {
            Vector2Int newRoomPos = m_lastPlaceRoom + direction * m_roomSize;
            newRoomPos += direction * (m_hallwayLength - 2);   // -1 from each room to overlap door, so -2 in total

            // Check if the position already contains a room
            if (!m_placedRooms.ContainsKey(newRoomPos))
            {
                // Create the room
                GameObject newRoom = Instantiate(roomPrefab, 
                    new Vector3(newRoomPos.x, newRoomPos.y, 0), Quaternion.identity);
                newRoom.transform.parent = m_transform;

                m_placedRooms[newRoomPos] = newRoom;            // Add to the list
                GenerateHallway(m_lastPlaceRoom, newRoomPos);   // Add hallway
                m_lastPlaceRoom = newRoomPos;                   // Store last placed room
                break;                                          // Stop once the room is placed
            }
        }

        return true;        // Suceessfully generated the room
    }

    /// <summary>
    /// Tries to generated the room in the position with no hallway, 
    /// will return if successed or failed
    /// </summary>
    private bool GenerateRoom(GameObject roomPrefab, Vector2Int position)
    {
        if (roomPrefab == null)
            return false;       // Unknown room

        // Check if the position already contains a room
        if (!m_placedRooms.ContainsKey(position))
        {
            // Create the room
            GameObject newRoom = Instantiate(roomPrefab, new Vector3(position.x, position.y, 0), Quaternion.identity);
            newRoom.transform.parent = m_transform;
            m_placedRooms[position] = newRoom;            // Add to the list
            m_lastPlaceRoom = position;                   // Store last placed room
        }

        return true;        // Suceessfully generated the room
    }

    private void GenerateHallway(Vector2Int from, Vector2Int to)
    {
        // Creating hallway
        Vector2Int hallwayPos = (from + to) / 2;
        GameObject hallway = Instantiate(m_hallwayPrefab, (Vector2)hallwayPos, Quaternion.identity);
        hallway.transform.parent = m_transform;

        // Rotate if vertical
        if (from.x == to.x)
            hallway.transform.rotation = Quaternion.Euler(0, 0, 90);

        // Connect two rooms
        if(m_placedRooms.TryGetValue(from, out GameObject fromRoom) &&
            m_placedRooms.TryGetValue(to, out GameObject toRoom))
        {
            // Find the normalized connected direction
            Vector2Int direction = new(
                Mathf.Clamp(to.x - from.x, -1, 1),
                Mathf.Clamp(to.y - from.y, -1, 1)
                );

            if (fromRoom.TryGetComponent(out RoomController fromRoomController))
                fromRoomController.WallToOpen(direction);

            if (toRoom.TryGetComponent(out RoomController toRoomController))
                toRoomController.WallToOpen(-direction);
        }
    }

    // Fisher-Yates Shuffle Algorithm
    private void Shuffle<T>(IList<T> list)
    {
        for(int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
}

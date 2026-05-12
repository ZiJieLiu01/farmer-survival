using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomController : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject m_topWall;
    [SerializeField] private GameObject m_bottomWall;
    [SerializeField] private GameObject m_leftWall;
    [SerializeField] private GameObject m_rightWall;

    [Header("Enemies Group")]
    [SerializeField] private Transform m_enemyGroup;

    [Header("Player Tag")]
    [SerializeField] private string m_playerTag = "Player";

    [Header("Next Level")]
    [SerializeField] private GameObject m_nextLevelTrigger;

    private HashSet<GameObject> m_wallOpenToPlayer = new();
    private bool m_isRoomFinished = false;

    private void Awake()
    {
        SetEnemyActive(false);
    }

    private void Update()
    {
        if (m_enemyGroup == null)
            return;       // There was no enemy


        if(!m_isRoomFinished && m_enemyGroup.childCount == 0)
        {
            m_isRoomFinished = true;
            DeactivateRoom();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (m_enemyGroup == null)
            return;

        if(collision.CompareTag(m_playerTag) && !m_isRoomFinished)
            ActivateRoom(collision.gameObject);
    }

    /// <summary>
    /// Note which wall to open for the player
    /// </summary>
    public void WallToOpen(Vector2Int direction)
    {
        if (direction == Vector2Int.up)
        {
            m_wallOpenToPlayer.Add(m_topWall);
            m_topWall.SetActive(false);
        }
        else if (direction == Vector2Int.down)
        {
            m_wallOpenToPlayer.Add(m_bottomWall);
            m_bottomWall.SetActive(false);
        }
        else if (direction == Vector2Int.left)
        {
            m_wallOpenToPlayer.Add(m_leftWall);
            m_leftWall.SetActive(false);
        }
        else if (direction == Vector2Int.right)
        {
            m_wallOpenToPlayer.Add(m_rightWall);
            m_rightWall.SetActive(false);
        }
    }

    private void SetWallOpenStatus(bool shouldOpen)
    {
        foreach(GameObject wallObject in m_wallOpenToPlayer)
        {
            if (shouldOpen)
                wallObject.SetActive(false);
            else
                wallObject.SetActive(true);
        }
    }

    private void ActivateRoom(GameObject player)
    {
        SetWallOpenStatus(false);       // Close "Doors"
        SetEnemyActive(true, player);   // Activate Enemies
    }

    private void DeactivateRoom()
    {
        SetWallOpenStatus(true);        // Open "Doors"

        // If there is a next level trigger, enable it
        if (m_nextLevelTrigger)
            m_nextLevelTrigger.SetActive(true);
    }

    private void SetEnemyActive(bool isActive, GameObject player = null)
    {
        if (m_enemyGroup == null)
            return;

        foreach (Transform enemy in m_enemyGroup)
        {
            enemy.gameObject.SetActive(isActive);

            // THIS IS A VERY BAD WAY TO SET THE TARGET
            if (player != null)
                enemy.GetComponent<Enemy>()?.SetTarget(player.transform);
        }
    }
}

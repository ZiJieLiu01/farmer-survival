using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeSceneTrigger : MonoBehaviour
{
    [SerializeField] private string m_sceneName = "RoomGenerationTesting";
    [SerializeField] private string m_playerTag = "Player";
    [SerializeField] private bool m_increaseDifficulty = true;

    private SceneController m_sceneCtrl;

    private void Start()
    {
        m_sceneCtrl = FindObjectOfType<SceneController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(m_playerTag))
        {
            if(m_increaseDifficulty)
                GameManager.GameDifficulty++;

            if (m_sceneName == string.Empty)
            {
                m_sceneName = SceneManager.GetActiveScene().name;
            }

            m_sceneCtrl.ChangeSceneWithSave(m_sceneName);
        }
    }
}

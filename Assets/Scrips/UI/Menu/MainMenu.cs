using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string m_gameSceneName = "RoomGenerationTesting";
    [SerializeField] private GameObject m_continueGameButton;

    private SceneController m_sceneController;

    private void Start()
    {
        m_sceneController = FindObjectOfType<SceneController>(); 

        if(!SaveManager.HaveSave())
            m_continueGameButton.SetActive(false);
    }

    public void ContinueGame()
    {
        m_sceneController.StartScene(m_gameSceneName);
    }

    public void StartNewGame()
    {
        SaveManager.DeleteAllSaves();
        m_sceneController.ChangeSceneNoSave(m_gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting Game");
        Application.Quit();
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private string m_mainMenuStr = "MainMenu";
    [SerializeField] private Button m_resumeButton;

    private SceneController m_sceneController;

    // Start is called before the first frame update
    void Start()
    {
        m_sceneController = FindObjectOfType<SceneController>();

        EventManager.Subscribe(GameEventKeys.OnPause, ShowPauseMenu);
        EventManager.Subscribe(GameEventKeys.OnResume, HidePauseMenu);

        HidePauseMenu();    // Game is not paused on start
    }

    private void OnDestroy()
    {
        EventManager.Unsubscribe(GameEventKeys.OnPause, ShowPauseMenu);
        EventManager.Unsubscribe(GameEventKeys.OnResume, HidePauseMenu);
    }

    private void ShowPauseMenu()
    {
        gameObject.SetActive(true);
    }

    private void HidePauseMenu()
    {
        gameObject.SetActive(false);

        // Clear the selected button so hover works correctly next time
        EventSystem.current.SetSelectedGameObject(null);
    }

    /////////////////////////////////////////////////////////
    // Called by Button Events
    /////////////////////////////////////////////////////////
    public void MainMenu()
    {
        EventManager.TriggerEvent(GameEventKeys.OnResume);
        m_sceneController.ChangeSceneNoSave(m_mainMenuStr);
    }

    public void Resume()
    {
        EventManager.TriggerEvent(GameEventKeys.OnResume);
    }
}

using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DefeatMenu : MonoBehaviour
{
    [SerializeField] private string m_mainMenuStr = "MainMenu";

    private SceneController m_sceneController;

    private void Start()
    {
        m_sceneController = FindObjectOfType<SceneController>();

        EventManager.Subscribe(GameEventKeys.OnPlayerDeath, OnPlayerDeath);

        HideDefeatMenu();
    }

    private void OnDestroy()
    {
        EventManager.Unsubscribe(GameEventKeys.OnPlayerDeath, OnPlayerDeath);
    }

    private void ShowDefeatMenu()
    {
        gameObject.SetActive(true);
    }

    private void HideDefeatMenu()
    {
        gameObject.SetActive(false);
    }

    /////////////////////////////////////////////////////////
    // Called by Event Manager
    /////////////////////////////////////////////////////////
    private void OnPlayerDeath()
    {
        ShowDefeatMenu();
    }

    /////////////////////////////////////////////////////////
    // Called by Button Events
    /////////////////////////////////////////////////////////
    public void MainMenu()
    {
        EventManager.TriggerEvent(GameEventKeys.OnResume);
        m_sceneController.ChangeSceneNoSave(m_mainMenuStr);
    }

    public void Retry()
    {
        EventManager.TriggerEvent(GameEventKeys.OnResume);
        string currSceneName = SceneManager.GetActiveScene().name;
        m_sceneController.ChangeSceneNoSave(currSceneName);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance { get; private set; }

    private bool m_isFirstFrame = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if(m_isFirstFrame)
        {
            EventManager.TriggerEvent(GameEventKeys.OnLoad);
            m_isFirstFrame = false;
        }
    }

    public void ChangeSceneWithSave(string sceneName)
    {
        StartCoroutine(ChangeSceneRoutine(sceneName));
    }

    public void ChangeSceneNoSave(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void StartScene(string sceneName)
    {
        StartCoroutine(StartSceneRoutine(sceneName));
    }

    private IEnumerator ChangeSceneRoutine(string sceneName)
    {
        // Trigger save before scene changes
        EventManager.TriggerEvent(GameEventKeys.OnSave);

        // Wait a frame if Save needs time
        yield return null;

        // Start loading the scene
        var asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        // Wait for loading to complete
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Trigger load after scene is fully loaded
        EventManager.TriggerEvent(GameEventKeys.OnLoad);
    }

    private IEnumerator StartSceneRoutine(string sceneName)
    {
        // Start loading the scene
        var asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        // Wait for loading to complete
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        // Trigger load after scene is fully loaded
        EventManager.TriggerEvent(GameEventKeys.OnLoad);
    }
}
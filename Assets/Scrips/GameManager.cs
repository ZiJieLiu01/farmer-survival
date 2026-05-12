using UnityEngine;


public static class GameManager
{
    public static readonly Sprite kDefaultItemSprite;
    public static bool IsGamePaused = false;
    public static bool IsInteractingWithUI = false;
    public static int GameDifficulty = 1;

    static GameManager()
    {
        kDefaultItemSprite = Resources.Load<Sprite>("Sprites/9-Sliced");

        ////////////////////////////////////////////////////////////////////
        // Save & Load
        ////////////////////////////////////////////////////////////////////
        EventManager.Subscribe(GameEventKeys.OnSave, () =>
        {
            GameData data = new() { difficulty = GameDifficulty };
            SaveManager.SaveToFile(SavePath, data);
        });
        EventManager.Subscribe(GameEventKeys.OnLoad, () =>
        {
            GameData data = SaveManager.LoadFromFile<GameData>(SavePath);
            if (data != null)
            {
                GameDifficulty = data.difficulty;
            }
        });

        ////////////////////////////////////////////////////////////////////
        /// Pause / Resume
        ////////////////////////////////////////////////////////////////////
        EventManager.Subscribe(GameEventKeys.OnPause, () =>
        {
            IsGamePaused = true;
        });
        EventManager.Subscribe(GameEventKeys.OnResume, () =>
        {
            IsGamePaused = false;
        });
        EventManager.Subscribe(GameEventKeys.OnPlayerDeath, () =>
        {
            IsGamePaused = true;
        });
    }

    public static string SavePath => "gameManager.json";
}

[System.Serializable]
public class GameData       // Use for saving/loading
{
    public int difficulty;
}
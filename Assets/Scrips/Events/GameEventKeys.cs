
public static class GameEventKeys
{
    // Player Events
    public static readonly EventKey OnPlayerDeath = new EventKey(IntId.Generate());
    public static readonly EventKey OnPlayerTakesDamge = new EventKey(IntId.Generate());

    // Item Events
    public static readonly EventKey OnItemSwitch = new EventKey(IntId.Generate());
    public static readonly EventKey OnItemUse = new EventKey(IntId.Generate());

    // Save/Load Events
    public static readonly EventKey OnSave = new EventKey(IntId.Generate());
    public static readonly EventKey OnLoad = new EventKey(IntId.Generate());
    public static readonly EventKey OnDeleteSave = new EventKey(IntId.Generate());

    // Pause/Resume Events
    public static readonly EventKey OnPause = new EventKey(IntId.Generate());
    public static readonly EventKey OnResume = new EventKey(IntId.Generate());
}

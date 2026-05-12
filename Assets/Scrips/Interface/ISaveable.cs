public interface ISaveable
{
    string SavePath { get; }

    void OnSave();
    void OnLoad();
}

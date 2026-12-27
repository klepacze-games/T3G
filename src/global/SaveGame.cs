using System.Text.Json;
using Godot;
using FileAccess = Godot.FileAccess;

namespace T3G.Global;

/// <summary>
/// The manager that saves the data.
/// </summary>
[GlobalClass]
public partial class SaveGame : Node
{
    /// <summary>
    /// Path to the file that will be saved.
    /// </summary>
    public const string SavePathJson = "user://saves/savegame.json";

    /// <summary>
    /// Gets an instance of the script.
    /// </summary>
    public static SaveGame? Instance { get; private set; }

    /// <summary>
    /// Gets data lives here, so other scripts read and write it.
    /// </summary>
    public SaveData Data { get; private set; } = new();

    /// <inheritdoc/>
    public override void _Ready()
    {
        Instance = this;
        DirAccess.MakeDirRecursiveAbsolute("user://saves");

        if (!FileAccess.FileExists(SavePathJson))
            return;

        LoadPlayerData();
        SavePlayerDataJson();
    }


    /// <summary>
    /// Saves the player's data onto a JSON file.
    /// </summary>
    public void SavePlayerDataJson()
    {
        // turns the player's data into a string
        string json = JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true });

        //saves the data onto a JSON file on the right path
        using var file = FileAccess.Open(SavePathJson, FileAccess.ModeFlags.Write);
        file.StoreString(json); //stores the file duh
        GD.Print(json);
    }

    /// <summary>
    /// Loads the players saved data.
    /// </summary>
    public void LoadPlayerData()
    {
        if (!FileAccess.FileExists(SavePathJson))
        {
            GD.Print("file doesn't exist");
            return;
        }

        //opens the file with the player's data and loads it
        using var file = FileAccess.Open(SavePathJson, FileAccess.ModeFlags.Read);
        Data = JsonSerializer.Deserialize<SaveData>(file.GetAsText()) ?? new SaveData();

        file.Close(); //I ain't explaining this. After you do this you should set the right properties like the position
        GD.Print("saved to ", SavePathJson);
        GD.Print(Data.Position);
    }

}

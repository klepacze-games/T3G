#nullable enable
using Godot;
using Godot.Collections;
using FileAccess = Godot.FileAccess;

/*
 Testowa wersja systemu save'ów
 Na razie można tylko zapisywać pozycje gracza jak to nie pasuje to se sam zmień
 Warto wspomnieć że na czas pierwszego comita tego podłączone jest to w skrpycie gracza
 Dane z tego skryptu są też zapisywane więc jeśli checie zmienić skrypt gracza i coś nie działa patrzcie tu
 Wasz ukochany i jakże wspierający oraz pomocny Rafał
 */

public partial class SaveGameTest : Node
{
	public const string SavePathJson = "user://saves/savegame.json";
	private Dictionary? _stats = new();
	[Export]private PlayerMain? _playerMain;

	public override void _Ready()
	{
		DirAccess.MakeDirRecursiveAbsolute("user://saves");

		if (FileAccess.FileExists(SavePathJson))
		{
			LoadJsonFile();
			SavePlayerDataJson();
		}
	}


	public void SavePlayerDataJson()
	{
		if (_playerMain == null)
		{
			GD.PushError("Cannot save: player main is null");
			return;
		}

		Vector3 pos = _playerMain.GlobalPosition;
		_stats["position"] = new Dictionary
		{
			{ "x", pos.X },
			{ "y", pos.Y },
			{ "z", pos.Z }
		};

		WritePlayerDataJson(_stats);
		GD.Print(_stats);
	}

	public void WritePlayerDataJson(Dictionary playerStats)
	{
		var file = FileAccess.Open(
			SavePathJson,
			FileAccess.ModeFlags.Write
		);

		if (file == null)
		{
			GD.PushError("Failed to open save file!");
			return;
		}

		string jsonText = Json.Stringify(playerStats, "\t");

		file.StoreString(jsonText);
		file.Close();

		GD.Print("Data written to the file");
	}

	public Dictionary? LoadJsonFile()
	{
		var file = FileAccess.Open(SavePathJson, FileAccess.ModeFlags.Read);

		if (file == null)
		{
			GD.PushError($"Failed to open save file: {FileAccess.GetOpenError()}");
			return null;
		}

		Variant data = Json.ParseString(file.GetAsText());

		if (data.VariantType != Variant.Type.Dictionary)
		{
			GD.PushError("Save file is invalid or does not contain a dictionary!");
			return null;
		}

		_stats = data.AsGodotDictionary();
		GD.Print("File successfully loaded");
		return _stats;
	}

	public void LoadPlayerPosition()
	{
		if (_playerMain == null || !_stats.ContainsKey("position"))
			return;

		Variant posData = _stats["position"];
		if (posData.VariantType != Variant.Type.Dictionary)
			return;

		var p = posData.AsGodotDictionary();
		if (!p.ContainsKey("x") || !p.ContainsKey("y") || !p.ContainsKey("z"))
			return;

		_playerMain.GlobalPosition = new Vector3(
			p["x"].AsSingle(),
			p["y"].AsSingle(),
			p["z"].AsSingle()
		);
	}
}

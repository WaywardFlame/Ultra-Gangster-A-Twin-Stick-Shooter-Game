using Godot;
using System;

// used to store global values, and save and load the game
public partial class GlobalValues : Node {
	public static bool ResSet = false;
	public static bool InGame = false;
	public static int CurrentLevel = 0;
	
	public static Godot.Collections.Dictionary<string, Variant> Save(){
		return new Godot.Collections.Dictionary<string, Variant>(){
			{ "CurrentLevel", GlobalValues.CurrentLevel }
		};
	}
	
	public static void SaveGame(){
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Write);
		var data = GlobalValues.Save();
		var jsonString = Json.Stringify(data);
		saveFile.StoreLine(jsonString);
	}
	
	public static void LoadGame(){
		if(!FileAccess.FileExists("user://savegame.save")){
			return; // when there is no save to load
		}
		using var saveFile = FileAccess.Open("user://savegame.save", FileAccess.ModeFlags.Read);
		var jsonString = saveFile.GetLine();
		var json = new Json();
		var parseResult = json.Parse(jsonString);
		if (parseResult != Error.Ok) {
			GD.Print($"JSON Parse Error: {json.GetErrorMessage()} in {jsonString} at line {json.GetErrorLine()}");
		}
		var data = new Godot.Collections.Dictionary<string, Variant>((Godot.Collections.Dictionary)json.Data);
		
		// wasn't sure how to do this without the foreach loop
		// when I was following the documentation
		foreach(var (key, value) in data){
			GlobalValues.CurrentLevel = (int)value;
		}
	}
}

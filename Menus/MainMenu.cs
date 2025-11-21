using Godot;
using System;

public partial class MainMenu : Control {
	public override void _Ready(){
		if(!GlobalValues.ResSet){
			DisplayServer.WindowSetSize(DisplayServer.ScreenGetSize());
		}
		GlobalValues.InGame = false;
		GetTree().Paused = false;
		GetNode<Button>("MarginContainer/VBoxContainer/New Game").GrabFocus();
	}
	
	private void OnNewGamePressed() {
		GetTree().ChangeSceneToFile("res://Levels/Level 1/level_one.tscn");
	}
	
	private void OnLoadGamePressed() {
		GlobalValues.LoadGame();
		switch(GlobalValues.CurrentLevel){
			case 1:
				GetTree().ChangeSceneToFile("res://Levels/Level 1/level_one.tscn");
				break;
			case 2:
				GetTree().ChangeSceneToFile("res://Levels/Level 2/level_two.tscn");
				break;
			case 3:
				GetTree().ChangeSceneToFile("res://Levels/Level 3/level_three.tscn");
				break;
			case 4:
				GetTree().ChangeSceneToFile("res://Levels/Level 4/level_four.tscn");
				break;
			case 5:
				GetTree().ChangeSceneToFile("res://Levels/Level 5/level_five.tscn");
				break;
		}
	}
	
	private void OnOptionsPressed() {
		GetTree().ChangeSceneToFile("res://Menus/Options Menu/options_menu.tscn");
	}
	
	private void OnQuitPressed() {
		GetTree().Quit();
	}
}

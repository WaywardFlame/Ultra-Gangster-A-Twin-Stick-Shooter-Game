using Godot;
using System;

public partial class EndScene : Control {
	public override void _Ready(){
		GlobalValues.InGame = false;
		GetTree().Paused = false;
		GetNode<Button>("MarginContainer/VBoxContainer/Main Menu").GrabFocus();
	}
	
	private void OnMainMenuPressed() {
		GetTree().ChangeSceneToFile("res://Menus/main_menu.tscn");
	}
}

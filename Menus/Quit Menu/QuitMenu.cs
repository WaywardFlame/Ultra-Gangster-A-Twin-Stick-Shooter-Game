using Godot;
using System;

public partial class QuitMenu : Control {
	[Signal] public delegate void BackButtonEventHandler();
	
	public void TriggerFocus(){
		GetNode<Button>("MarginContainer/VBoxContainer/Main Menu").GrabFocus();
	}
	
	private void OnMainMenuPressed() {
		GetTree().ChangeSceneToFile("res://Menus/main_menu.tscn");
	}
	
	private void OnDesktopPressed() {
		GetTree().Quit();
	}
	
	private void OnBackPressed() {
		EmitSignal(SignalName.BackButton);
	}
}

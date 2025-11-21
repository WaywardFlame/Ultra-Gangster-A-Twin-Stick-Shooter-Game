using Godot;
using System;

public partial class ViewControlsMenu : Control {
	[Signal] public delegate void WhenInGameEventHandler();
	
	public override void _Ready(){
		if(!GlobalValues.InGame){
			TriggerFocus();
		}
	}
	
	private void OnBackPressed() {
		if(GlobalValues.InGame){
			EmitSignal(SignalName.WhenInGame);
		} else {
			GetTree().ChangeSceneToFile("res://Menus/Options Menu/options_menu.tscn");
		}
	}
	
	public void TriggerFocus(){
		GetNode<Button>("MarginContainer/VBoxContainer/Back").GrabFocus();
	}
}

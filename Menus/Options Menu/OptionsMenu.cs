using Godot;
using System;

public partial class OptionsMenu : Control {
	[Signal] public delegate void BackButtonEventHandler();
	[Signal] public delegate void ViewControlsButtonEventHandler();
	[Signal] public delegate void ResolutionButtonEventHandler();
	
	public override void _Ready(){
		if(!GlobalValues.InGame){
			TriggerFocus();
		}
	}
	
	public void TriggerFocus(){
		GetNode<Button>("MarginContainer/VBoxContainer/ChangeResolution").GrabFocus();
	}
	
	private void OnChangeResolutionPressed() {
		if(GlobalValues.InGame){
			EmitSignal(SignalName.ResolutionButton);
		} else {
			GetTree().ChangeSceneToFile("res://Menus/Resolution Menu/resolution_menu.tscn");
		}
	}
	
	private void OnViewControlsPressed() {
		if(GlobalValues.InGame){
			EmitSignal(SignalName.ViewControlsButton);
		} else {
			GetTree().ChangeSceneToFile("res://Menus/Controls Menu/view_controls_menu.tscn");
		}
	}
	
	private void OnBackPressed() {
		if(GlobalValues.InGame){
			EmitSignal(SignalName.BackButton);
		} else {
			GetTree().ChangeSceneToFile("res://Menus/main_menu.tscn");
		}
	}
}

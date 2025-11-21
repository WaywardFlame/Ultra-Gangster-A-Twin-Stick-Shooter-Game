using Godot;
using System;

public partial class ResolutionMenu : Control {
	[Signal] public delegate void WhenInGameEventHandler();
	
	public override void _Ready(){
		if(!GlobalValues.InGame){
			TriggerFocus();
		}
	}
	
	public void TriggerFocus(){
		GetNode<Button>("MarginContainer/VBoxContainer/4K Resolution").GrabFocus();
	}
	
	private void On4KResolutionPressed() {
		GlobalResolution.resWidth = 3840;
		GlobalResolution.resHeight = 2160;
		DisplayServer.WindowSetSize(new Vector2I(GlobalResolution.resWidth, GlobalResolution.resHeight));
		GlobalValues.ResSet = true;
	}
	
	private void On2KResolutionPressed() {
		GlobalResolution.resWidth = 2560;
		GlobalResolution.resHeight = 1440;
		DisplayServer.WindowSetSize(new Vector2I(GlobalResolution.resWidth, GlobalResolution.resHeight));
		GlobalValues.ResSet = true;
	}
	
	private void On1080pResolutionPressed() {
		GlobalResolution.resWidth = 1920;
		GlobalResolution.resHeight = 1080;
		DisplayServer.WindowSetSize(new Vector2I(GlobalResolution.resWidth, GlobalResolution.resHeight));
		GlobalValues.ResSet = true;
	}
	
	private void On720pResolutionPressed() {
		GlobalResolution.resWidth = 1280;
		GlobalResolution.resHeight = 720;
		DisplayServer.WindowSetSize(new Vector2I(GlobalResolution.resWidth, GlobalResolution.resHeight));
		GlobalValues.ResSet = true;
	}
	
	private void On480pResolutionPressed() {
		GlobalResolution.resWidth = 640;
		GlobalResolution.resHeight = 480;
		DisplayServer.WindowSetSize(new Vector2I(GlobalResolution.resWidth, GlobalResolution.resHeight));
		GlobalValues.ResSet = true;
	}
	
	private void OnBackPressed() {
		if(GlobalValues.InGame){
			EmitSignal(SignalName.WhenInGame);
		} else {
			GetTree().ChangeSceneToFile("res://Menus/Options Menu/options_menu.tscn");
		}
	}
}

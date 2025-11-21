using Godot;
using System;

public partial class LevelThree : Node2D {
	private bool TextMatchesController = true;
	private bool UsingKeyboard = true;
	private InGameMenus menus;
	
	public override void _Input(InputEvent @event){
		// checks if using keyboard and mouse, or gamepad for input
		if(UsingKeyboard && (@event is InputEventJoypadButton || @event is InputEventJoypadMotion)){
			UsingKeyboard = false;
			TextMatchesController = false;
		} else if(!UsingKeyboard && (@event is InputEventMouse || @event is InputEventKey)) {
			UsingKeyboard = true;
			TextMatchesController = false;
		}
	}
	
	public override void _Ready(){
		GlobalValues.InGame = true;
		GlobalValues.CurrentLevel = 3;
		GlobalValues.SaveGame();
		
		menus = (InGameMenus)GetNode<CanvasLayer>("InGameMenus");
		
		Player player = GetNode<Player>("Player");
		//sets player weapons to default state
		//for when reloading scene
		
		//pistol
		player.Guns[0].AmmoClip = 10;
		
		//rifle
		player.Guns[1].AmmoClip = 30;
		player.Guns[1].AmmoAmount = 60;
		
		//shotgun
		player.Guns[2].AmmoClip = 6;
		player.Guns[2].AmmoAmount = 12;
		
		//grenades
		player.Items[0].Amount = 1;
		player.ItemScene = player.GrenadeScene;
		
		//thermite
		if(player.Items[1].HasItem){
			player.Items[1].HasItem = false;
			player.Items[1].Amount = 0;
		}
		
		//update UI
		player.CurrentThrowable = 0;
		player.CurrentWeapon = 1;
		player.UpdateUI();
	}
	
	public override void _Process(double delta){
		if(!TextMatchesController){ // sets tutorial text to appropriate controller
			if(!UsingKeyboard){
				GetNode<Label>("Tutorial Text/Text3/Label").Text = "Hooks deal\nbig armor\ndamage, and\nare infinite\n\nPress Y to\nswitch betw-\n-een items.";
			} else {
				GetNode<Label>("Tutorial Text/Text3/Label").Text = "Hooks deal\nbig armor\ndamage, and\nare infinite\n\nPress E to\nswitch betw-\n-een items.";
			}
		}
		
		if(Input.IsActionJustPressed("pause")){
			menus.PauseGame();
		}
	}
	
	private void OnPlayerDeath(){
		CallDeferred(LevelThree.MethodName.ReloadLevel);
	}
	
	private void ReloadLevel(){
		GetTree().ReloadCurrentScene();
	}
}

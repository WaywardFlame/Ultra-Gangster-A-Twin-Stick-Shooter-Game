using Godot;
using System;

public partial class LevelFour : Node2D {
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
		GlobalValues.CurrentLevel = 4;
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
		
		//launcher
		player.Guns[3].AmmoClip = 1;
		player.Guns[3].AmmoAmount = 2;
		
		//grenades
		player.Items[0].Amount = 2;
		player.ItemScene = player.GrenadeScene;
		
		//thermite
		player.Items[1].Amount = 2;
		
		//update UI
		player.CurrentThrowable = 0;
		player.CurrentWeapon = 1;
		player.UpdateUI();
	}
	
	public override void _Process(double delta){
		if(!TextMatchesController){ // sets tutorial text to appropriate controller
			if(!UsingKeyboard){
				GetNode<Label>("Tutorial Text/Text1/Label").Text = "D-Pad Right to switch to grenade launcher";
				GetNode<Label>("Tutorial Text/Text3/Label").Text = "Press A to\nflip switch";
			} else {
				GetNode<Label>("Tutorial Text/Text1/Label").Text = "Press 4 to switch to grenade launcher";
				GetNode<Label>("Tutorial Text/Text3/Label").Text = "Press F to\nflip switch";
			}
		}
		
		if(Input.IsActionJustPressed("pause")){
			menus.PauseGame();
		}
	}
	
	private void OnPlayerDeath(){
		CallDeferred(LevelFour.MethodName.ReloadLevel);
	}
	
	private void ReloadLevel(){
		GetTree().ReloadCurrentScene();
	}
}

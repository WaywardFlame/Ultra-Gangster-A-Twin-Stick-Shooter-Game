using Godot;
using System;

public partial class LevelTwo : Node2D {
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
		GlobalValues.CurrentLevel = 2;
		GlobalValues.SaveGame();
		
		menus = (InGameMenus)GetNode<CanvasLayer>("InGameMenus");
		
		Player player = GetNode<Player>("Player");
		//sets player weapons to default state
		//for when reloading scene
		
		//pistol
		player.Guns[0].AmmoClip = 10;
		
		//rifle
		player.Guns[1].AmmoClip = 30;
		player.Guns[1].AmmoAmount = 30;
		
		//shotgun
		if(player.Guns[2].HasGun){
			player.Guns[2].HasGun = false;
			player.Guns[2].AmmoClip = 0;
			player.Guns[2].AmmoAmount = 0;
		}
		
		//grenades
		if(player.Items[0].HasItem){
			player.Items[0].HasItem = false;
			player.Items[0].Amount = 0;
		}
		
		//update UI
		player.CurrentWeapon = 1;
		player.UpdateUI();
	}
	
	public override void _Process(double delta){
		if(!TextMatchesController){ // sets tutorial text to appropriate controller
			if(!UsingKeyboard){
				GetNode<Label>("Tutorial Text/Text1/Label").Text = "D-Pad Up to switch to Rifle\nD-Pad Down to switch to Pistol";
				GetNode<Label>("Tutorial Text/Text2/Label").Text = "RB to throw grenade";
				GetNode<Label>("Tutorial Text/Text4/Label").Text = "D-Pad Left to switch\nto shotgun";
			} else {
				GetNode<Label>("Tutorial Text/Text1/Label").Text = "Press 2 to switch to Rifle\nPress 1 to switch to Pistol";
				GetNode<Label>("Tutorial Text/Text2/Label").Text = "Right click to throw grenade";
				GetNode<Label>("Tutorial Text/Text4/Label").Text = "Press 3 to switch to shotgun";
			}
		}
		
		if(Input.IsActionJustPressed("pause")){
			menus.PauseGame();
		}
	}
	
	private void OnPlayerDeath(){
		CallDeferred(LevelTwo.MethodName.ReloadLevel);
	}
	
	private void ReloadLevel(){
		GetTree().ReloadCurrentScene();
	}
}

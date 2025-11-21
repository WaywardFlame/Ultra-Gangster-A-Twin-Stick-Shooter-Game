using Godot;
using System;

public partial class LevelFive : Node2D {
	private InGameMenus menus;
	
	public override void _Ready(){
		GlobalValues.InGame = true;
		GlobalValues.CurrentLevel = 5;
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
		player.Guns[3].AmmoAmount = 1;
		
		//grenades
		player.Items[0].Amount = 1;
		player.ItemScene = player.GrenadeScene;
		
		//thermite
		player.Items[1].Amount = 1;
		
		//update UI
		player.CurrentThrowable = 0;
		player.CurrentWeapon = 1;
		player.UpdateUI();
	}
	
	public override void _Process(double delta){
		if(Input.IsActionJustPressed("pause")){
			menus.PauseGame();
		}
	}
	
	private void OnPlayerDeath(){
		CallDeferred(LevelFive.MethodName.ReloadLevel);
	}
	
	private void ReloadLevel(){
		GetTree().ReloadCurrentScene();
	}
}

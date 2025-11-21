using Godot;

public partial class LevelOne : Node2D {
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
		GlobalValues.CurrentLevel = 1;
		GlobalValues.SaveGame();
		
		menus = (InGameMenus)GetNode<CanvasLayer>("InGameMenus");
		
		Player player = GetNode<Player>("Player");
		//sets player weapons to default state
		//for when reloading scene
		
		//pistol
		player.Guns[0].AmmoClip = 10;
		
		//update UI
		player.UpdateUI();
	}
	
	public override void _Process(double delta){
		if(!TextMatchesController){ // sets tutorial text to appropriate controller
			if(!UsingKeyboard){
				GetNode<Label>("Tutorial Text/Text1/Label").Text = "L-Stick to move, RT to shoot, LT to dodge, X to reload";
				GetNode<Label>("Tutorial Text/Text2/Label").Text = "R-Stick to aim\nStart to pause\n\nKill all enemies in a\nlevel to progress";
			} else {
				GetNode<Label>("Tutorial Text/Text1/Label").Text = "WASD to move, left click to shoot, spacebar to dodge, r to reload";
				GetNode<Label>("Tutorial Text/Text2/Label").Text = "Move mouse to aim\nPress Esc to pause\n\nKill all enemies in a\nlevel to progress";
			}
		}
		
		if(Input.IsActionJustPressed("pause")){
			menus.PauseGame();
		}
	}
	
	private void OnPlayerDeath(){
		CallDeferred(LevelOne.MethodName.ReloadLevel);
	}
	
	private void ReloadLevel(){
		GetTree().ReloadCurrentScene();
	}
}

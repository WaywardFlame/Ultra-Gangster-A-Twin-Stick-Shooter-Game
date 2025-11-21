using Godot;

public partial class ElevatorArea : Area2D {
	[Export] public int EnemiesKilled { get; set; }
	[Export] public int NeededToProgress { get; set; }
	[Export] public int CurrentLevel { get; set; }
	
	private void OnBodyEntered(Node2D body) {
		if(body.IsInGroup("Player") && (EnemiesKilled == NeededToProgress)){
			this.CallDeferred(ElevatorArea.MethodName.ChangeLevel);
		}
	}
	
	private void ChangeLevel(){
		switch(CurrentLevel){
			case 1:
				GetTree().ChangeSceneToFile("res://Levels/Level 2/level_two.tscn");
				break;
			case 2:
				GetTree().ChangeSceneToFile("res://Levels/Level 3/level_three.tscn");
				break;
			case 3:
				GetTree().ChangeSceneToFile("res://Levels/Level 4/level_four.tscn");
				break;
			case 4:
				GetTree().ChangeSceneToFile("res://Levels/Level 5/level_five.tscn");
				break;
			case 5:
				GetTree().ChangeSceneToFile("res://Menus/End Scene/end_scene.tscn");
				break;
		}
	}
	
	private void OnEnemyDeath(){
		EnemiesKilled++;
	}
}

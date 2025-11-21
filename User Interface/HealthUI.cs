using Godot;

public partial class HealthUI : Panel {
	private Label healthText;
	
	public override void _Ready(){
		healthText = GetNode<Label>("CenterContainer/Label");
	}
	
	public void UpdateHealth(long health){
		healthText.Text = health.ToString();
	}
}

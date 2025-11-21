using Godot;

public partial class ArmorUI : Panel {
	private Label armorText;
	
	public override void _Ready(){
		armorText = GetNode<Label>("CenterContainer/Label");
	}
	
	public void UpdateArmor(long armor){
		armorText.Text = armor.ToString();
	}
}

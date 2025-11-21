using Godot;

public partial class AmmoUI : Panel {
	private Label ammoText;
	
	public override void _Ready(){
		ammoText = GetNode<Label>("CenterContainer/Label");
	}
	
	public void UpdateAmmo(long clip, long amount){
		ammoText.Text = clip.ToString() + "\n---\n" + amount.ToString();
	}
}


using Godot;
using System;

public partial class ItemUI : Panel {
	private Label ItemText;
	private Label ItemName;
	
	public override void _Ready(){
		ItemText = GetNode<Label>("CenterContainer/Label");
		ItemName = GetNode<Label>("Label");
	}
	
	public void UpdateItem(long items, string itemName){
		ItemText.Text = items.ToString();
		ItemName.Text = itemName;
	}
}

using Godot;

// code for the collectable boxes that give ammo, health, items
public partial class PickupBox : Area2D {
	[Export] public Texture2D pickupTexture;
	[Export] public int AmmoToGive { get; set; }
	[Export] public int HealthToGive { get; set; }
	[Export] public int ArmorToGive { get; set; }
	[Export] public int ItemToGive { get; set; }
	
	public override void _Ready(){
		GetNode<Sprite2D>("Sprite2D").Texture = pickupTexture;
	}
	
}

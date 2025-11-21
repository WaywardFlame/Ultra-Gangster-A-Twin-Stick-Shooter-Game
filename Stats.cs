using Godot;

[GlobalClass]
public partial class Stats : Resource {
	[Export] public bool invincible = false;
	[Export] public int Health { get; set; } = 100;
	[Export] public int Armor { get; set; } = 0;
}

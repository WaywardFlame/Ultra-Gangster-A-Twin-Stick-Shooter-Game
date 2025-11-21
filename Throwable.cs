using Godot;

[GlobalClass]
public partial class Throwable : Resource {
	[Export] public int Amount { get; set; } = 0;
	[Export] public int MaxAmount { get; set; } = 0;
	[Export] public bool InfiniteAmmo = false;
	[Export] public bool HasItem = false;
}

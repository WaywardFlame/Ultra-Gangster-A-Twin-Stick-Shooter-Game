using Godot;

[GlobalClass]
public partial class Weapon : Resource {
	// universal properties
	[Export] public string Gun { get; set; }
	[Export] public int AmmoClip { get; set; } = 0;
	[Export] public int AmmoAmount { get; set; } = 0;
	[Export] public bool HasGun = false;
	[Export] public bool InfiniteAmmo = false;
	[Export] public Texture2D AmmoTexture;
	
	// specific properties
	[Export] public int MaxClip { get; set; }
	[Export] public int MaxAmount { get; set; }
	[Export] public int BulletSpeed { get; set; }
	[Export] public double FireRate { get; set; }
}

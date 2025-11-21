using Godot;
using System;

// from a polyphonic audiostream tutorial by "Queble".
// stores a specific sound effect for audiostreamplayer
[GlobalClass]
public partial class SoundEffect : Resource {
	[Export] public string tag;
	[Export] public AudioStream stream;
}

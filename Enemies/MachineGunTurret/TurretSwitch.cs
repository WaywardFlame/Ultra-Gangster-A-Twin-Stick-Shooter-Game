using Godot;
using System;

public partial class TurretSwitch : Area2D {
	[Signal] public delegate void SwitchFlipEventHandler(int SwitchNum);
	[Export] public bool OnState = true;
	[Export] public int SwitchNumber { get; set; }
	private PolyphonicAudioPlayer audioPlayer;
	private AnimatedSprite2D SwitchStates;
	private bool PlayerInArea = false;
	
	public override void _Input(InputEvent @event){
		if(PlayerInArea && OnState){
			if(Input.IsActionJustPressed("interact")){
				audioPlayer.PlaySoundEffectFromLibrary("flip");
				OnState = false;
				SwitchStates.Play("off_state");
				EmitSignal(SignalName.SwitchFlip, SwitchNumber);
				GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
				PlayerInArea = false;
			}
		}
	}
	
	public override void _Ready(){
		audioPlayer = (PolyphonicAudioPlayer)GetNode<AudioStreamPlayer2D>("PolyphonicAudioPlayer");
		SwitchStates = GetNode<AnimatedSprite2D>("SwitchStates");
		if(OnState){
			SwitchStates.Play("on_state");
		}
	}
	
	private void OnBodyEntered(Node2D body) {
		if(body.IsInGroup("Player")){
			PlayerInArea = true;
		}
	}
	
	private void OnBodyExited(Node2D body) {
		if(body.IsInGroup("Player")){
			PlayerInArea = false;
		}
	}
}

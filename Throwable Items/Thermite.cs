using Godot;

public partial class Thermite : Area2D {
	[Signal] public delegate void ThermiteExplosionEventHandler();
	
	[Export] public int Speed { get; set; } = 850;
	public Vector2 direction = Vector2.Zero;
	public Vector2 positionToUse = Vector2.Zero;
	public Area2D ExplosionArea;
	
	private PolyphonicAudioPlayer audioPlayer;
	private RayCast2D ray;
	private bool NotLookedAtDirection = true;
	private bool CollidedWithSomething = false;
	
	public override void _Ready(){
		Hide();
		audioPlayer = (PolyphonicAudioPlayer)GetNode<AudioStreamPlayer2D>("PolyphonicAudioPlayer");
		ExplosionArea = GetNode<Area2D>("ExplosionArea");
		GetNode<CollisionShape2D>("ExplosionArea/CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		ray = GetNode<RayCast2D>("ThermitePath");
	}
	
	public override void _Process(double delta){
		LookAtPosition();
		HandleRaycast();
		Position += direction * Speed * (float)delta;
	}
	
	// looks at mouse position
	public void LookAtPosition(){
		if(NotLookedAtDirection){
			Show();
			NotLookedAtDirection = false;
			LookAt(positionToUse);
		}
	}
	
	// handles the raycast, detects if going to collide
	private void HandleRaycast(){
		if(ray.IsColliding() && !CollidedWithSomething){
			CollidedWithSomething = true;
			Speed = 0;
			GetNode<Timer>("TriggerWaitTime").Start();
		}
	}
	
	// when speed reaches 0, trigger explosion
	// decreases speed otherwise
	private void OnSpeedDecreaseTimerTimeout() {
		if(Speed > 0){
			Speed -= 50;
			if(Speed <= 0){
				GetNode<Timer>("TriggerWaitTime").Start();
			}
		}
	}
	
	// triggers explosion after movement is stopped, and trigger time is over
	private void OnTriggerWaitTimeTimeout() {
		GetNode<Sprite2D>("Sprite2D").Hide();
		audioPlayer.PlaySoundEffectFromLibrary("explosion");
		EmitSignal(SignalName.ThermiteExplosion);
	}
	
	// QueueFree for when explosion is finished
	private void OnExplosionFinish() {
		QueueFree();
	}
	
}

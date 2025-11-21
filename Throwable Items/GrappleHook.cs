using Godot;

public partial class GrappleHook : Area2D {
	[Signal] public delegate void GrabEnemyEventHandler();
	
	[Export] public int Speed { get; set; } = 1000;
	public Vector2 direction = Vector2.Zero;
	public Vector2 positionToUse = Vector2.Zero;
	public Area2D GrabArea;
	
	private RayCast2D ray;
	private bool NotLookedAtDirection = true;
	private bool CollidedWithSomething = false;
	
	public override void _Ready(){
		ray = GetNode<RayCast2D>("GrapplePath");
		GrabArea = GetNode<Area2D>("GrabArea");
		GetNode<CollisionShape2D>("GrabArea/CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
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
			EmitSignal(SignalName.GrabEnemy);
		}
	}
	
	private void OnGrabFinish(){
		QueueFree();
	}
	
	private void OnSpeedDecreaseTimerTimeout() {
		if(Speed > 0){
			Speed -= 50;
			if(Speed <= 0){
				EmitSignal(SignalName.GrabEnemy);
			}
		}
	}
}

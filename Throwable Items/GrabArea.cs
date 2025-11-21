using Godot;

public partial class GrabArea : Area2D {
	[Signal] public delegate void GrabFinishEventHandler();
	
	private void OnGrabEnemy() {
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
		GetNode<Timer>("TimeToGrab").Start();
	}
	
	private void OnTimeToGrabTimeout() {
		EmitSignal(SignalName.GrabFinish);
	}
}

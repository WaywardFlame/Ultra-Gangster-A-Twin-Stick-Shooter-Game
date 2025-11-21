using Godot;

public partial class ExplosionArea : Area2D {
	[Signal] public delegate void ExplosionFinishEventHandler();
	private AnimatedSprite2D animatedSprite;
	
	public override void _Ready(){
		animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}
	
	private void OnHandGrenadeExplosion() {
		GetNode<Timer>("ExplosionTimer").Start();
		GetNode<CollisionShape2D>("CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
		animatedSprite.Play("hand_grenade_explosion");
	}
	
	private void OnExplosionTimerTimeout() {
		EmitSignal(SignalName.ExplosionFinish);
	}
}

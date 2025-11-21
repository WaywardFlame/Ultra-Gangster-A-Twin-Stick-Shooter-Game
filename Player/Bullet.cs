using Godot;
using System;

public partial class Bullet : Area2D {
	[Export] public int Speed { get; set; } = 1500;
	public Vector2 direction = Vector2.Zero;
	public Vector2 positionToUse = Vector2.Zero;
	public bool IsLaunchedGrenade = false;
	
	private RayCast2D ray; // FIXME: change raycast position if enemy bullet
	private bool NotLookedAtDirection = true;
	private bool CollidedWithSomething = false;
	
	private PolyphonicAudioPlayer audioPlayer;
	private Area2D ExplosionArea;
	private AnimatedSprite2D AnimatedExplosion;
	
	// on bullet creation
	public override void _Ready(){
		Hide();
		ExplosionArea = GetNode<Area2D>("LGExplosionArea");
		AnimatedExplosion = GetNode<AnimatedSprite2D>("LGExplosionArea/LGAnimation");
		GetNode<CollisionShape2D>("LGExplosionArea/LGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		ray = GetNode<RayCast2D>("BulletPath"); // get raycast2d
		GetNode<Timer>("FadeAwayTimer").Start();
	}
	
	// physics process
	public override void _PhysicsProcess(double delta){
		LookAtPosition();
		HandleRaycast();
		Position += direction * Speed * (float)delta;
	}
	
	// looks at a target position based on who shot the bullet
	public void LookAtPosition(){
		if(NotLookedAtDirection){
			Show();
			NotLookedAtDirection = false;
			if(this.IsInGroup("player_bullet") || this.IsInGroup("player_launched_grenade")){ // if player bullet, look at player bullet reticle
				LookAt(positionToUse);
			}
			if(this.IsInGroup("enemy_bullet")){ // if enemy bullet, look at player
				LookAt(positionToUse);
			}
		}
	}
	
	// sets the textures for the bullets to fire
	public void SetTexture(Texture2D ammoTexture){
		GetNode<Sprite2D>("Sprite2D").Texture = ammoTexture;
	}
	
	// handles the bullet's raycast and hit detection
	private void HandleRaycast(){
		if(ray.IsColliding() && !CollidedWithSomething){
			try {
				var collider = (CollisionObject2D)ray.GetCollider();
				CollidedWithSomething = true;
				if(collider.IsInGroup("BasicEnemy")){ // check if basic enemy was hit
					if(this.IsInGroup("player_bullet")){
						var enemy = (BasicEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
						QueueFree();
					}
					if(this.IsInGroup("player_launched_grenade")){
						Speed = 0;
						GetNode<Sprite2D>("Sprite2D").Hide();
						GetNode<Timer>("LGExplosionArea/ExplosionTimer").Start();
						GetNode<CollisionShape2D>("LGExplosionArea/LGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
						AnimatedExplosion.Play("lg_explosion");
						
						var enemy = (BasicEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
					}
				}
				if(collider.IsInGroup("ArmoredEnemy")){ // check if armored enemy was hit
					if(this.IsInGroup("player_bullet")){
						var enemy = (ArmoredEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
						QueueFree();
					}
					if(this.IsInGroup("player_launched_grenade")){
						Speed = 0;
						GetNode<Sprite2D>("Sprite2D").Hide();
						GetNode<Timer>("LGExplosionArea/ExplosionTimer").Start();
						GetNode<CollisionShape2D>("LGExplosionArea/LGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
						AnimatedExplosion.Play("lg_explosion");
						
						var enemy = (ArmoredEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
					}
				}
				if(collider.IsInGroup("SniperEnemy")){
					if(this.IsInGroup("player_bullet")){
						var enemy = (SniperEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
						QueueFree();
					}
					if(this.IsInGroup("player_launched_grenade")){
						Speed = 0;
						GetNode<Sprite2D>("Sprite2D").Hide();
						GetNode<Timer>("LGExplosionArea/ExplosionTimer").Start();
						GetNode<CollisionShape2D>("LGExplosionArea/LGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
						AnimatedExplosion.Play("lg_explosion");
						
						var enemy = (SniperEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
					}
				}
				if(collider.IsInGroup("BossEnemy")){
					if(this.IsInGroup("player_bullet")){
						var enemy = (BossEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
						QueueFree();
					}
					if(this.IsInGroup("player_launched_grenade")){
						Speed = 0;
						GetNode<Sprite2D>("Sprite2D").Hide();
						GetNode<Timer>("LGExplosionArea/ExplosionTimer").Start();
						GetNode<CollisionShape2D>("LGExplosionArea/LGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
						AnimatedExplosion.Play("lg_explosion");
						
						var enemy = (BossEnemy)collider;
						enemy.OnHitBoxAreaEntered(this);
					}
				}
				if(collider.IsInGroup("Player")){ // check if player was hit
					if(this.IsInGroup("enemy_bullet")){
						var player = (Player)collider;
						player.OnPlayerHitBoxEntered(this);
						QueueFree();
					}
				}
			} catch(Exception e) {
				CollidedWithSomething = true;
				// attempting to cast tilemap throws exception, thus the try-catch statement
				if(this.IsInGroup("player_launched_grenade")){
					Speed = 0;
					GetNode<Sprite2D>("Sprite2D").Hide();
					GetNode<Timer>("LGExplosionArea/ExplosionTimer").Start();
					GetNode<CollisionShape2D>("LGExplosionArea/LGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, false);
					AnimatedExplosion.Play("lg_explosion");
				}
			}
		}
	}
	
	// when colliding with walls of tilemap
	private void OnBodyEntered(Node2D body) {
		if(string.Equals(body.Name, "TileMap")){
			QueueFree();
		}
	}
	
	// bullets fade away after 10 seconds
	private void OnFadeAwayTimerTimeout() {
		QueueFree();
	}
	
	private void OnLGExplosionTimeout() {
		QueueFree();
	}
}

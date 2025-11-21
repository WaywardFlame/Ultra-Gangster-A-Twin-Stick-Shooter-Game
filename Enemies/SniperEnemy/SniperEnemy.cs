using Godot;
using System;

public partial class SniperEnemy : CharacterBody2D {
	[Signal] public delegate void DeathEventHandler();
	
	[Export] public bool PlayerDetected = false;
	[Export] public Stats EnemyStats;
	[Export] public int Speed { get; set; } = 70;
	[Export] public Weapon Gun;
	[Export] public PackedScene CurrentBullet;
	
	private Node2D player;
	private PolyphonicAudioPlayer audioPlayer;
	private AnimatedSprite2D SEAnimations;
	private AnimatedSprite2D VFXAnimations;
	private string enemyState = "idle";
	private double canFireTimer = 0.0;
	private bool canReload = true;
	private bool NotStunned = true;
	private NavigationAgent2D NavAgent;
	private Timer StunTimer;
	private float randomNum;
	
	private bool gettingHit = false;
	
	public override void _Ready(){
		player = (Node2D)GetTree().GetNodesInGroup("Player")[0];
		audioPlayer = (PolyphonicAudioPlayer)GetNode<AudioStreamPlayer2D>("PolyphonicAudioPlayer");
		SEAnimations = GetNode<AnimatedSprite2D>("SEAnimations");
		VFXAnimations = GetNode<AnimatedSprite2D>("VFXAnimations");
		NavAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
		StunTimer = GetNode<Timer>("StunTimer");
	}
	
	public override void _PhysicsProcess(double delta){
		randomNum = (float)GD.RandRange(0.9, 1.1);
		audioPlayer.PitchScale = randomNum;
		if(NotStunned){
			if(PlayerDetected){
				canFireTimer += delta;
				LookAt(player.Position);
				if(Position.DistanceTo(player.Position) >= 100.0f){
					enemyState = "walking";
					//Velocity = (player.GlobalPosition - GlobalPosition).Normalized() * Speed;
					var direction = GlobalPosition.DirectionTo(NavAgent.GetNextPathPosition());
					Velocity = direction.Normalized() * Speed;
					MoveAndSlide();
				} else {
					enemyState = "idle";
				}
			}
			FireWeapon();
			CheckReload();
		}
		PlayAnimations();
	}
	
	// fires current weapon of the enemy
	private void FireWeapon(){
		if(PlayerDetected
		&& canFireTimer >= Gun.FireRate
		&& Gun.AmmoClip > 0){
			Bullet bullet = (Bullet)CurrentBullet.Instantiate(); // creates bullet instance
			bullet.SetTexture(Gun.AmmoTexture); // sets bullet texture
			bullet.positionToUse = player.GlobalPosition; // for bullet to look at player position
			GetParent().AddChild(bullet); // adds bullet to scene
			bullet.Speed = Gun.BulletSpeed; // sets enemy bullet speed
			bullet.GlobalPosition = GetNode<Marker2D>("ShootFromPoint").GlobalPosition; // sets position
			bullet.direction = (player.GlobalPosition - GetNode<Marker2D>("ShootFromPoint").GlobalPosition).Normalized(); // gets and normalizes direction
			
			bullet.AddToGroup("enemy_bullet"); // adds bullet to enemy_bullet group
			canFireTimer = 0; // resets canFireTimer
			Gun.AmmoClip--; // decrements AmmoClip of the current weapon
			//GD.Print(Gun.AmmoClip);
			
			audioPlayer.PlaySoundEffectFromLibrary("gun_shoot");
			SEAnimations.Play("sniper_shoot");
		}
	}
	
	// checks if enemy can reload their weapon
	// FIXME: consider adding UI indication if enemy is reloading
	private void CheckReload(){
		if(Gun.AmmoClip <= 0 && canReload){
			canReload = false;
			GetNode<Timer>("ReloadTimer").Start(); // starts reload timer
		}
	}
	
	// plays enemy animations
	public void PlayAnimations(){
		if(string.Equals(enemyState, "idle")){ // idle animations
			SEAnimations.Play("sniper_idle");
		} else if(string.Equals(enemyState, "walking")){ // walking animations
			SEAnimations.Play("sniper_walk");
		}
	}
	
	// recalculates the enemy path
	private void OnPathTimerTimeout() {
		if(PlayerDetected){
			NavAgent.TargetPosition = player.GlobalPosition;
		}
	}
	
	// checks whether or not player has entered detection area
	// FIXME: consider call group for separate function to detect player
	private void OnPlayerDetectionAreaEntered(Node2D body) {
		if(!PlayerDetected){
			if(string.Equals(body.Name, "Player")){ // checks for players
				PlayerDetected = true;
				enemyState = "walking";
			}
		}
	}
	
	// checks if enemy was hit by player bullet
	// does not apply to hitbox area, just didn't want to refactor signals and associated names
	public void OnHitBoxAreaEntered(Area2D body) {
		if(!PlayerDetected){
			PlayerDetected = true;
			enemyState = "walking";
		}
		// perform hit calculation
		if(body.IsInGroup("player_bullet")){
			if(!EnemyStats.invincible){
				if(EnemyStats.Armor > 0){ // with armor calculation
					EnemyStats.Armor -= 5;
					if(EnemyStats.Armor < 0){
						EnemyStats.Armor = 0;
					}
					EnemyStats.Health -= 10;
				} else { // no armor calculation
					EnemyStats.Health -= 20;
				}
				VFXAnimations.Play("blood_splatter");
			}
		}
		if(body.IsInGroup("player_launched_grenade")){
			if(!EnemyStats.invincible){
				if(EnemyStats.Armor > 0){
					EnemyStats.Health -= 90;
				} else {
					EnemyStats.Health -= 100;
				}
				EnemyStats.Armor -= 100;
				if(EnemyStats.Armor < 0){
					EnemyStats.Armor = 0;
				}
				
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 2.0;
				StunTimer.Start();
			}
		}
		if(EnemyStats.Health <= 0){ // check for enemy death
			Hide();
			if(!gettingHit){
				gettingHit = true;
				EmitSignal(SignalName.Death);
			}
			GetNode<CollisionShape2D>("HitBox/HBShape").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			GetNode<CollisionShape2D>("PlayerDetectionArea/PDAShape").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			GetNode<CollisionShape2D>("EnemyCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			QueueFree();
		}
	}
	
	// if hit box falls within explosion or grab area
	private void OnExplosionHit(Area2D area) {
		if(area.IsInGroup("player_hand_grenade")){ // health and armor damage
			if(!EnemyStats.invincible){
				if(EnemyStats.Armor <= 0){
					EnemyStats.Health -= 90;
				} else {
					EnemyStats.Health -= 50;
				}
				EnemyStats.Armor -= 40;
				
				
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 2.0;
				StunTimer.Start();
			}
		}
		if(area.IsInGroup("player_thermite_charge")){ // huge armor damage, moderate health damage
			if(!EnemyStats.invincible){
				EnemyStats.Armor -= 80;
				EnemyStats.Health -= 30;
				
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 6.0;
				StunTimer.Start();
			}
		}
		if(area.IsInGroup("player_grapple_hook")){ // some armor damage, one health damage
			if(!EnemyStats.invincible){
				EnemyStats.Armor -= 50;
				EnemyStats.Health -= 10;
				
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 1.0;
				StunTimer.Start();
			}
		}
		if(!PlayerDetected){
			PlayerDetected = true;
		}
		if(EnemyStats.Armor < 0){
			EnemyStats.Armor = 0;
		}
		if(EnemyStats.Health <= 0){ // check for enemy death
			Hide();
			EmitSignal(SignalName.Death);
			GetNode<CollisionShape2D>("HitBox/HBShape").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			GetNode<CollisionShape2D>("PlayerDetectionArea/PDAShape").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			GetNode<CollisionShape2D>("EnemyCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			QueueFree();
		}
	}
	
	// when reload timer times out, refills ammo clip of current weapon
	private void OnReloadTimerTimeout(){
		Gun.AmmoClip = Gun.MaxClip;
		canReload = true;
	}
	
	// when stun timer times out, unstun the enemy
	private void OnStunTimerTimeout() {
		NotStunned = true;
		if(PlayerDetected){
			enemyState = "walking";
		}
	}
	
	private void OnWalkTimerTimeout() {
		if(string.Equals(enemyState, "walking")){
			audioPlayer.PlaySoundEffectFromLibrary("enemy_walk");
		}
	}
}

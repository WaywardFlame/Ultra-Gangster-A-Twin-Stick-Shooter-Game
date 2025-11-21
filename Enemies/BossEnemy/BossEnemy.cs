using Godot;
using System;

public partial class BossEnemy : CharacterBody2D {
	[Signal] public delegate void DeathEventHandler();
	[Signal] public delegate void TriggerSecondPhaseEventHandler();
	
	[Export] public bool SecondPhase = false;
	[Export] public bool PlayerDetected = false;
	[Export] public Stats EnemyStats;
	[Export] public int Speed { get; set; } = 100;
	[Export] public Weapon[] Guns = new Weapon[2];
	[Export] public int CurrentWeapon = 0;
	[Export] public PackedScene CurrentBullet;
	
	private bool RegainingArmor = false;
	private bool PlayingArmorAnimation = false;
	private string enemyState = "idle";
	private PolyphonicAudioPlayer audioPlayer;
	private AnimatedSprite2D BossAnimations;
	private AnimatedSprite2D VFXAnimations;
	private NavigationAgent2D NavAgent; // for pathfinding
	private Node2D player;
	private double canFireTimer = 0.0;
	private bool canReload = true;
	private bool NotStunned = true;
	private Timer StunTimer;
	private float randomNum;
	
	private bool gettingHit = false;
	
	public override void _Ready(){
		player = (Node2D)GetTree().GetNodesInGroup("Player")[0];
		audioPlayer = (PolyphonicAudioPlayer)GetNode<AudioStreamPlayer2D>("PolyphonicAudioPlayer");
		BossAnimations = GetNode<AnimatedSprite2D>("BossAnimations");
		VFXAnimations = GetNode<AnimatedSprite2D>("VFXAnimations");
		NavAgent = GetNode<NavigationAgent2D>("NavigationAgent2D");
		StunTimer = GetNode<Timer>("StunTimer");
		
		GetNode<Marker2D>("Crosshairs/ShootFromPoint2").Hide();
	}
	
	public override void _Process(double delta){
		if(EnemyStats.Health <= 5000 && !SecondPhase){
			EmitSignal(SignalName.TriggerSecondPhase);
		}
		if(EnemyStats.Armor <= 0 && SecondPhase && !RegainingArmor){
			RegainingArmor = true;
			GetNode<Timer>("ArmorTimer").Start();
		}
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
				FireWeapon();
				CheckReload();
			}
		}
		if(!PlayingArmorAnimation){
			PlayAnimations();
		}
	}
	
	private void OnSecondPhaseTriggered(){
		SecondPhase = true;
		RegainingArmor = true;
		EnemyStats.invincible = true;
		PlayerDetected = false;
		enemyState = "idle";
		
		// FIXME: insert second phase transition animation here, white flash
		audioPlayer.PlaySoundEffectFromLibrary("transition");
		VFXAnimations.Play("second_phase_flash");
		GetNode<Timer>("UtilityTimer").WaitTime = 1.0;
		GetNode<Timer>("UtilityTimer").Start();
	}
	
	// fires current weapon of the enemy
	private void FireWeapon(){
		if(PlayerDetected
		&& canFireTimer >= Guns[CurrentWeapon].FireRate
		&& Guns[CurrentWeapon].AmmoClip > 0){
			for(int i = 0; i <= CurrentWeapon; i++){
				Bullet bullet = (Bullet)CurrentBullet.Instantiate(); // creates bullet instance
				bullet.SetTexture(Guns[CurrentWeapon].AmmoTexture); // sets bullet texture
				bullet.positionToUse = player.GlobalPosition; // for bullet to look at player position
				GetParent().AddChild(bullet); // adds bullet to scene
				bullet.Speed = Guns[CurrentWeapon].BulletSpeed; // sets enemy bullet speed
				if(i == 0){
					audioPlayer.PlaySoundEffectFromLibrary("gun_shoot");
					bullet.GlobalPosition = GetNode<Marker2D>("Crosshairs/ShootFromPoint").GlobalPosition; // sets position
					bullet.direction = (player.GlobalPosition - GetNode<Marker2D>("Crosshairs/ShootFromPoint").GlobalPosition).Normalized(); // gets and normalizes direction
				}
				if(i == 1){
					audioPlayer.PlaySoundEffectFromLibrary("gun_shoot");
					bullet.GlobalPosition = GetNode<Marker2D>("Crosshairs/ShootFromPoint2").GlobalPosition; // sets position
					bullet.direction = (player.GlobalPosition - GetNode<Marker2D>("Crosshairs/ShootFromPoint2").GlobalPosition).Normalized(); // gets and normalizes direction
				}
				
				bullet.AddToGroup("enemy_bullet"); // adds bullet to enemy_bullet group
				canFireTimer = 0; // resets canFireTimer
				Guns[CurrentWeapon].AmmoClip--; // decrements AmmoClip of the current weapon
				//GD.Print(Guns[CurrentWeapon].AmmoClip);
			}
		}
	}
	
	// checks if enemy can reload their weapon
	// FIXME: consider adding UI indication if enemy is reloading
	private void CheckReload(){
		if(Guns[CurrentWeapon].AmmoClip <= 0 && canReload){
			canReload = false;
			GetNode<Timer>("ReloadTimer").Start(); // starts reload timer
		}
	}
	
	// plays enemy animations
	public void PlayAnimations(){
		if(string.Equals(enemyState, "idle")){ // idle animations
			if(CurrentWeapon == 0){ // phase 1
				if(EnemyStats.Armor <= 0){
					BossAnimations.Play("boss_no_armor_rifle_idle");
				} else {
					BossAnimations.Play("boss_armor_rifle_idle");
				}
			}
			if(CurrentWeapon == 1){ // phase 2
				if(EnemyStats.Armor <= 0){
					BossAnimations.Play("boss_no_armor_double_rifle_idle");
				} else {
					BossAnimations.Play("boss_armor_double_rifle_idle");
				}
			}
		} else if(string.Equals(enemyState, "walking")){ // walking animations
			if(CurrentWeapon == 0){ // phase 1
				if(EnemyStats.Armor <= 0){
					BossAnimations.Play("boss_no_armor_rifle_walk");
				} else {
					BossAnimations.Play("boss_armor_rifle_walk");
				}
			}
			if(CurrentWeapon == 1){ // phase 2
				if(EnemyStats.Armor <= 0){
					BossAnimations.Play("boss_no_armor_double_rifle_walk");
				} else {
					BossAnimations.Play("boss_armor_double_rifle_walk");
				}
			}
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
					if(EnemyStats.Armor < 5){
						EnemyStats.Armor = 0;
					} else {
						EnemyStats.Armor -= 10;
					}
					EnemyStats.Health -= 15;
				} else { // no armor calculation
					EnemyStats.Health -= 25;
				}
				VFXAnimations.Play("blood_splatter");
			}
		}
		if(body.IsInGroup("player_launched_grenade")){
			if(!EnemyStats.invincible){
				if(EnemyStats.Armor >= 100){
					EnemyStats.Armor -= 50;
					EnemyStats.Health -= 350;
				} else {
					EnemyStats.Armor = 0;
					EnemyStats.Health -= 500;
				}
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 1.0;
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
				if(EnemyStats.Armor >= 50){
					EnemyStats.Armor -= 50;
					EnemyStats.Health -= 275;
				} else {
					EnemyStats.Armor = 0;
					EnemyStats.Health -= 350;
				}
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 2.0;
				StunTimer.Start();
			}
		}
		if(area.IsInGroup("player_thermite_charge")){ // huge armor damage, moderate health damage
			if(!EnemyStats.invincible){
				EnemyStats.Armor -= 250;
				if(EnemyStats.Armor < 0){
					EnemyStats.Armor = 0;
				}
				EnemyStats.Health -= 50;
				
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 4.0;
				StunTimer.Start();
			}
		}
		if(area.IsInGroup("player_grapple_hook")){ // some armor damage, one health damage
			if(!EnemyStats.invincible){
				EnemyStats.Armor -= 100;
				if(EnemyStats.Armor < 0){
					EnemyStats.Armor = 0;
				}
				EnemyStats.Health -= 10;
				
				NotStunned = false;
				enemyState = "idle";
				StunTimer.WaitTime = 0.75;
				StunTimer.Start();
			}
		}
		if(!PlayerDetected){
			PlayerDetected = true;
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
		Guns[CurrentWeapon].AmmoClip = Guns[CurrentWeapon].MaxClip;
		canReload = true;
	}
	
	// when stun timer times out, unstun the enemy
	private void OnStunTimerTimeout() {
		NotStunned = true;
		if(PlayerDetected && !RegainingArmor){
			enemyState = "walking";
		}
	}
	
	// when armor timer times out, check if armor can be regained
	private void OnArmorTimerTimeout() {
		if(EnemyStats.Armor <= 0){
			PlayerDetected = false;
			PlayingArmorAnimation = true;
			// insert animation to regain armor here
			BossAnimations.Play("boss_regain_armor");
			GetNode<Timer>("UtilityTimer").WaitTime = 2.0;
			GetNode<Timer>("UtilityTimer").Start();
		}
	}
	
	private void OnUtilityTimerTimeout() {
		if(PlayingArmorAnimation){
			EnemyStats.Armor = 175;
			RegainingArmor = false;
			PlayerDetected = true;
			PlayingArmorAnimation = false;
		} else {
			CurrentWeapon = 1;
			EnemyStats.Armor = 250;
			RegainingArmor = false;
			
			EnemyStats.invincible = false;
			PlayerDetected = true;
			
			GetNode<Marker2D>("Crosshairs/ShootFromPoint2").Show();
		}
	}
	
	private void OnWalkTimerTimeout() {
		if(string.Equals(enemyState, "walking")){
			audioPlayer.PlaySoundEffectFromLibrary("boss_walk");
		}
	}
}

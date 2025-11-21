using Godot;
using System;

public partial class MachineGunTurret : CharacterBody2D {
	[Signal] public delegate void DeathEventHandler();
	
	[Export] public bool FirstSwitchPulled = false;
	[Export] public bool SecondSwitchPulled = false;
	[Export] public PackedScene CurrentBullet;
	[Export] public bool PlayerDetected = false;
	[Export] public Weapon Turrets;
	
	private bool PlayingAnimation = false;
	private double canFireTimer = 0.0;
	private Node2D player;
	private Node2D MGTurret;
	private PolyphonicAudioPlayer audioPlayer;
	private AnimatedSprite2D MGAnimations;
	private Marker2D SmallGunPoint1;
	private Marker2D SmallGunPoint2;
	private Marker2D BigGunPoint;
	private RayCast2D LineOfSight;
	private float randomNum;
	
	public override void _Ready(){
		player = (Node2D)GetTree().GetNodesInGroup("Player")[0];
		audioPlayer = (PolyphonicAudioPlayer)GetNode<AudioStreamPlayer2D>("PolyphonicAudioPlayer");
		MGTurret = GetNode<Node2D>("MGTurret");
		MGAnimations = GetNode<AnimatedSprite2D>("MGTurret/MGAnimations");
		SmallGunPoint1 = GetNode<Marker2D>("MGTurret/SmallGunPoint1");
		SmallGunPoint2 = GetNode<Marker2D>("MGTurret/SmallGunPoint2");
		BigGunPoint = GetNode<Marker2D>("MGTurret/BigGunPoint");
		LineOfSight = GetNode<RayCast2D>("LineOfSight");
	}
	
	public override void _Process(double delta){
		if(FirstSwitchPulled && SecondSwitchPulled && !PlayingAnimation){
			PlayerDetected = false;
			PlayingAnimation = true;
			audioPlayer.PlaySoundEffectFromLibrary("explosion");
			MGAnimations.Play("mg_explosion");
			GetNode<Timer>("AnimationTimer").Start();
		}
	}
	
	public override void _PhysicsProcess(double delta){
		randomNum = (float)GD.RandRange(0.8, 1.2);
		audioPlayer.PitchScale = randomNum;
		if(!PlayingAnimation){
			if(PlayerDetected){
				canFireTimer += delta;
				LineOfSight.LookAt(player.GlobalPosition);
				MGTurret.LookAt(player.GlobalPosition);
				CheckLineOfSight();
			} else {
				MGAnimations.Play("mg_idle");
			}
		}
	}
	
	private void CheckLineOfSight(){
		if(LineOfSight.IsColliding()){
			try {
				var collider = (CollisionObject2D)LineOfSight.GetCollider();
				if(collider.IsInGroup("Player") && canFireTimer >= Turrets.FireRate){
					for(int i = 0; i < 3; i++){
						Bullet bullet = (Bullet)CurrentBullet.Instantiate();
						bullet.SetTexture(Turrets.AmmoTexture);
						bullet.positionToUse = player.GlobalPosition;
						bullet.Speed = Turrets.BulletSpeed;
						GetParent().AddChild(bullet);
						if(i == 0){
							bullet.GlobalPosition = SmallGunPoint1.GlobalPosition;
							bullet.direction = (player.GlobalPosition - SmallGunPoint1.GlobalPosition).Normalized();
						} else if(i == 1){
							bullet.GlobalPosition = SmallGunPoint2.GlobalPosition;
							bullet.direction = (player.GlobalPosition - SmallGunPoint2.GlobalPosition).Normalized();
						} else if(i == 2){
							bullet.GlobalPosition = BigGunPoint.GlobalPosition;
							bullet.direction = (player.GlobalPosition - BigGunPoint.GlobalPosition).Normalized();
						}
						bullet.AddToGroup("enemy_bullet");
					}
					audioPlayer.PlaySoundEffectFromLibrary("gun_shoot");
					canFireTimer = 0.0;
				}
			} catch(Exception e){
				// do nothing
			}
		}
	}
	
	private void OnDetectionAreaEntered(Node2D body) {
		if(!PlayerDetected && body.IsInGroup("Player")){
			PlayerDetected = true;
		}
	}
	
	private void OnDetectedAreaExitted(Node2D body) {
		if(PlayerDetected && body.IsInGroup("Player")){
			PlayerDetected = false;
		}
	}
	
	private void OnSwitchFlip(long SwitchNum){
		if(SwitchNum == 1){
			FirstSwitchPulled = true;
		}
		if(SwitchNum == 2){
			SecondSwitchPulled = true;
		}
	}
	
	private void OnAnimationTimerTimeout(){
		Hide();
		EmitSignal(SignalName.Death);
		GetNode<CollisionShape2D>("MGCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		QueueFree();
	}
}

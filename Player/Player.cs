using Godot;
using System;

// class for the player character
public partial class Player : CharacterBody2D {
	// custom signals
	[Signal] public delegate void DeathEventHandler();
	[Signal] public delegate void HealthChangeEventHandler(int health);
	[Signal] public delegate void ArmorChangeEventHandler(int armor);
	[Signal] public delegate void AmmoChangeEventHandler(int clip, int amount);
	[Signal] public delegate void ItemChangeEventHandler(int items, string itemName);
	[Signal] public delegate void ReloadingEventHandler();
	
	// player export variables
	[Export] public int Speed { get; set; } = 300;
	[Export] public Weapon[] Guns = new Weapon[4];
	[Export] public int CurrentWeapon { get; set; } = 0;
	[Export] public PackedScene CurrentBullet;
	[Export] public Stats PlayerStats;
	
	// item scenes
	[Export] public PackedScene GrenadeScene;
	[Export] public PackedScene ThermiteScene;
	[Export] public PackedScene GrappleScene;
	
	// player items
	[Export] public PackedScene ItemScene;
	[Export] public Throwable[] Items = new Throwable[3];
	[Export] public int CurrentThrowable = 0;
	
	// player instance variables
	private PolyphonicAudioPlayer audioPlayer;
	private AnimatedSprite2D animatedSprite;
	private AnimatedSprite2D VFXAnimations;
	private string playerState;
	private bool dodgingOrThrowing = false;
	private bool canReload = true;
	private double canFireTimer = 0.0;
	private Vector2 AimDirection = Vector2.Zero;
	private float randomNum; // for audio stream pitch scale
	
	// when ready / scene loaded
	// FIXME: factor in save data
	public override void _Ready(){
		ItemScene = GrenadeScene; // default item scene
		audioPlayer = (PolyphonicAudioPlayer)GetNode<AudioStreamPlayer2D>("PolyphonicAudioPlayer");
		animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		VFXAnimations = GetNode<AnimatedSprite2D>("VFXAnimations");
		
		// updates UI with initial values
		EmitSignal(SignalName.HealthChange, PlayerStats.Health);
		EmitSignal(SignalName.ArmorChange, PlayerStats.Armor);
		EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
		if(Items[CurrentThrowable].HasItem){
			EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Grenade");
		} else {
			EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, " ");
		}
	}
	
	// primarily used to check mouse movement, and thus mouse aiming
	public override void _Input(InputEvent @event){
		if(@event is InputEventMouseMotion){
			LookAt(GetGlobalMousePosition());
			RotationDegrees += 90;
		}
	}
	
	// actions to check / do every frame
	public override void _PhysicsProcess(double delta){
		canFireTimer += delta;
		
		// adjust audio stream pitch scale
		// make sounds less repetitive, supposedly
		randomNum = (float)GD.RandRange(0.9, 1.1);
		audioPlayer.PitchScale = randomNum;
		
		// character movement
		Vector2 direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");
		Velocity = direction * Speed;
		MoveAndSlide();
		
		// player controller aiming
		PlayerAiming();
		
		// actions
		CheckSpecialAction();
		CheckWeaponSwitch();
		CheckThrowableSwitch();
		FireWeapon();
		
		// animations
		PlayAnimation(direction);
	}
	
	public void UpdateUI(){
		EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
		
		if(CurrentThrowable == 0 && Items[CurrentThrowable].HasItem){
			EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Grenade");
		} else if(CurrentThrowable == 1){
			EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Thermite");
		} else if(CurrentThrowable == 2){
			EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Hook");
		} else {
			EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, " ");
		}
	}
	
	private void PlayerAiming(){
		Vector2 NewPosition = GetGlobalMousePosition();
		AimDirection = Input.GetVector("rstick_left", "rstick_right", "rstick_up", "rstick_down");
		if(AimDirection != Vector2.Zero){
			GlobalRotation = AimDirection.Angle();
			RotationDegrees += 90;
		}
	}
	
	// special actions for the player
	private void CheckSpecialAction(){
		if(dodgingOrThrowing == false){ // checks if player is currently dodging or throwing something
			if(Input.IsActionJustPressed("dodge")){ // if player is dodging
				dodgingOrThrowing = true;
				PlayerStats.invincible = true;
				animatedSprite.Play("player_dodge");
				GetNode<Timer>("DodgeThrowTimer").Start();
				GetNode<Timer>("InvincibilityTimer").Start();
			}
			if(Input.IsActionJustPressed("throw_item")){ // if player is attempting to throw something
				ThrowItem();
			}
			if(Input.IsActionJustPressed("reload") && canReload){ // if player can reload
				PerformReload();
			}
		}
	}
	
	// switch player weapons based on input
	// updates UI accordingly
	private void CheckWeaponSwitch(){
		if(Input.IsActionPressed("switch_weapon_pistol")){ // switches to pistol
			CurrentWeapon = 0;
			EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
		}
		if(Input.IsActionPressed("switch_weapon_assault_rifle") && Guns[1].HasGun){ // switches to rifle
			CurrentWeapon = 1;
			EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
		}
		if(Input.IsActionPressed("switch_weapon_shotgun") && Guns[2].HasGun){ // switches to shotgun
			CurrentWeapon = 2;
			EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
		}
		if(Input.IsActionPressed("switch_weapon_grenade_launcher") && Guns[3].HasGun){ // switches to launcher
			CurrentWeapon = 3;
			EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
		}
	}
	
	// switch player throwable based on input
	private void CheckThrowableSwitch(){
		if(Input.IsActionJustPressed("switch_items")){
			if(CurrentThrowable == 0){ // if currently hand grenade, swap to thermite
				if(Items[1].HasItem && (Items[1].Amount > 0 || Items[1].InfiniteAmmo)){
					CurrentThrowable = 1;
					ItemScene = ThermiteScene;
				} else if(Items[2].HasItem && (Items[2].Amount > 0 || Items[2].InfiniteAmmo)){
					CurrentThrowable = 2;
					ItemScene = GrappleScene;
				}
			} else if(CurrentThrowable == 1){ // if currently thermite, swap to grapple
				if(Items[2].HasItem && (Items[2].Amount > 0 || Items[2].InfiniteAmmo)){
					CurrentThrowable = 2;
					ItemScene = GrappleScene;
				} else if(Items[0].HasItem && (Items[0].Amount > 0 || Items[0].InfiniteAmmo)){
					CurrentThrowable = 0;
					ItemScene = GrenadeScene;
				}
			} else if(CurrentThrowable == 2){ // if currently grapple, swap to hand grenade
				if(Items[0].HasItem && (Items[0].Amount > 0 || Items[0].InfiniteAmmo)){
					CurrentThrowable = 0;
					ItemScene = GrenadeScene;
				} else if(Items[1].HasItem && (Items[1].Amount > 0 || Items[1].InfiniteAmmo)){
					CurrentThrowable = 1;
					ItemScene = ThermiteScene;
				}
			}
			
			// updates UI
			if(CurrentThrowable == 0){
				EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Grenade");
			} else if(CurrentThrowable == 1){
				EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Thermite");
			} else if(CurrentThrowable == 2){
				EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Hook");
			}
		}
	}
	
	// fire player's current weapon
	private void FireWeapon(){
		if(Input.IsActionPressed("shoot_weapon") 
		&& canFireTimer >= Guns[CurrentWeapon].FireRate
		&& Guns[CurrentWeapon].AmmoClip > 0){
			if(CurrentWeapon == 0 || CurrentWeapon == 1){
				Bullet bullet = (Bullet)CurrentBullet.Instantiate();
				bullet.SetTexture(Guns[CurrentWeapon].AmmoTexture);
				GetParent().AddChild(bullet);
				//bullet.GlobalPosition = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				bullet.GlobalPosition = GlobalPosition;
				bullet.positionToUse = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				bullet.direction = Vector2.FromAngle((this.Rotation - Mathf.DegToRad(90)) + Mathf.DegToRad(0));
				
				bullet.AddToGroup("player_bullet"); // adds bullet to player_bullet group
				if(CurrentWeapon == 0){ // pistol firing animation and sound
					audioPlayer.PlaySoundEffectFromLibrary("pistol_shoot");
					animatedSprite.Play("pistol_shoot");
				}
				if(CurrentWeapon == 1){ // rifle firing animation and sound
					audioPlayer.PlaySoundEffectFromLibrary("rifle_shoot");
					animatedSprite.Play("rifle_shoot");
				}
			}
			if(CurrentWeapon == 2){ // fire shotgun
				int[] tempArray = {-10, -5, 0, 5, 10};
				// to create spread shot, multiple bullets required
				foreach(int angle in tempArray){
					Bullet pellet = (Bullet)CurrentBullet.Instantiate();
					pellet.SetTexture(Guns[CurrentWeapon].AmmoTexture);
					GetParent().AddChild(pellet);
					//pellet.GlobalPosition = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
					pellet.GlobalPosition = GlobalPosition;
					pellet.positionToUse = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
					// spread shot means different way to get direction required
					// if I had known the direction sprites had to face in godot before
					// I created the player sprite, then the Mathf.DegToRad(90) would not be necessary
					pellet.direction = Vector2.FromAngle((this.Rotation - Mathf.DegToRad(90)) + Mathf.DegToRad(angle));
					pellet.AddToGroup("player_bullet");
				}
				audioPlayer.PlaySoundEffectFromLibrary("shotgun_shoot");
				animatedSprite.Play("shotgun_shoot"); // shotgun firing animation
			}
			if(CurrentWeapon == 3){ // fire grenade launcher
				Bullet grenade = (Bullet)CurrentBullet.Instantiate();
				grenade.IsLaunchedGrenade = true;
				grenade.SetTexture(Guns[CurrentWeapon].AmmoTexture);
				GetParent().AddChild(grenade);
				//grenade.GlobalPosition = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				grenade.GlobalPosition = GlobalPosition;
				grenade.positionToUse = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				grenade.direction = Vector2.FromAngle((this.Rotation - Mathf.DegToRad(90)) + Mathf.DegToRad(0));
				grenade.AddToGroup("player_launched_grenade");
				audioPlayer.PlaySoundEffectFromLibrary("gl_shoot");
				animatedSprite.Play("grenade_launcher_shoot"); // grenade launcher firing animation
			}
			canFireTimer = 0; // resets canFireTimer
			Guns[CurrentWeapon].AmmoClip--; // decrements ammo clip of current weapon
			EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount); // updates UI
		}
	}
	
	// throw currently equipped item
	private void ThrowItem(){
		if((Items[CurrentThrowable].InfiniteAmmo)
		|| (Items[CurrentThrowable].HasItem && Items[CurrentThrowable].Amount > 0)){
			dodgingOrThrowing = true; // player is throwing something, set dodgingOrThrowing to true
			animatedSprite.Play("player_throw_item"); // play throw animation
			GetNode<Timer>("DodgeThrowTimer").Start(); // start dodge throw timer
			if(CurrentThrowable != 2){ // decrements amount of item if not the grapple
				Items[CurrentThrowable].Amount--;
			}
			if(CurrentThrowable == 0){
				EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Grenade");
			} else if(CurrentThrowable == 1){
				EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Thermite");
			} else if(CurrentThrowable == 2){
				EmitSignal(SignalName.ItemChange, Items[CurrentThrowable].Amount, "Hook");
			}
			
			// create instance of item, add to scene, set position, set direction
			if(CurrentThrowable == 0){
				HandGrenade grenade = (HandGrenade)ItemScene.Instantiate();
				GetParent().AddChild(grenade);
				grenade.ExplosionArea.AddToGroup("player_hand_grenade");
				//grenade.GlobalPosition = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				grenade.GlobalPosition = GlobalPosition;
				grenade.positionToUse = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				grenade.direction = Vector2.FromAngle((this.Rotation - Mathf.DegToRad(90)) + Mathf.DegToRad(0));
			} else if(CurrentThrowable == 1){
				Thermite charge = (Thermite)ItemScene.Instantiate();
				GetParent().AddChild(charge);
				charge.ExplosionArea.AddToGroup("player_thermite_charge");
				//charge.GlobalPosition = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				charge.GlobalPosition = GlobalPosition;
				charge.positionToUse = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				charge.direction = Vector2.FromAngle((this.Rotation - Mathf.DegToRad(90)) + Mathf.DegToRad(0));
			} else if(CurrentThrowable == 2){
				GrappleHook grapple = (GrappleHook)ItemScene.Instantiate();
				GetParent().AddChild(grapple);
				grapple.GrabArea.AddToGroup("player_grapple_hook");
				audioPlayer.PlaySoundEffectFromLibrary("hook_throw");
				//grapple.GlobalPosition = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				grapple.GlobalPosition = GlobalPosition;
				grapple.positionToUse = GetNode<Marker2D>("BulletSpawn").GlobalPosition;
				grapple.direction = Vector2.FromAngle((this.Rotation - Mathf.DegToRad(90)) + Mathf.DegToRad(0));
			}
		}
	}
	
	// perform player reload
	private void PerformReload(){
		if((Guns[CurrentWeapon].AmmoClip < Guns[CurrentWeapon].MaxClip)
		&& (Guns[CurrentWeapon].AmmoAmount > 0)
		&& !Guns[CurrentWeapon].InfiniteAmmo){ // if player has ammo
			if(Guns[CurrentWeapon].AmmoAmount < Guns[CurrentWeapon].MaxClip){ // if ammo amount less than max clip
				if(Guns[CurrentWeapon].AmmoClip == 0){
					Guns[CurrentWeapon].AmmoClip = Guns[CurrentWeapon].AmmoAmount;
					Guns[CurrentWeapon].AmmoAmount -= Guns[CurrentWeapon].AmmoAmount;
				} else {
					int difference = Guns[CurrentWeapon].MaxClip - Guns[CurrentWeapon].AmmoClip;
					if(Guns[CurrentWeapon].AmmoAmount <= difference){
						Guns[CurrentWeapon].AmmoClip += Guns[CurrentWeapon].AmmoAmount;
						Guns[CurrentWeapon].AmmoAmount -= Guns[CurrentWeapon].AmmoAmount;
					} else {
						Guns[CurrentWeapon].AmmoClip += difference;
						Guns[CurrentWeapon].AmmoAmount -= difference;
					}
				}
				EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
				// updates UI
				EmitSignal(SignalName.Reloading);
				canReload = false;
				GetNode<Timer>("ReloadTimer").Start();
			} else { // if ammo ammount not less than max clip
				Guns[CurrentWeapon].AmmoAmount -= (Guns[CurrentWeapon].MaxClip - Guns[CurrentWeapon].AmmoClip);
				Guns[CurrentWeapon].AmmoClip = Guns[CurrentWeapon].MaxClip;
				EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
				// updates UI
				EmitSignal(SignalName.Reloading);
				canReload = false;
				GetNode<Timer>("ReloadTimer").Start();
			}
		} else if(Guns[CurrentWeapon].InfiniteAmmo){ // if weapon has infinite ammo set
			Guns[CurrentWeapon].AmmoClip = Guns[CurrentWeapon].MaxClip;
			EmitSignal(SignalName.AmmoChange, Guns[CurrentWeapon].AmmoClip, Guns[CurrentWeapon].AmmoAmount);
			// updates UI
			EmitSignal(SignalName.Reloading);
			canReload = false;
			GetNode<Timer>("ReloadTimer").Start();
		}
	}
	
	// play player animations
	private void PlayAnimation(Vector2 direction){
		// determines player state based on direction of movement
		if(direction.X == 0 && direction.Y == 0){
			playerState = "idle";
		} else if(direction.X != 0 || direction.Y != 0){
			playerState = "walking";
		}
		
		// determine which movement animation to play
		if(dodgingOrThrowing == false && !Input.IsActionPressed("shoot_weapon")){
			if(string.Equals(playerState, "idle")){ // idle animations
				if(string.Equals(Guns[CurrentWeapon].Gun, "pistol")){
					animatedSprite.Play("pistol_idle");
				}
				if(string.Equals(Guns[CurrentWeapon].Gun, "rifle")){
					animatedSprite.Play("rifle_idle");
				}
				if(string.Equals(Guns[CurrentWeapon].Gun, "shotgun")){
					animatedSprite.Play("shotgun_idle");
				}
				if(string.Equals(Guns[CurrentWeapon].Gun, "grenade_launcher")){
					animatedSprite.Play("grenade_launcher_idle");
				}
			} else if(string.Equals(playerState, "walking") && !Input.IsActionPressed("shoot_weapon")){ // walking animations
				if(string.Equals(Guns[CurrentWeapon].Gun, "pistol")){
					animatedSprite.Play("pistol_walk");
				}
				if(string.Equals(Guns[CurrentWeapon].Gun, "rifle")){
					animatedSprite.Play("rifle_walk");
				}
				if(string.Equals(Guns[CurrentWeapon].Gun, "shotgun")){
					animatedSprite.Play("shotgun_walk");
				}
				if(string.Equals(Guns[CurrentWeapon].Gun, "grenade_launcher")){
					animatedSprite.Play("grenade_launcher_walk");
				}
			}
		}
	}
	
	// when dodging or throwing action is over
	private void OnDodgeThrowTimerTimeout() {
		dodgingOrThrowing = false;
	}
	
	// when invincibility after dodging is over
	private void OnInvincibilityTimerTimeout() {
		PlayerStats.invincible = false;
	}
	
	private void OnReloadTimerTimeout(){
		canReload = true;
	}
	
	private void OnSoundWalkTimerTimeout() {
		if(string.Equals(playerState, "walking")){
			audioPlayer.PlaySoundEffectFromLibrary("player_walk");
		}
	}
	
	// when the player is hit by enemy attack
	public void OnPlayerHitBoxEntered(Area2D body) {
		// perform hit calculation
		if(!PlayerStats.invincible){
			if(PlayerStats.Armor > 0){ // with armor calculation
				if(PlayerStats.Armor < 5){
					PlayerStats.Armor = 0;
				} else {
					PlayerStats.Armor -= 5;
				}
				PlayerStats.Health -= 5;
				EmitSignal(SignalName.ArmorChange, PlayerStats.Armor);
			} else { // no armor calculation
				PlayerStats.Health -= 10;
			}
			VFXAnimations.Play("blood_splatter");
			EmitSignal(SignalName.HealthChange, PlayerStats.Health);
		}
		if(PlayerStats.Health <= 0){ // check for player death
			Hide();
			EmitSignal(SignalName.Death);
			GetNode<CollisionShape2D>("PickupArea/CollisionShape2D").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
			GetNode<CollisionShape2D>("PlayerCollision").SetDeferred(CollisionShape2D.PropertyName.Disabled, true);
		}
	}
	
	private void OnPickupAreaEntered(Area2D area){
		if(area.IsInGroup("health_pickup") && PlayerStats.Health < 100){
			PlayerStats.Health += ((PickupBox)area).HealthToGive;
			if(PlayerStats.Health > 100){
				PlayerStats.Health = 100;
			}
			EmitSignal(SignalName.HealthChange, PlayerStats.Health);
			area.QueueFree();
		}
		if(area.IsInGroup("armor_pickup") && PlayerStats.Armor < 100){
			PlayerStats.Armor += ((PickupBox)area).ArmorToGive;
			if(PlayerStats.Armor > 100){
				PlayerStats.Armor = 100;
			}
			EmitSignal(SignalName.ArmorChange, PlayerStats.Armor);
			area.QueueFree();
		}
		if(area.IsInGroup("rifle_ammo_pickup") && Guns[1].HasGun && Guns[1].AmmoAmount < Guns[1].MaxAmount){
			Guns[1].AmmoAmount += ((PickupBox)area).AmmoToGive;
			if(Guns[1].AmmoAmount > Guns[1].MaxAmount){
				Guns[1].AmmoAmount = Guns[1].MaxAmount;
			}
			if(CurrentWeapon == 1){
				EmitSignal(SignalName.AmmoChange, Guns[1].AmmoClip, Guns[1].AmmoAmount);
			}
			area.QueueFree();
		}
		if(area.IsInGroup("shotgun_ammo_pickup") && Guns[2].HasGun && Guns[2].AmmoAmount < Guns[2].MaxAmount){
			Guns[2].AmmoAmount += ((PickupBox)area).AmmoToGive;
			if(Guns[2].AmmoAmount > Guns[2].MaxAmount){
				Guns[2].AmmoAmount = Guns[2].MaxAmount;
			}
			if(CurrentWeapon == 2){
				EmitSignal(SignalName.AmmoChange, Guns[2].AmmoClip, Guns[2].AmmoAmount);
			}
			area.QueueFree();
		}
		if(area.IsInGroup("shotgun_weapon")){
			Guns[2].HasGun = true;
			CurrentWeapon = 2;
			EmitSignal(SignalName.AmmoChange, Guns[2].AmmoClip, Guns[2].AmmoAmount);
			area.QueueFree();
		}
		if(area.IsInGroup("gl_ammo_pickup") && Guns[3].HasGun && Guns[3].AmmoAmount < Guns[3].MaxAmount){
			Guns[3].AmmoAmount += ((PickupBox)area).AmmoToGive;
			if(Guns[3].AmmoAmount > Guns[3].MaxAmount){
				Guns[3].AmmoAmount = Guns[3].MaxAmount;
			}
			if(CurrentWeapon == 3){
				EmitSignal(SignalName.AmmoChange, Guns[3].AmmoClip, Guns[3].AmmoAmount);
			}
			area.QueueFree();
		}
		if(area.IsInGroup("gr_item_pickup") && Items[0].Amount < Items[0].MaxAmount){
			Items[0].Amount += ((PickupBox)area).ItemToGive;
			if(Items[0].Amount > Items[0].MaxAmount){
				Items[0].Amount = Items[0].MaxAmount;
			}
			if(!Items[0].HasItem){
				Items[0].HasItem = true;
			}
			if(CurrentThrowable == 0){
				EmitSignal(SignalName.ItemChange, Items[0].Amount, "Grenade");
			}
			area.QueueFree();
		}
		if(area.IsInGroup("th_item_pickup") && Items[1].Amount < Items[1].MaxAmount){
			Items[1].Amount += ((PickupBox)area).ItemToGive;
			if(Items[1].Amount > Items[1].MaxAmount){
				Items[1].Amount = Items[1].MaxAmount;
			}
			if(!Items[1].HasItem){
				Items[1].HasItem = true;
			}
			if(CurrentThrowable == 1){
				EmitSignal(SignalName.ItemChange, Items[1].Amount, "Thermite");
			}
			area.QueueFree();
		}
	}
}

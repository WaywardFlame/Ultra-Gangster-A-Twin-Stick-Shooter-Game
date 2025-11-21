using Godot;
using System;

public partial class HUD : Control {
	private HealthUI HealthPanel;
	private ArmorUI ArmorPanel;
	private AmmoUI AmmoPanel;
	private ItemUI ItemPanel;
	private Label ReloadLabel;
	
	public override void _Ready(){
		HealthPanel = (HealthUI)GetNode<Panel>("HealthPanel");
		ArmorPanel = (ArmorUI)GetNode<Panel>("ArmorPanel");
		AmmoPanel = (AmmoUI)GetNode<Panel>("AmmoPanel");
		ItemPanel = (ItemUI)GetNode<Panel>("ItemPanel");
		ReloadLabel = GetNode<Label>("ReloadLabel");
	}
	
	private void OnPlayerHealthChange(long health) {
		HealthPanel.UpdateHealth(health);
	}
	
	private void OnPlayerArmorChange(long armor) {
		ArmorPanel.UpdateArmor(armor);
	}
	
	private void OnPlayerAmmoChange(long clip, long amount) {
		AmmoPanel.UpdateAmmo(clip, amount);
	}
	
	private void OnPlayerItemChange(long items, string itemName) {
		ItemPanel.UpdateItem(items, itemName);
	}
	
	async private void OnPlayerReloading() {
		ReloadLabel.Text = "Reloading";
		await ToSignal(GetTree().CreateTimer(0.25), SceneTreeTimer.SignalName.Timeout);
		ReloadLabel.Text = "Reloading.";
		await ToSignal(GetTree().CreateTimer(0.25), SceneTreeTimer.SignalName.Timeout);
		ReloadLabel.Text = "Reloading..";
		await ToSignal(GetTree().CreateTimer(0.25), SceneTreeTimer.SignalName.Timeout);
		ReloadLabel.Text = "Reloading...";
		await ToSignal(GetTree().CreateTimer(0.25), SceneTreeTimer.SignalName.Timeout);
		ReloadLabel.Text = "";
	}
}

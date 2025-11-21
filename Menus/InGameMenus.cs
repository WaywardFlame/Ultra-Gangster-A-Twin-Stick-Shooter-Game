using Godot;
using System;

public partial class InGameMenus : CanvasLayer {
	private PauseMenu pauseMenu;
	private OptionsMenu optionsMenu;
	private ViewControlsMenu viewControlsMenu;
	private ResolutionMenu resolutionMenu;
	private QuitMenu quitMenu;
	
	public override void _Ready(){
		pauseMenu = (PauseMenu)GetNode<Control>("Pause Menu");
		optionsMenu = (OptionsMenu)GetNode<Control>("Options Menu");
		viewControlsMenu = (ViewControlsMenu)GetNode<Control>("ViewControlsMenu");
		resolutionMenu = (ResolutionMenu)GetNode<Control>("ResolutionMenu");
		quitMenu = (QuitMenu)GetNode<Control>("QuitMenu");
		
		pauseMenu.Hide();
		optionsMenu.Hide();
		viewControlsMenu.Hide();
		resolutionMenu.Hide();
		quitMenu.Hide();
	}
	
	public void PauseGame(){
		pauseMenu.Show();
		GetTree().Paused = true;
		pauseMenu.TriggerFocus();
	}
	
	private void OnOpenOptions() {
		optionsMenu.Show();
		optionsMenu.TriggerFocus();
	}
	
	private void OnOptionsMenuBackButton() {
		optionsMenu.Hide();
		pauseMenu.Show();
		pauseMenu.TriggerFocus();
	}
	
	private void OnOptionsMenuResolutionButton() {
		optionsMenu.Hide();
		resolutionMenu.Show();
		resolutionMenu.TriggerFocus();
	}
	
	private void OnOptionsMenuViewControlsButton() {
		optionsMenu.Hide();
		viewControlsMenu.Show();
		viewControlsMenu.TriggerFocus();
	}
	
	private void OnViewControlsBackButton() {
		viewControlsMenu.Hide();
		optionsMenu.Show();
		optionsMenu.TriggerFocus();
	}
	
	private void OnResolutionMenuBackButton() {
		resolutionMenu.Hide();
		optionsMenu.Show();
		optionsMenu.TriggerFocus();
	}
	
	private void OnQuitMenuBackButton() {
		quitMenu.Hide();
		pauseMenu.Show();
		pauseMenu.TriggerFocus();
	}
	
	private void OnPauseMenuQuitButton() {
		pauseMenu.Hide();
		quitMenu.Show();
		quitMenu.TriggerFocus();
	}
}

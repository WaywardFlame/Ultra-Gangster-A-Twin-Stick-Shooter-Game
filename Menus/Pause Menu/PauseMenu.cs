using Godot;

public partial class PauseMenu : Control {
	[Signal] public delegate void OpenOptionsEventHandler();
	[Signal] public delegate void QuitButtonEventHandler();
	
	public void TriggerFocus(){
		GetNode<Button>("MarginContainer/VBoxContainer/Resume").GrabFocus();
	}
	
	private void OnResumePressed() {
		Hide();
		GetTree().Paused = false;
	}
	
	private void OnOptionsPressed() {
		Hide();
		EmitSignal(SignalName.OpenOptions);
	}
	
	private void OnQuitPressed() {
		EmitSignal(SignalName.QuitButton);
	}
}

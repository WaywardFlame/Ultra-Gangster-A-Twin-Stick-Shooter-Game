using Godot;
using System;

public partial class PolyphonicAudioPlayer : AudioStreamPlayer2D {
	[Export] public AudioLibrary audioLibrary;
	
	public void PlaySoundEffectFromLibrary(string tag){
		if(tag != null){
			AudioStream audioStream = audioLibrary.GetAudioStream(tag);
			if(!Playing){
				Play();
			}
			AudioStreamPlaybackPolyphonic polyphonicStreamPlayback = (AudioStreamPlaybackPolyphonic)GetStreamPlayback();
			polyphonicStreamPlayback.PlayStream(audioStream);
		} else {
			GD.Print("no tag provided, cannot play sound effect");
		}
	}
}

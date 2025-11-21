using Godot;
using System;

// a sort of dictionary-like resource for
// looking for and storing sound effects 
[GlobalClass]
public partial class AudioLibrary : Resource {
	[Export] public SoundEffect[] soundEffects;
	
	public AudioStream GetAudioStream(string tag){
		int index = -1;
		if(tag != null){
			foreach(SoundEffect sound in soundEffects){
				index++;
				if(string.Equals(sound.tag, tag)){
					break;
				}
			}
			return soundEffects[index].stream;
		} else {
			GD.Print("no tag provided, cannot get sound effect");
			return null;
		}
	}
}

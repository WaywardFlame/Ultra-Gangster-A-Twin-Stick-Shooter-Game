using Godot;
using System;

public partial class MainTestCode : Node2D {
	private int resWidth = 1280;
	private int resHeight = 720;
	
	public override void _Input(InputEvent @event){
		if(Input.IsActionJustPressed("change_resolution")){
			if(resHeight == 720){
				resWidth = 1920;
				resHeight = 1080;
				DisplayServer.WindowSetSize(new Vector2I(resWidth, resHeight));
			} else if(resHeight == 1080){
				resWidth = 640;
				resHeight = 480;
				DisplayServer.WindowSetSize(new Vector2I(resWidth, resHeight));
			} else if(resHeight == 480){
				resWidth = 1280;
				resHeight = 720;
				DisplayServer.WindowSetSize(new Vector2I(resWidth, resHeight));
			}
		}
	}
}

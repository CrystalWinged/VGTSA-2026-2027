using Godot;
using Godot.Collections;
using System;

public partial class Dialogue : Node
{
	public string[] lines; //unused for now
	[Export] private Label _person; //character name
	[Export] private Label _dialog; //text that is spoken
									// Called when the node enters the scene tree for the first time.
	public bool typing = false;
	public override void _Ready()
	{
		var box = GetNode<CanvasItem>("Textbox"); //Looks for textbox and makes it invisible
		box.Visible = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("interact") && !typing) //When E is pressed, either gets rid of textbox or brings it up. Will have to change this later for interactions with multiple dialogue lines
		{
			var box = GetNode<CanvasItem>("Textbox");
			if (box.Visible)
				box.Visible = false;
			else
				showDialogue("Test Person:", "My name is Doofus McGee and I come\nfrom Doofusville, New Mexico.");
		}
	}

	public void showDialogue(string speaker, string text) //Brings up a certain dialogue line
	{
		var box = GetNode<CanvasItem>("Textbox");
        box.Visible = true;
		_person.Text = speaker;
		_ShowDialogueText(text);
    }

	private async void _ShowDialogueText(string text)
	{
		_dialog.Text = string.Empty;
		typing = true;
		foreach (char c in text)
		{
			_dialog.Text += c;
			if(c != ',' && c != '!' && c != '.' && c!= '?')
				await ToSignal(GetTree().CreateTimer(0.02f), Timer.SignalName.Timeout);
			else
                await ToSignal(GetTree().CreateTimer(0.1f), Timer.SignalName.Timeout);
        }
		typing = false;
	}
}

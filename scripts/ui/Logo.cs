using Godot;
using System;

[Tool]
public partial class Logo : HBoxContainer
{
	[Export] public float amplitude = 1.0f;
	[Export] public float frequency = 1.0f;
	[Export] public float displace = 1.0f;

	// private Godot.Collections.Array<Node> letters;
	private double time = 0.0;

    // public override void _EnterTree()
    // {
	// 	letters = GetChildren();
    // }

	public override void _Process(double delta)
	{
		time += delta;
		foreach(TextureRect letter in GetChildren())
		{
			letter.Position = new Vector2(letter.Position.X, amplitude * (float)Math.Sin(frequency*time + letter.Position.X/displace));
		}
	}
}

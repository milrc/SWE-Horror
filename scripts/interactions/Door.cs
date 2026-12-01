using Godot;

//Put this on the door root. The door just swings around its hinge when you press E.
public partial class Door : StaticBody3D
{
	[Export] public StaticBody3D DoorBody;
	[Export] public float OpenAngle = 90f;
	[Export] public float SwingTime = 0.7f;
	[Export] public bool needsKey = false;
	[Export] public CollectibleKey requiredKey;

	private bool isOpen = false;
	public bool IsOpen => isOpen;
	private bool isMoving = false;

	private Mixer3D mixer;

	public override void _Ready()
	{
		CollisionLayer = 1;
		mixer = GetNode<Mixer3D>("mixer3d");
	}

	public void ToggleDoor()
	{
		if (isMoving || needsKey) return;

		isMoving = true;
		bool opening = !isOpen;
		float endAngle = opening ? Mathf.DegToRad(OpenAngle) : 0f;

		Tween swing = CreateTween();
		swing.TweenProperty(this, "rotation:y", endAngle, SwingTime)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.InOut);
		swing.TweenCallback(Callable.From(() =>
		{
			isOpen = opening;
			isMoving = false;
			//The separate Area3D still lets the player aim at the door to close it.
			CollisionLayer = isOpen ? 2u : 1u;
		}));
	}

	public bool useKey(CollectibleKey key)
	{
		if (key == requiredKey){
			mixer.Play(SoundLibrary.Effects.UNLOCK_DOOR);
			return true;
		}
		return false;
	}
}

using Godot;

public partial class CameraScript : Node3D
{
	[Export] private Camera3D _camera3D;
	[Export] private float _cameraSence = 0.004f;
	[Export] private float _cameraSpeed = 1f;
	[Export] private float _minZoom = 8;
	[Export] private float _maxZoom = 40;
	[Export] private float _zoomStep = 2f;


	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	public override void _PhysicsProcess(double delta)
	{
		CameraMovement();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion motion)
		{
			RotateY(-motion.Relative.X * _cameraSence);
		}

		if (Input.IsActionJustPressed("mouse_wheel_down"))
			CameraZoom(_zoomStep);
		else if (Input.IsActionJustPressed("mouse_wheel_up"))
			CameraZoom(-_zoomStep);

		if (@event.IsActionPressed("ui_cancel"))
			Input.MouseMode = Input.MouseModeEnum.Visible;
	}

	private void CameraMovement()
	{
		Vector3 direction = Vector3.Zero;
		direction.Y = Input.GetAxis("ui_up", "ui_down");
		direction.X = Input.GetAxis("ui_left", "ui_right");
		direction.Z = 0;

		GlobalPosition += (GlobalBasis * direction).Normalized() * _cameraSpeed;
	}

	private void CameraZoom(float change)
	{
		float min = Mathf.Max(_minZoom, 0.1f);
		_camera3D.Size = Mathf.Clamp(_camera3D.Size + change, min, _maxZoom);
	}
}

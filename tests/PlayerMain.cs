using System;
using Godot;
using Godot.Collections;
using T3G.Global;

internal partial class PlayerMain : CharacterBody3D
{
	[Export] private T3G.Global.SaveGame _saveGameTest;

	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;

    /// <inheritdoc/>
	public override void _PhysicsProcess(double delta)
	{
		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

        if (Input.IsActionJustPressed("space"))
        {
            Vector3 position = Position;
            position.X += 10;
            Position = position;
        }

		if (Input.IsActionJustPressed("save"))
        {
            SaveGame.Instance.Data.Position = [Position.X, Position.Y, Position.Z];
            SaveGame.Instance.SavePlayerDataJson();
        }

		if (Input.IsActionJustPressed("load"))
        {
            SaveGame.Instance.LoadPlayerData();
            Position = new Vector3(SaveGame.Instance.Data.Position[0], SaveGame.Instance.Data.Position[1], SaveGame.Instance.Data.Position[2]);
        }

		Velocity = velocity;
		MoveAndSlide();
	}
}

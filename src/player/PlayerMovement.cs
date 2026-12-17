// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="PlayerMovement.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;
using Godot.Collections;

namespace T3G.Player.PlayerMovement;

public partial class PlayerMovement : Node3D
{
    #region Varibles
    // Exports
    [ExportCategory("References")]
    [Export] private Camera3D? _camera;
    [Export] private MeshInstance3D? _point;

    // Const Varibles
    private const int _rayLength = 1000;
    private float _standardYPos;
    #endregion

    /// <inheritdoc/>
    public override void _Ready()
    {
        _standardYPos = _camera.GlobalPosition.Y;
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton eventMouseButton && eventMouseButton.Pressed && eventMouseButton.ButtonIndex == MouseButton.Left)
        {
            Vector3 newCameraPos = new Vector3 { X = _point.GlobalPosition.X, Y = _standardYPos, Z = _point.GlobalPosition.Z };
            var tween = CreateTween();
            tween.SetEase(Tween.EaseType.InOut);
            tween.SetTrans(Tween.TransitionType.Sine);
            tween.TweenProperty(_camera, "global_position", newCameraPos, 0.5f);
        }
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;
        Vector2 mousePos = GetViewport().GetMousePosition();

        Vector3 origin = _camera.ProjectRayOrigin(mousePos);
        Vector3 end = origin + _camera.ProjectRayNormal(mousePos) * _rayLength;
        var query = PhysicsRayQueryParameters3D.Create(origin, end);
        query.CollideWithAreas = true;

        Dictionary result = spaceState.IntersectRay(query);
        GD.Print(end);
        if (result.Count > 0)
        {
            _point.GlobalPosition = (Vector3)result["position"];
        }
    }
}

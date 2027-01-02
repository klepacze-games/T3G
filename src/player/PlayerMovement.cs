// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="PlayerMovement.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using Godot;
using Godot.Collections;

namespace T3G.Player;

/// <summary>
/// Script for controling playerer movement, by click to move mechanic.
/// </summary>
public partial class PlayerMovement : Node3D
{
    #region Varibles
    // Exports
    [ExportCategory("References")]
    [Export] private Camera3D? _camera;
    [Export] private MeshInstance3D? _hero;
    [Export] private MeshInstance3D? _point;

    // Const
    private const int _rayLength = 1000;
    private float _standardYPos;

    // Bool
    private bool _canMove;
    #endregion

    #region Private Functions
    private void OnButtonPressed()
    {
        _canMove = !_canMove;
    }
    #endregion

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (_hero != null) _standardYPos = _hero.GlobalPosition.Y;
    }

    /// <inheritdoc/>
    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } || !_canMove) return;
        if (_point is null) return;
        var newCameraPos = new Vector3 { X = _point.GlobalPosition.X, Y = _standardYPos, Z = _point.GlobalPosition.Z };
        Tween tween = CreateTween();
        tween.SetEase(Tween.EaseType.InOut);
        tween.SetTrans(Tween.TransitionType.Sine);
        tween.TweenProperty(_hero, "global_position", newCameraPos, 0.5f);
    }

    /// <inheritdoc/>
    public override void _PhysicsProcess(double delta)
    {
        if (_camera is null || _point is null) return;
        PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;
        Vector2 mousePos = GetViewport().GetMousePosition();

        Vector3 origin = _camera.ProjectRayOrigin(mousePos);
        Vector3 end = origin + _camera.ProjectRayNormal(mousePos) * _rayLength;
        var query = PhysicsRayQueryParameters3D.Create(origin, end);
        query.CollideWithAreas = true;

        Dictionary result = spaceState.IntersectRay(query);

        if (result.Count > 0 && _canMove)
        {
            _point.GlobalPosition = (Vector3)result["position"];
        }
    }
}

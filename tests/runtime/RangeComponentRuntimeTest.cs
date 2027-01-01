// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="RangeComponentRuntimeTest.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System.Collections.Generic;
using Godot;
using T3G.Common.Components.Entities;
using T3G.Common.Components.Modules;

namespace T3G.Tests.Runtime;

/// <summary>
/// Drives an interactive 3D scene for manually verifying <see cref="RangeComponent"/>.
/// </summary>
public partial class RangeComponentRuntimeTest : Node3D
{
    private const float _initialTargetX = 8f;
    private const float _targetSpeed = 5f;
    private const float _radiusStep = 0.5f;
    private const float _minimumRuntimeRadius = 1f;
    private const float _maximumRuntimeRadius = 10f;

    private RangeComponent _rangeComponent = null!;
    private CharacterBody3D _targetBody = null!;
    private Area3D _secondaryCollider = null!;
    private Area3D _detectionArea = null!;
    private Label _statusLabel = null!;
    private bool _resetTargetRequested;
    private bool _secondaryColliderOffset;
    private int _entryEventCount;
    private int _exitEventCount;

    /// <inheritdoc />
    public override void _Ready()
    {
        _rangeComponent = GetNode<RangeComponent>("Detector/RangeComponent");
        _targetBody = GetNode<CharacterBody3D>("Target/CharacterBody3D");
        _secondaryCollider = GetNode<Area3D>("Target/CharacterBody3D/SecondaryCollider");
        _detectionArea = _rangeComponent.GetNode<Area3D>("DetectionArea");
        _statusLabel = GetNode<Label>("CanvasLayer/StatusPanel/StatusLabel");

        _rangeComponent.ObjectEnteredRange += OnObjectEnteredRange;
        _rangeComponent.ObjectExitedRange += OnObjectExitedRange;
        UpdateStatus();
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        if (_rangeComponent is null || !GodotObject.IsInstanceValid(_rangeComponent))
            return;

        _rangeComponent.ObjectEnteredRange -= OnObjectEnteredRange;
        _rangeComponent.ObjectExitedRange -= OnObjectExitedRange;
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (@event is not InputEventKey keyEvent || !keyEvent.Pressed || keyEvent.Echo)
            return;

        switch (keyEvent.Keycode)
        {
            case Key.Escape:
                GetTree().Quit();
                break;
            case Key.R:
                _resetTargetRequested = true;
                _secondaryColliderOffset = false;
                _secondaryCollider.Position = Vector3.Zero;
                break;
            case Key.V:
                _rangeComponent.ShowRangeAtRuntime = !_rangeComponent.ShowRangeAtRuntime;
                break;
            case Key.C:
                _secondaryColliderOffset = !_secondaryColliderOffset;
                _secondaryCollider.Position = _secondaryColliderOffset ? new Vector3(-4f, 0f, 0f) : Vector3.Zero;
                break;
            case Key.W:
                _rangeComponent.DetectionRange = Mathf.Min(
                    _maximumRuntimeRadius,
                    _rangeComponent.DetectionRange + _radiusStep);
                break;
            case Key.S:
                _rangeComponent.DetectionRange = Mathf.Max(
                    _minimumRuntimeRadius,
                    _rangeComponent.DetectionRange - _radiusStep);
                break;
        }

        UpdateStatus();
    }

    /// <inheritdoc />
    public override void _PhysicsProcess(double delta)
    {
        float horizontalInput = (Input.IsKeyPressed(Key.D) ? 1f : 0f) - (Input.IsKeyPressed(Key.A) ? 1f : 0f);
        float horizontalVelocity = horizontalInput * _targetSpeed;

        if (_resetTargetRequested)
        {
            float remainingDistance = _initialTargetX - _targetBody.GlobalPosition.X;
            horizontalVelocity = Mathf.Sign(remainingDistance) * _targetSpeed;
            if (Mathf.Abs(remainingDistance) <= _targetSpeed * (float)delta)
                horizontalVelocity = remainingDistance / (float)delta;
        }

        _targetBody.Velocity = new Vector3(horizontalVelocity, 0f, 0f);
        _targetBody.MoveAndSlide();

        if (_resetTargetRequested && Mathf.Abs(_targetBody.GlobalPosition.X - _initialTargetX) <= 0.01f)
        {
            _targetBody.Velocity = Vector3.Zero;
            _resetTargetRequested = false;
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        UpdateStatus();
    }

    private void OnObjectEnteredRange(Entity detectedObject)
    {
        _entryEventCount++;
        UpdateStatus();
    }

    private void OnObjectExitedRange(Entity detectedObject)
    {
        _exitEventCount++;
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        if (_statusLabel is null || _rangeComponent is null || _targetBody is null)
            return;

        IReadOnlyList<Entity> detectedObjects = _rangeComponent.GetObjectsInRange();
        string detectedNames = detectedObjects.Count == 0 ? "(none)" : string.Join(", ", GetEntityNames(detectedObjects));
        string secondaryColliderState = _secondaryColliderOffset ? "offset -4 units" : "centered";
        _statusLabel.Text =
            $"RANGECOMPONENT — LIVE\n"
            + $"Detected count: {_rangeComponent.DetectedObjectCount}\n"
            + $"Detected entities: {detectedNames}\n"
            + $"Detection radius: {_rangeComponent.DetectionRange:0.0}\n"
            + $"Visualizer visible: {_rangeComponent.ShowRangeAtRuntime}\n"
            + $"DetectionArea monitoring: {_detectionArea.Monitoring}\n"
            + $"Entry events: {_entryEventCount}    Exit events: {_exitEventCount}\n"
            + $"Target X: {_targetBody.GlobalPosition.X:0.0}    Secondary collider: {secondaryColliderState}\n\n"
            + "A / D  move target    R  reset target\n"
            + "V  toggle range view    W / S  radius +/- 0.5\n"
            + "C  offset secondary collider    Esc  quit";
    }

    private static string[] GetEntityNames(IReadOnlyList<Entity> detectedObjects)
    {
        string[] names = new string[detectedObjects.Count];
        for (int index = 0; index < detectedObjects.Count; index++)
            names[index] = detectedObjects[index].Name;

        return names;
    }
}

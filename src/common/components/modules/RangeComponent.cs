// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="RangeComponent.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using System.Collections.Generic;
using Godot;
using T3G.Common.Components.Bases;
using T3G.Common.Components.Entities;

namespace T3G.Common.Components.Modules;

/// <summary>
/// Detects entities whose physical nodes overlap the configured spherical area.
/// </summary>
[Tool]
[GlobalClass, Icon("res://addons/at-icons/node3d/area.svg")]
public partial class RangeComponent : BaseComponent
{
    private const float _minimumDetectionRange = 0.1f;

    private readonly List<Entity> _detectedObjects = [];
    private readonly Dictionary<Entity, HashSet<ulong>> _overlappingNodeIdsByEntity = [];
    private readonly Dictionary<ulong, Entity> _entitiesByOverlappingNodeId = [];
    private readonly Dictionary<Entity, Action> _entityTreeExitingHandlers = [];

    private float _detectionRange = 5f;
    private string _targetGroup = "enemies";
    private uint _detectionCollisionMask;
    private bool _showRangeInEditor = true;
    private bool _showRangeAtRuntime = true;
    private IReadOnlyList<Entity> _detectedObjectsSnapshot = Array.Empty<Entity>();

    private Area3D? _detectionArea;
    private CollisionShape3D? _collisionShape;
    private MeshInstance3D? _rangeVisualizer;
    private SphereShape3D? _sphereShape;
    private SphereMesh? _sphereMesh;

    /// <summary>
    /// Emits when an entity starts being detected by this component.
    /// </summary>
    /// <param name="detectedObject">The detected entity.</param>
    [Signal]
    public delegate void ObjectEnteredRangeEventHandler(Entity detectedObject);

    /// <summary>
    /// Emits when an entity is no longer detected by this component.
    /// </summary>
    /// <param name="detectedObject">The entity that left the range.</param>
    [Signal]
    public delegate void ObjectExitedRangeEventHandler(Entity detectedObject);

    /// <summary>
    /// Gets or sets the spherical detection radius in Godot units.
    /// </summary>
    [Export(PropertyHint.Range, "0.1,100,0.1,or_greater")]
    public float DetectionRange
    {
        get
        {
            return _detectionRange;
        }
        set
        {
            _detectionRange = Mathf.Max(value, _minimumDetectionRange);
            SynchronizeRange();
        }
    }

    /// <summary>
    /// Gets or sets the group that detected entities must belong to.
    /// </summary>
    [Export]
    public string TargetGroup
    {
        get
        {
            return _targetGroup;
        }
        set
        {
            _targetGroup = value?.Trim() ?? string.Empty;
            ReconcileOverlapsForTargetGroup();
            UpdateConfigurationWarnings();
        }
    }

    /// <summary>
    /// Gets or sets the 3D physics layers scanned by the detection area.
    /// </summary>
    [Export(PropertyHint.Layers3DPhysics)]
    public uint DetectionCollisionMask
    {
        get
        {
            return _detectionCollisionMask;
        }
        set
        {
            _detectionCollisionMask = value;
            SynchronizeCollisionSettings();
            UpdateConfigurationWarnings();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the range visualization is visible in the editor.
    /// </summary>
    [Export]
    public bool ShowRangeInEditor
    {
        get
        {
            return _showRangeInEditor;
        }
        set
        {
            _showRangeInEditor = value;
            SynchronizeVisualizerVisibility();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the range visualization is visible at runtime.
    /// </summary>
    [Export]
    public bool ShowRangeAtRuntime
    {
        get
        {
            return _showRangeAtRuntime;
        }
        set
        {
            _showRangeAtRuntime = value;
            SynchronizeVisualizerVisibility();
        }
    }

    /// <summary>
    /// Gets the number of currently detected entities.
    /// </summary>
    public int DetectedObjectCount => _detectedObjectsSnapshot.Count;

    /// <inheritdoc />
    public override void _Ready()
    {
        CacheChildNodes();
        EnsureLocalShapeResources();
        ConnectDetectionSignals();
        SynchronizeRange();
        SynchronizeCollisionSettings();
        SynchronizeVisualizerVisibility();
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        DisconnectDetectionSignals();
        DisconnectEntityTreeExitingHandlers();
        _overlappingNodeIdsByEntity.Clear();
        _entitiesByOverlappingNodeId.Clear();
        _entityTreeExitingHandlers.Clear();
        _detectedObjects.Clear();
        RefreshDetectedObjectsSnapshot();
    }

    /// <inheritdoc />
    public override string[] _GetConfigurationWarnings()
    {
        List<string> warnings = [];

        if (GetNodeOrNull<Area3D>("DetectionArea") is null)
            warnings.Add("RangeComponent requires an Area3D child named DetectionArea.");

        if (GetNodeOrNull<CollisionShape3D>("DetectionArea/CollisionShape3D")?.Shape is not SphereShape3D)
            warnings.Add("DetectionArea requires a CollisionShape3D with a SphereShape3D.");

        if (GetNodeOrNull<MeshInstance3D>("RangeVisualizer")?.Mesh is not SphereMesh)
            warnings.Add("RangeComponent requires a SphereMesh child named RangeVisualizer.");

        if (string.IsNullOrWhiteSpace(TargetGroup))
            warnings.Add("TargetGroup must not be empty.");

        if (DetectionCollisionMask == 0)
            warnings.Add("DetectionCollisionMask is empty; the area will not detect any physics layers.");

        return [.. warnings, .. base._GetConfigurationWarnings()];
    }

    /// <summary>
    /// Returns the currently detected entities as a read-only collection.
    /// </summary>
    /// <returns>A read-only view of the detected entities.</returns>
    public IReadOnlyList<Entity> GetObjectsInRange()
    {
        return _detectedObjectsSnapshot;
    }

    private void RefreshDetectedObjectsSnapshot()
    {
        List<Entity> existingObjects = [];
        foreach (Entity detectedObject in _detectedObjects)
        {
            if (GodotObject.IsInstanceValid(detectedObject))
                existingObjects.Add(detectedObject);
        }

        _detectedObjectsSnapshot = Array.AsReadOnly(existingObjects.ToArray());
    }

    private void CacheChildNodes()
    {
        _detectionArea = GetNodeOrNull<Area3D>("DetectionArea");
        _collisionShape = GetNodeOrNull<CollisionShape3D>("DetectionArea/CollisionShape3D");
        _rangeVisualizer = GetNodeOrNull<MeshInstance3D>("RangeVisualizer");
        _sphereShape = _collisionShape?.Shape as SphereShape3D;
        _sphereMesh = _rangeVisualizer?.Mesh as SphereMesh;
    }

    private void EnsureLocalShapeResources()
    {
        if (_collisionShape is not null && _sphereShape is not null && !_sphereShape.ResourceLocalToScene)
        {
            _sphereShape = (SphereShape3D)_sphereShape.Duplicate();
            _sphereShape.ResourceLocalToScene = true;
            _collisionShape.Shape = _sphereShape;
        }

        if (_rangeVisualizer is not null && _sphereMesh is not null && !_sphereMesh.ResourceLocalToScene)
        {
            _sphereMesh = (SphereMesh)_sphereMesh.Duplicate();
            _sphereMesh.ResourceLocalToScene = true;
            _rangeVisualizer.Mesh = _sphereMesh;
        }
    }

    private void ConnectDetectionSignals()
    {
        if (_detectionArea is null)
            return;

        _detectionArea.BodyEntered += OnBodyEntered;
        _detectionArea.BodyExited += OnBodyExited;
        _detectionArea.AreaEntered += OnAreaEntered;
        _detectionArea.AreaExited += OnAreaExited;
    }

    private void DisconnectDetectionSignals()
    {
        if (_detectionArea is null)
            return;

        _detectionArea.BodyEntered -= OnBodyEntered;
        _detectionArea.BodyExited -= OnBodyExited;
        _detectionArea.AreaEntered -= OnAreaEntered;
        _detectionArea.AreaExited -= OnAreaExited;
    }

    private void DisconnectEntityTreeExitingHandlers()
    {
        foreach (KeyValuePair<Entity, Action> entry in _entityTreeExitingHandlers)
        {
            if (GodotObject.IsInstanceValid(entry.Key))
                entry.Key.TreeExiting -= entry.Value;
        }
    }

    private void SynchronizeRange()
    {
        if (_sphereShape is not null)
            _sphereShape.Radius = _detectionRange;

        if (_sphereMesh is not null)
        {
            _sphereMesh.Radius = _detectionRange;
            _sphereMesh.Height = _detectionRange * 2f;
        }
    }

    private void SynchronizeCollisionSettings()
    {
        if (_detectionArea is null)
            return;

        _detectionArea.CollisionLayer = 0;
        _detectionArea.CollisionMask = _detectionCollisionMask;
        _detectionArea.Monitoring = true;
        _detectionArea.Monitorable = true;
    }

    private void ReconcileOverlapsForTargetGroup()
    {
        if (_detectionArea is null || !IsInsideTree())
            return;

        List<Entity> entitiesToRemove = [];
        foreach (Entity entity in _overlappingNodeIdsByEntity.Keys)
        {
            if (!GodotObject.IsInstanceValid(entity)
                || !entity.IsInsideTree()
                || string.IsNullOrWhiteSpace(_targetGroup)
                || !entity.IsInGroup(_targetGroup))
            {
                entitiesToRemove.Add(entity);
            }
        }

        foreach (Entity entity in entitiesToRemove)
            RemoveEntity(entity, emitSignal: true);

        foreach (Node3D body in _detectionArea.GetOverlappingBodies())
            TrackPhysicalNode(body);

        foreach (Area3D area in _detectionArea.GetOverlappingAreas())
            TrackPhysicalNode(area);
    }

    private void SynchronizeVisualizerVisibility()
    {
        if (_rangeVisualizer is null)
            return;

        _rangeVisualizer.Visible = Engine.IsEditorHint() ? _showRangeInEditor : _showRangeAtRuntime;
    }

    private void OnBodyEntered(Node3D body)
    {
        TrackPhysicalNode(body);
    }

    private void OnBodyExited(Node3D body)
    {
        UntrackPhysicalNode(body);
    }

    private void OnAreaEntered(Area3D area)
    {
        TrackPhysicalNode(area);
    }

    private void OnAreaExited(Area3D area)
    {
        UntrackPhysicalNode(area);
    }

    private void TrackPhysicalNode(Node3D physicalNode)
    {
        if (!GodotObject.IsInstanceValid(physicalNode))
            return;

        Entity? entity = FindEntity(physicalNode);
        if (entity is null || !entity.IsInsideTree() || string.IsNullOrWhiteSpace(_targetGroup) || !entity.IsInGroup(_targetGroup))
            return;

        ulong physicalNodeId = physicalNode.GetInstanceId();
        if (_entitiesByOverlappingNodeId.ContainsKey(physicalNodeId))
            return;

        bool isNewEntity = !_overlappingNodeIdsByEntity.TryGetValue(entity, out HashSet<ulong>? overlappingNodeIds);
        if (isNewEntity)
        {
            overlappingNodeIds = [];
            _overlappingNodeIdsByEntity.Add(entity, overlappingNodeIds);
            _detectedObjects.Add(entity);

            Action treeExitingHandler = () => RemoveEntity(entity, emitSignal: true);
            _entityTreeExitingHandlers.Add(entity, treeExitingHandler);
            entity.TreeExiting += treeExitingHandler;
        }

        if (overlappingNodeIds is null || !overlappingNodeIds.Add(physicalNodeId))
            return;

        _entitiesByOverlappingNodeId.Add(physicalNodeId, entity);
        RefreshDetectedObjectsSnapshot();

        if (isNewEntity)
            EmitSignal(SignalName.ObjectEnteredRange, entity);
    }

    private void UntrackPhysicalNode(Node3D physicalNode)
    {
        ulong physicalNodeId = physicalNode.GetInstanceId();
        if (!_entitiesByOverlappingNodeId.Remove(physicalNodeId, out Entity? entity))
            return;

        if (!_overlappingNodeIdsByEntity.TryGetValue(entity, out HashSet<ulong>? overlappingNodeIds))
            return;

        overlappingNodeIds.Remove(physicalNodeId);
        if (overlappingNodeIds.Count == 0)
            RemoveEntity(entity, emitSignal: true);
    }

    private void RemoveEntity(Entity entity, bool emitSignal)
    {
        if (!_overlappingNodeIdsByEntity.Remove(entity, out HashSet<ulong>? overlappingNodeIds))
            return;

        foreach (ulong physicalNodeId in overlappingNodeIds)
            _entitiesByOverlappingNodeId.Remove(physicalNodeId);

        _detectedObjects.Remove(entity);
        RefreshDetectedObjectsSnapshot();

        if (_entityTreeExitingHandlers.Remove(entity, out Action? treeExitingHandler) && GodotObject.IsInstanceValid(entity))
            entity.TreeExiting -= treeExitingHandler;

        if (emitSignal && GodotObject.IsInstanceValid(entity))
            EmitSignal(SignalName.ObjectExitedRange, entity);
    }

    private static Entity? FindEntity(Node node)
    {
        Node? current = node;
        while (current is not null)
        {
            if (current is Entity entity)
                return entity;

            current = current.GetParent();
        }

        return null;
    }
}

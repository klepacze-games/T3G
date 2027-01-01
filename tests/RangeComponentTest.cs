// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="RangeComponentTest.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GdUnit4;
using Godot;
using T3G.Common.Components.Entities;
using T3G.Common.Components.Modules;
using static GdUnit4.Assertions;

namespace T3G.Tests;

/// <summary>
/// Tests range detection using an isolated physics fixture.
/// </summary>
[TestSuite]
[RequireGodotRuntime]
public class RangeComponentTest
{
    private const string _fixturePath = "res://tests/range_component_test.tscn";
    private const string _rangeComponentScenePath = "res://src/common/components/modules/range_component.tscn";

    /// <summary>
    /// Tests body entry, body exit, and the entity passed through the signals.
    /// </summary>
    /// <returns>A task that completes after the body overlap transitions are processed.</returns>
    [TestCase]
    public async Task RangeComponent_DetectsBodyEntryAndExitAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("BodyTarget");
        PhysicsBody3D body = scene.GetNode<PhysicsBody3D>("BodyTarget/Body");
        Area3D detectionArea = range.GetNode<Area3D>("DetectionArea");
        int enteredSignalCount = 0;
        int exitedSignalCount = 0;
        Entity? enteredEntity = null;
        Entity? exitedEntity = null;

        range.ObjectEnteredRange += detectedObject =>
        {
            enteredSignalCount++;
            enteredEntity = detectedObject;
        };
        range.ObjectExitedRange += detectedObject =>
        {
            exitedSignalCount++;
            exitedEntity = detectedObject;
        };

        Area3D probeArea = new()
        {
            CollisionLayer = 0,
            CollisionMask = 1,
            Monitoring = true,
            Monitorable = true,
        };
        probeArea.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = 5f } });
        scene.AddChild(probeArea);
        int probeEnteredCount = 0;
        probeArea.BodyEntered += _ => probeEnteredCount++;

        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(0);

        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);
        for (int attempt = 0; attempt < 5 && range.DetectedObjectCount == 0; attempt++)
        {
            await AdvancePhysicsAsync(runner);
            GD.Print(
                $"Body overlap retry {attempt + 1}: rangeBodies={detectionArea.GetOverlappingBodies().Count}, "
                + $"probeBodies={probeArea.GetOverlappingBodies().Count}, probeEntered={probeEnteredCount}, "
                + $"detected={range.DetectedObjectCount}");
        }

        CollisionShape3D detectionShape = detectionArea.GetNode<CollisionShape3D>("CollisionShape3D");
        CollisionShape3D bodyShape = body.GetNode<CollisionShape3D>("BodyShape");
        SphereShape3D detectionSphere = (SphereShape3D)detectionShape.Shape;
        BoxShape3D bodyBox = (BoxShape3D)bodyShape.Shape;
        World3D detectionWorld = detectionArea.GetWorld3D();
        World3D probeWorld = probeArea.GetWorld3D();
        World3D bodyWorld = body.GetWorld3D();
        PhysicsShapeQueryParameters3D rangeQuery = new()
        {
            Shape = detectionShape.Shape,
            Transform = detectionShape.GlobalTransform,
            CollisionMask = detectionArea.CollisionMask,
        };
        int directRangeOverlapCount = detectionWorld.DirectSpaceState.IntersectShape(rangeQuery).Count;

        GD.Print(
            $"RangeArea: position={detectionArea.GlobalPosition}, monitoring={detectionArea.Monitoring}, "
            + $"mask={detectionArea.CollisionMask}, bodies={detectionArea.GetOverlappingBodies().Count}, "
            + $"areas={detectionArea.GetOverlappingAreas().Count}, shapePosition={detectionShape.GlobalPosition}, "
            + $"shapeDisabled={detectionShape.Disabled}, sphereRadius={detectionSphere.Radius}");
        GD.Print(
            $"ProbeArea: position={probeArea.GlobalPosition}, monitoring={probeArea.Monitoring}, "
            + $"mask={probeArea.CollisionMask}, bodies={probeArea.GetOverlappingBodies().Count}, "
            + $"enteredSignals={probeEnteredCount}");
        GD.Print(
            $"PhysicsBody: type={body.GetClass()}, entityPosition={target.GlobalPosition}, "
            + $"bodyPosition={body.GlobalPosition}, layer={body.CollisionLayer}, mask={body.CollisionMask}, "
            + $"shapePosition={bodyShape.GlobalPosition}, shapeDisabled={bodyShape.Disabled}, boxSize={bodyBox.Size}");
        GD.Print(
            $"PhysicsWorlds: rangeWorld={detectionWorld.GetInstanceId()}, "
            + $"probeWorld={probeWorld.GetInstanceId()}, bodyWorld={bodyWorld.GetInstanceId()}, "
            + $"rangeSpace={detectionWorld.Space}, probeSpace={probeWorld.Space}, bodySpace={bodyWorld.Space}, "
            + $"rangeProbeShareSpace={detectionWorld.Space.Equals(probeWorld.Space)}, "
            + $"rangeBodyShareSpace={detectionWorld.Space.Equals(bodyWorld.Space)}, "
            + $"rangeDirectOverlaps={directRangeOverlapCount}");

        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(enteredSignalCount).IsEqual(1);
        AssertThat(ReferenceEquals(enteredEntity, target)).IsEqual(true);

        SetX(target, 8f);
        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(0);
        AssertThat(exitedSignalCount).IsEqual(1);
        AssertThat(ReferenceEquals(exitedEntity, target)).IsEqual(true);
    }

    /// <summary>
    /// Tests detection of an Area3D nested under an entity.
    /// </summary>
    /// <returns>A task that completes after the area overlap is processed.</returns>
    [TestCase]
    public async Task RangeComponent_DetectsAreaTargetAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("AreaTarget");

        await AdvancePhysicsAsync(runner);
        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(ReferenceEquals(range.GetObjectsInRange()[0], target)).IsEqual(true);
    }

    /// <summary>
    /// Tests that multiple entities can enter and leave during the same physics interval.
    /// </summary>
    /// <returns>A task that completes after both entities leave the detection area.</returns>
    [TestCase]
    public async Task RangeComponent_TracksMultipleEntitiesAtOnceAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy bodyTarget = scene.GetNode<Enemy>("BodyTarget");
        Enemy areaTarget = scene.GetNode<Enemy>("AreaTarget");
        int enteredSignalCount = 0;
        int exitedSignalCount = 0;

        range.ObjectEnteredRange += _ => enteredSignalCount++;
        range.ObjectExitedRange += _ => exitedSignalCount++;

        await AdvancePhysicsAsync(runner);
        SetX(bodyTarget, 3f);
        SetX(areaTarget, -3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(2);
        AssertThat(range.GetObjectsInRange().Count).IsEqual(2);
        AssertThat(enteredSignalCount).IsEqual(2);

        SetX(bodyTarget, 8f);
        SetX(areaTarget, -8f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(0);
        AssertThat(exitedSignalCount).IsEqual(2);
    }

    /// <summary>
    /// Tests deduplication and delayed exit when one of an entity's physical nodes leaves.
    /// </summary>
    /// <returns>A task that completes after both physical nodes leave the area.</returns>
    [TestCase]
    public async Task RangeComponent_TracksMultipleCollidersForOneEntityAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Node3D target = scene.GetNode<Node3D>("MultiColliderTarget");
        Node3D bodyCollider = scene.GetNode<Node3D>("MultiColliderTarget/BodyCollider");
        Node3D areaCollider = scene.GetNode<Node3D>("MultiColliderTarget/AreaCollider");
        int enteredSignalCount = 0;
        int exitedSignalCount = 0;

        range.ObjectEnteredRange += _ => enteredSignalCount++;
        range.ObjectExitedRange += _ => exitedSignalCount++;

        await AdvancePhysicsAsync(runner);
        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(enteredSignalCount).IsEqual(1);

        SetX(areaCollider, 10f);
        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(exitedSignalCount).IsEqual(0);

        SetX(bodyCollider, 10f);
        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(0);
        AssertThat(exitedSignalCount).IsEqual(1);
    }

    /// <summary>
    /// Tests synchronization of the collision shape and visual mesh when the radius changes.
    /// </summary>
    /// <returns>A task that completes after the shape changes and overlap are processed.</returns>
    [TestCase]
    public async Task RangeComponent_UpdatesShapeAndVisualizerWhenRangeChangesAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("BodyTarget");
        CollisionShape3D collisionShape = range.GetNode<CollisionShape3D>("DetectionArea/CollisionShape3D");
        MeshInstance3D visualizer = range.GetNode<MeshInstance3D>("RangeVisualizer");
        SphereShape3D sphereShape = collisionShape.Shape as SphereShape3D
            ?? throw new InvalidOperationException("The fixture must use a SphereShape3D.");
        SphereMesh sphereMesh = visualizer.Mesh as SphereMesh
            ?? throw new InvalidOperationException("The fixture must use a SphereMesh.");

        await AdvancePhysicsAsync(runner);
        SetX(scene.GetNode<Node3D>("AreaTarget"), 20f);
        SetX(scene.GetNode<Node3D>("MultiColliderTarget"), 20f);
        await AdvancePhysicsAsync(runner);

        range.DetectionRange = 9f;
        await AdvancePhysicsAsync(runner);

        AssertThat(sphereShape.Radius).IsEqual(9f);
        AssertThat(sphereMesh.Radius).IsEqual(9f);
        AssertThat(sphereMesh.Height).IsEqual(18f);
        AssertThat(range.DetectedObjectCount).IsEqual(1);

        range.DetectionRange = 5f;
        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(0);
    }

    /// <summary>
    /// Tests that the configured target group filters entities before they enter the collection.
    /// </summary>
    /// <returns>A task that completes after group filtering is checked.</returns>
    [TestCase]
    public async Task RangeComponent_FiltersByConfiguredTargetGroupAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("AreaTarget");
        range.TargetGroup = "interactables";

        await AdvancePhysicsAsync(runner);
        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(0);

        SetX(target, 8f);
        await AdvancePhysicsAsync(runner);
        target.RemoveFromGroup("enemies");
        target.AddToGroup("interactables");
        SetX(target, -3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(ReferenceEquals(range.GetObjectsInRange()[0], target)).IsEqual(true);
    }

    /// <summary>
    /// Tests that changing the target group reconciles entities already overlapping the area.
    /// </summary>
    /// <returns>A task that completes after existing overlaps are reconciled.</returns>
    [TestCase]
    public async Task RangeComponent_ReconcilesCurrentOverlapsWhenTargetGroupChangesAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy bodyTarget = scene.GetNode<Enemy>("BodyTarget");
        Enemy areaTarget = scene.GetNode<Enemy>("AreaTarget");
        int enteredSignalCount = 0;
        int exitedSignalCount = 0;

        range.ObjectEnteredRange += _ => enteredSignalCount++;
        range.ObjectExitedRange += _ => exitedSignalCount++;
        areaTarget.RemoveFromGroup("enemies");
        areaTarget.AddToGroup("interactables");

        await AdvancePhysicsAsync(runner);
        SetX(bodyTarget, 3f);
        SetX(areaTarget, -3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(enteredSignalCount).IsEqual(1);
        AssertThat(ReferenceEquals(range.GetObjectsInRange()[0], bodyTarget)).IsEqual(true);

        range.TargetGroup = "interactables";

        AssertThat(range.DetectedObjectCount).IsEqual(1);
        AssertThat(enteredSignalCount).IsEqual(2);
        AssertThat(exitedSignalCount).IsEqual(1);
        AssertThat(ReferenceEquals(range.GetObjectsInRange()[0], areaTarget)).IsEqual(true);
    }

    /// <summary>
    /// Tests that the physics mask rejects targets on layers it does not scan.
    /// </summary>
    /// <returns>A task that completes after the masked overlap is checked.</returns>
    [TestCase]
    public async Task RangeComponent_FiltersByCollisionMaskAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("BodyTarget");
        range.DetectionCollisionMask = 2;

        await AdvancePhysicsAsync(runner);
        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(0);
    }

    /// <summary>
    /// Tests that hiding the visualizer does not disable physical detection.
    /// </summary>
    /// <returns>A task that completes after hidden-visualizer detection is checked.</returns>
    [TestCase]
    public async Task RangeComponent_HidingVisualizerDoesNotDisableDetectionAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("BodyTarget");
        MeshInstance3D visualizer = range.GetNode<MeshInstance3D>("RangeVisualizer");
        Area3D detectionArea = range.GetNode<Area3D>("DetectionArea");

        range.ShowRangeInEditor = false;
        range.ShowRangeAtRuntime = true;
        AssertThat(visualizer.Visible).IsEqual(true);

        range.ShowRangeAtRuntime = false;
        AssertThat(visualizer.Visible).IsEqual(false);
        AssertThat(detectionArea.Monitoring).IsEqual(true);

        await AdvancePhysicsAsync(runner);
        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(1);
    }

    /// <summary>
    /// Tests that freeing a detected entity removes it and emits one exit signal.
    /// </summary>
    /// <returns>A task that completes after the entity is freed and removed.</returns>
    [TestCase]
    public async Task RangeComponent_RemovesEntityWhenFreedAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy target = scene.GetNode<Enemy>("BodyTarget");
        int exitedSignalCount = 0;
        range.ObjectExitedRange += _ => exitedSignalCount++;

        await AdvancePhysicsAsync(runner);
        SetX(target, 3f);
        await AdvancePhysicsAsync(runner);
        AssertThat(range.DetectedObjectCount).IsEqual(1);

        target.QueueFree();
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(0);
        AssertThat(range.GetObjectsInRange().Count).IsEqual(0);
        AssertThat(exitedSignalCount).IsEqual(1);
    }

    /// <summary>
    /// Tests that object queries return a read-only snapshot matching the detected count.
    /// </summary>
    /// <returns>A task that completes after the snapshot contents are checked.</returns>
    [TestCase]
    public async Task RangeComponent_ReturnsReadOnlySnapshotAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent range) = LoadFixture();
        Enemy bodyTarget = scene.GetNode<Enemy>("BodyTarget");
        Enemy areaTarget = scene.GetNode<Enemy>("AreaTarget");

        await AdvancePhysicsAsync(runner);
        SetX(bodyTarget, 3f);
        SetX(areaTarget, -3f);
        await AdvancePhysicsAsync(runner);

        IReadOnlyList<Entity> snapshot = range.GetObjectsInRange();
        AssertThat(range.DetectedObjectCount).IsEqual(2);
        AssertThat(snapshot.Count).IsEqual(2);
        AssertThat(
            ReferenceEquals(snapshot[0], bodyTarget) || ReferenceEquals(snapshot[1], bodyTarget)).IsEqual(true);
        AssertThat(
            ReferenceEquals(snapshot[0], areaTarget) || ReferenceEquals(snapshot[1], areaTarget)).IsEqual(true);

        IList<Entity>? readOnlyList = snapshot as IList<Entity>;
        AssertThat(readOnlyList is not null).IsEqual(true);
        AssertThat(readOnlyList!.IsReadOnly).IsEqual(true);

        SetX(bodyTarget, 8f);
        SetX(areaTarget, -8f);
        await AdvancePhysicsAsync(runner);

        AssertThat(range.DetectedObjectCount).IsEqual(0);
        AssertThat(range.GetObjectsInRange().Count).IsEqual(0);
        AssertThat(snapshot.Count).IsEqual(2);
    }

    /// <summary>
    /// Tests that separate component instances do not share edited shape resources.
    /// </summary>
    /// <returns>A task that completes after both instances are configured and compared.</returns>
    [TestCase]
    public async Task RangeComponent_UsesIndependentShapeResourcesPerInstanceAsync()
    {
        (ISceneRunner runner, Node scene, RangeComponent firstRange) = LoadFixture();
        PackedScene rangeScene = GD.Load<PackedScene>(_rangeComponentScenePath)
            ?? throw new InvalidOperationException("Could not load the RangeComponent scene.");
        Enemy secondDetector = new();
        scene.AddChild(secondDetector);
        RangeComponent secondRange = rangeScene.Instantiate<RangeComponent>();
        secondDetector.AddChild(secondRange);
        await AdvancePhysicsAsync(runner);

        SphereShape3D firstShape = firstRange.GetNode<CollisionShape3D>("DetectionArea/CollisionShape3D").Shape as SphereShape3D
            ?? throw new InvalidOperationException("The first component must use a SphereShape3D.");
        SphereShape3D secondShape = secondRange.GetNode<CollisionShape3D>("DetectionArea/CollisionShape3D").Shape as SphereShape3D
            ?? throw new InvalidOperationException("The second component must use a SphereShape3D.");
        SphereMesh firstMesh = firstRange.GetNode<MeshInstance3D>("RangeVisualizer").Mesh as SphereMesh
            ?? throw new InvalidOperationException("The first component must use a SphereMesh.");
        SphereMesh secondMesh = secondRange.GetNode<MeshInstance3D>("RangeVisualizer").Mesh as SphereMesh
            ?? throw new InvalidOperationException("The second component must use a SphereMesh.");

        AssertThat(firstShape.GetInstanceId() == secondShape.GetInstanceId()).IsEqual(false);
        AssertThat(firstMesh.GetInstanceId() == secondMesh.GetInstanceId()).IsEqual(false);

        secondRange.DetectionRange = 7f;
        AssertThat(firstShape.Radius).IsEqual(5f);
        AssertThat(secondShape.Radius).IsEqual(7f);
        AssertThat(firstMesh.Radius).IsEqual(5f);
        AssertThat(secondMesh.Radius).IsEqual(7f);
    }

    private static (ISceneRunner Runner, Node Scene, RangeComponent Range) LoadFixture()
    {
        ISceneRunner runner = ISceneRunner.Load(_fixturePath);
        Node scene = runner.Scene();
        RangeComponent range = scene.GetNode<RangeComponent>("Detector/RangeComponent");
        range.DetectionCollisionMask = 1;
        return (runner, scene, range);
    }

    private static async Task AdvancePhysicsAsync(ISceneRunner runner)
    {
        SceneTree sceneTree = runner.Scene().GetTree();
        for (int frame = 0; frame < 3; frame++)
        {
            await sceneTree.ToSignal(sceneTree, SceneTree.SignalName.PhysicsFrame);
            await sceneTree.ToSignal(sceneTree, SceneTree.SignalName.ProcessFrame);
        }
    }

    private static void SetX(Node3D node, float x)
    {
        node.Position = new Vector3(x, 0, 0);
    }
}

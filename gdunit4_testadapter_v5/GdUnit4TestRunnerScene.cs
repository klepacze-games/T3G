// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="GdUnit4TestRunnerScene.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// ReSharper disable once CheckNamespace
namespace GdUnit4.TestRunner;

using GdUnit4.Core.Runners;

using Godot;

/// <summary>
///     The GdUnit4Net test runner scene.
/// </summary>
public partial class GdUnit4TestRunnerScene : SceneTree
{
    /// <inheritdoc />
    public override void _Initialize() => GdUnit4TestRunnerHost.Initialize(this);
}

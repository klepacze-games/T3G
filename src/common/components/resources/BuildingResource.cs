// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="Building.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;

namespace T3G.common.components.resources;

/// <summary>
/// Resource class containing basic information about a Building
/// </summary>
[Tool, GlobalClass]
public partial class BuildingResource : Resource
{
    /// <summary>
    /// Contains visible name of building.
    /// </summary>
    [ExportGroup("Building")]
    [Export] public string DisplayName { get; private set; } = "Building Visible Name";

    /// <summary>
    /// Contains a description of building.
    /// </summary>
    [Export] public string Description { get; private set; } = "Building Description";

    /// <summary>
    /// Contains a base cost of placing down this tower.
    /// </summary>
    [Export] public uint Cost { get; private set; } = 1;
}

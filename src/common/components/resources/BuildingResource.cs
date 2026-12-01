// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="BuildingResource.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;

namespace T3G.Common.Components.Resources;

/// <summary>
/// Resource class containing basic information about a Building.
/// </summary>
[GlobalClass, Icon("res://addons/at-icons/node3d/brick_wall.svg"), Tool]
public partial class BuildingResource : Resource
{
    /// <summary>
    /// Gets contains visible name of building.
    /// </summary>
    [ExportGroup("Building")]
    [Export] public string DisplayName { get; private set; } = "Building Visible Name";

    /// <summary>
    /// Gets contains a description of building.
    /// </summary>
    [Export] public string Description { get; private set; } = "Building Description";

    /// <summary>
    /// Gets contains a base cost of placing down this tower.
    /// </summary>
    [Export] public uint Cost { get; private set; } = 1;
}

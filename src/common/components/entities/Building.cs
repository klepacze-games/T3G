// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="Building.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;
using T3G.Common.Components.Resources;

namespace T3G.Common.Components.Entities;

/// <summary>
/// Class for building, containing data about it.
/// </summary>
[GlobalClass, Tool, Icon("res://addons/at-icons/node3d/fingerprint.svg")]
public partial class Building : Entity
{
    /// <summary>
    /// Gets data about building.
    /// </summary>
    [Export] public BuildingResource? BuildingData { get; private set; }
}

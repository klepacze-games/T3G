// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="EnemyResource.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;
using T3G.Common.Components.Enums;

namespace T3G.Common.Components.Resources;

/// <summary>
/// Resource class containing basic information about an Enemy.
/// </summary>
[GlobalClass, Icon("res://addons/at-icons/node3d/angry_face.svg"), Tool]
public partial class EnemyResource : Resource
{
    /// <summary>
    /// Gets contains visible name of building.
    /// </summary>
    [Export] public string DisplayName { get; private set; } = "Enemy Display Name";

    /// <summary>
    /// Gets contains a description of building.
    /// </summary>
    [Export(PropertyHint.MultilineText)]
    public string Description { get; private set; } = "Enemy Description";

    /// <summary>
    /// Gets contains information about in witch regions should spawn this enemy.
    /// </summary>
    [Export(PropertyHint.Flags)]
    public RingsEnum Ring { get; private set; } = RingsEnum.Echo;
}

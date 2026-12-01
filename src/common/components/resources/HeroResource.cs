// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="HeroResource.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;

namespace T3G.Common.Components.Resources;

/// <summary>
/// Resource class containing basic information about an Enemy.
/// </summary>
[Tool, GlobalClass, Icon("res://addons/at-icons/node3d/armor_chestplate.svg")]
public partial class HeroResource : Resource
{
    /// <summary>
    /// Gets contains visible name of hero.
    /// </summary>
    [Export] public string DisplayName { get; private set; } = "Enemy Display Name";

    /// <summary>
    /// Gets contains a description of hero.
    /// </summary>
    [Export(PropertyHint.MultilineText)]
    public string Description { get; private set; } = "Enemy Description";
}

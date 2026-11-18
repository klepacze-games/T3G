// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="Hero.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;
using T3G.Common.Components.Resources;

namespace T3G.Common.Components.Entities;

/// <summary>
/// Class for Hero characters, containing data about it.
/// </summary>
[GlobalClass, Icon("res://addons/at-icons/node3d/armor_helmet.svg"), Tool]
public partial class Hero : Entity
{
    /// <summary>
    /// Gets data about hero.
    /// </summary>
    [Export] public HeroResource? HeroData { get; private set; }
}

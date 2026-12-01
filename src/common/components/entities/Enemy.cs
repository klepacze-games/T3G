// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="Enemy.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;
using T3G.Common.Components.Resources;

namespace T3G.Common.Components.Entities;

/// <summary>
/// Class for enemy characters, containing data about it.
/// </summary>
[GlobalClass, Icon("res://addons/at-icons/node3d/armor_helmet.svg"), Tool]
public partial class Enemy : Entity
{
    /// <summary>
    /// Gets data about enemy.
    /// </summary>
    [Export] public EnemyResource? EnemyResource { get; private set; }
}

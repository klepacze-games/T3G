// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="EnemyTypeEnum.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;

namespace T3G.Common.Components.Enums;

/// <summary>
/// Enemy Types options.
/// </summary>
public enum EnemyTypeEnum
{
    /// <summary>
    /// Normal and common enemies, commonly spawned at game.
    /// </summary>
    Normal = 1,

    /// <summary>
    /// Elite entities spawning, rarely at Normal Nodes, and commonly on Elite Nodes.
    /// </summary>
    Elite = 2,

    /// <summary>
    /// Entities spawning as a Bosses.
    /// </summary>
    Boss = 3,
}

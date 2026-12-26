// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="ECardClasses.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;

namespace T3G.Common.Cards.CardData;

/// <summary>
/// Contains cards classes.
/// </summary>
[Flags]
public enum ECardClasses
{
    /// <summary>
    /// Represent no class, Default value.
    /// </summary>
    None = 0,

    /// <summary>
    /// Represent bloody card class.
    /// </summary>
    Bloody = 1 << 0,

    /// <summary>
    /// Represent technological card class.
    /// </summary>
    Technological = 1 << 1,

    /// <summary>
    /// Represent magical card class.
    /// </summary>
    Magical = 1 << 2,

    /// <summary>
    /// Represent natural card class.
    /// </summary>
    Naturals = 1 << 3,

    /// <summary>
    /// Represent destructive card class.
    /// </summary>
    Destructive = 1 << 4,
}

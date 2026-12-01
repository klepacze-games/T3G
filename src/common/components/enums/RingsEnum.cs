// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="RingsEnum.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;

namespace T3G.Common.Components.Enums;

/// <summary>
/// The Rings of Emfenis.
/// </summary>
[Flags]
public enum RingsEnum
{
    /// <summary>
    /// First Ring of Emfenis.
    /// </summary>
    Echo = 1 << 0,

    /// <summary>
    /// Second Ring of Emfenis.
    /// </summary>
    Mirror = 1 << 1,

    /// <summary>
    /// Third Ring of Emfenis.
    /// </summary>
    Shine = 1 << 2,
}

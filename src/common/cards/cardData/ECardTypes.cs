// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="ECardTypes.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;

namespace T3G.Common.Cards.CardData;

/// <summary>
/// Card type contains type of card.
/// </summary>
public enum ECardTypes
{
    /// <summary>
    /// Represent default card type.
    /// </summary>
    None,

    /// <summary>
    /// Spells are one use cards. Its effect is played instantly.
    /// </summary>
    Spell,

    /// <summary>
    /// Buildings cards, are objects placeable in world.
    /// </summary>
    Building,
}

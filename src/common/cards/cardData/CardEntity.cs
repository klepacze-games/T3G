// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="CardEntity.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using Godot;

namespace T3G.Common.Cards.CardData;

/// <summary>
/// Card entity is live object created during game to represent player cards. Each entity have their UID, and
/// data of original template card. This form allow us to safely save every card, and easily recreate it or modify.
/// </summary>
/// <param name="cardData">Template card to build entity. Entity on create is a perfect copy of template.</param>
[Tool]
public class CardEntity(CardTemplate cardData)
{
    private int Uid { get; set; } = Guid.NewGuid().GetHashCode();
    private CardTemplate Template { get; set; } = cardData;

    /// <summary>
    /// Gets or sets name of card to display.
    /// </summary>
    public string CardName { get; set; } = cardData.CardName;

    /// <summary>
    /// Gets or sets description of card to display. Description should be ass short as possible.
    /// </summary>
    public string CardDescription { get; set; } = cardData.CardDescription;

    /// <summary>
    /// Gets or sets description of card to display. This value will be needed to play this card. If value is
    /// bigger than player energy, card will be unplayable.
    /// </summary>
    public uint CardCost { get; set; } = cardData.CardCost;

    /// <summary>
    /// Gets or sets card icon texture.
    /// </summary>
    public Texture2D? CardIcon { get; set; } = cardData.CardIcon;

    /// <summary>
    /// Gets or sets card types of card.
    /// </summary>
    public ECardTypes CardType { get; set; } = cardData.CardType;

    /// <summary>
    /// Gets or sets classes of card to display. Card will get bonuses when all conditions for are reached.
    /// Card can have more than one class.
    /// </summary>
    public ECardClasses CardClasses { get; set; } = cardData.CardClasses;

    /// <summary>
    /// Gets or sets result of card when played.
    /// </summary>
    public PackedScene? ResultScene { get; set; } = cardData.ResultScene;
}

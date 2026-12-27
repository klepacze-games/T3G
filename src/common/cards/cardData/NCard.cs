// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="NCard.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using Godot;

namespace T3G.Common.Cards.CardData;

/// <summary>
/// Node Card (NCard) is a visual representation of <see cref="CardEntity"/>. Node doesn't contain any additional data, and is
/// a mirror copy of it. NCard is in third layer of card architecture.
/// </summary>
/// <remarks>
/// <seealso cref="CardEntity"/> - second layer of card architecture.
/// <seealso cref="CardTemplate"/> - first layer card architecture.
/// </remarks>
[Tool]
public partial class NCard : Node2D
{
    [Export]
    private CardTemplate? Card
    {
        get;
        set
        {
            field = value;
            if (field == null) return;
            Entity = new CardEntity(field);
            UpdateCardDataView();
        }
    }

    [Export] private Label? CardNameLabel { get; set; }
    [Export] private Label? CardDescriptionLabel { get; set; }
    [Export] private Label? CardCostLabel { get; set; }
    [Export] private TextureRect? CardIconTextureRect { get; set; }

    private CardEntity? Entity { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="NCard"/> class.
    /// </summary>
    /// <param name="cardEntity">Entity to create as a card.</param>
    public NCard(CardEntity cardEntity)
        : this() => Entity = cardEntity;

    /// <summary>
    /// Initializes a new instance of the <see cref="NCard"/> class.
    /// </summary>
    public NCard() { }

    /// <inheritdoc/>
    public override void _EnterTree() => UpdateCardDataView();

    private void UpdateCardDataView()
    {
        if (Entity is null) return;
        CardNameLabel?.Text = Entity.CardName;
        CardDescriptionLabel?.Text = Entity.CardDescription;
        CardCostLabel?.Text = Entity.CardCost.ToString();
        CardIconTextureRect?.Texture = Entity.CardIcon;
    }
}

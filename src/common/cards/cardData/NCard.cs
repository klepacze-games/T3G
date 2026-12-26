// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="NCard.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using Godot;

namespace T3G.Common.Cards.CardData;

/// <summary>
/// .
/// </summary>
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
        }
    }

    [Export] private Label? CardNameLabel { get; set; }
    [Export] private Label? CardDescriptionLabel { get; set; }
    [Export] private Label? CardCostLabel { get; set; }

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
    public override void _EnterTree()
    {
        if (Entity is null) return;
        CardNameLabel?.Text = Entity.CardName;
        CardDescriptionLabel?.Text = Entity.CardDescription;
        CardCostLabel?.Text = Entity.CardCost.ToString();
    }
}

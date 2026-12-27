// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="CardTemplate.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;

namespace T3G.Common.Cards.CardData;

/// <summary>
/// Card data is static object, defining default variants of every card in game. Combined with card entity, it gives us
/// final version of card.
/// </summary>
[GlobalClass, Tool, Icon("res://addons/at-icons/node3d/archive_arrow_down.svg")]
public partial class CardTemplate : Resource
{
    /// <summary>
    /// Gets or sets displayed name of card.
    /// </summary>
    [Export]
    public string CardName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets card description.
    /// </summary>
    [Export(PropertyHint.MultilineText)]
    public string CardDescription { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets card play cost.
    /// </summary>
    [Export(PropertyHint.Range, "0,5,1,prefer_slider")]
    public uint CardCost { get; set; } = 1;

    /// <summary>
    /// Gets or sets card icon texture.
    /// </summary>
    [Export]
    public Texture2D? CardIcon { get; set; } = null;

    /// <summary>
    /// Gets or sets card type. Default type is none.
    /// </summary>
    [Export]
    public ECardTypes CardType { get; set; } = ECardTypes.None;

    /// <summary>
    /// Gets or sets card classes flags. Default class is none.
    /// </summary>
    [Export]
    public ECardClasses CardClasses { get; set; } = ECardClasses.None;

    /// <summary>
    /// Gets or sets result scene. This scene is instantiated on card play.
    /// </summary>
    [Export] public PackedScene? ResultScene { get; set; }
}

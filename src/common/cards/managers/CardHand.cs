// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="CardHand.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using System.Collections.Generic;
using Godot;
using Godot.Collections;

namespace T3G.Common.Cards.Managers;

/// <inheritdoc />
[GlobalClass, Tool]
public partial class CardHand : Node2D
{
    private Vector2 DefaultOffset { get; set; } = Vector2.Zero;
    private Vector2 FinalOffset { get; set; } = Vector2.Zero;
    private List<Node2D> CardsOnHand { get; set; } = [];

    private float HandWidth { get; set; }
    private float ArcLength { get; set; }
    private float StartLengthRad { get; set; }

    [Export] private PackedScene? _cardScene;

    [ExportCategory("Buttons")]
    [Export] private Button? AddCard { get; set; }
    [Export] private Button? RemoveCard { get; set; }

    [ExportCategory("Arc parameter")]
    [Export(PropertyHint.Range, "100, 1000, 0.5, prefer_slider, or_greater")]
    private int Radius
    {
        get
        {
            return field;
        }

        set
        {
            field = value;
            CalculateScreenOffset();
            CalculateParameters();
        }
    }

    [Export(PropertyHint.Range, "100, 1000, 0.5, prefer_slider, or_greater")]
    private int MaxHandWidth
    {
        get
        {
            return field;
        }

        set
        {
            field = value;
            HandWidth = MaxHandWidth;
            CalculateParameters();
        }
    }

    [Export(PropertyHint.Range, "-500, 500, 10, prefer_slider, or_greater, or_less")]
    private Vector2 Offset
    {
        get
        {
            return field;
        }
        set
        {
            field = value;
            CalculateOffset();
        }
    }

    /// <inheritdoc/>
    public override void _Ready()
    {
        if (AddCard is not null)
            AddCard.Pressed += AddCardOnPressed;

        if (RemoveCard is not null)
            RemoveCard.Pressed += RemoveCardOnPressed;
    }

    /// <inheritdoc/>
    public override void _EnterTree()
    {
        CalculateScreenOffset();
    }

    /// <inheritdoc/>
    public override void _Draw()
    {
        if (!Engine.IsEditorHint()) return;
        DrawArc(
            FinalOffset,
            Radius,
            StartLengthRad - Mathf.Pi / 2f,
            StartLengthRad + ArcLength - Mathf.Pi / 2f,
            400,
            Colors.Violet);
    }

    /// <summary>
    /// Arrange card on hand, by circle.
    /// </summary>
    private void ArrangeHand()
    {
        float t = CardsOnHand.Count / 9f;
        HandWidth = Mathf.Lerp(200f, MaxHandWidth, t);
        CalculateParameters();

        float rotationStep = ArcLength / (CardsOnHand.Count + 1);
        int i = 1;

        foreach (Node2D card in CardsOnHand)
        {
            float angle = StartLengthRad + rotationStep * i;
            var position = new Vector2(
                Mathf.Sin(angle) * Radius,
                -Mathf.Cos(angle) * Radius
            );

            card.GlobalPosition = position + FinalOffset;
            card.GlobalRotation = angle;
            i++;
        }
    }


    #region DEBUG

#if DEBUG
    /// <summary>
    /// Remove card on hand.
    /// </summary>
    private void RemoveCardOnPressed()
    {
        if (CardsOnHand is []) return;
        Array<Node> children = GetChildren();
        children[0].QueueFree();
        CardsOnHand.RemoveAt(0);
        ArrangeHand();
    }

    /// <summary>
    /// Add card to hand.
    /// </summary>
    private void AddCardOnPressed()
    {
        if (_cardScene is null) return;
        Node2D card = _cardScene.Instantiate<Node2D>();
        CardsOnHand.Add(card);
        AddChild(card);
        ArrangeHand();
    }
#endif

    #endregion

    #region Calculations

    /// <summary>
    /// Calculate a lenght and start position of arc, for drawing.
    /// </summary>
    private void CalculateParameters()
    {
        ArcLength = HandWidth / Radius; // Długość
        StartLengthRad = -(ArcLength / 2f); // Długość
        QueueRedraw();
    }

    /// <summary>
    /// Calculate offset including screen offset, and custom offset.
    /// </summary>
    private void CalculateOffset()
    {
        FinalOffset = DefaultOffset + Offset;
        QueueRedraw();
    }

    /// <summary>
    /// Calculate screen offset, for fixed position of hand arc.
    /// </summary>
    private void CalculateScreenOffset()
    {
        if (Engine.IsEditorHint())
        {
            float w = (float)ProjectSettings.GetSetting("display/window/size/viewport_width");
            float h = (float)ProjectSettings.GetSetting("display/window/size/viewport_height");
            DefaultOffset = new Vector2(w / 2f, h - 100f + Radius);
        }
        else
        {
            Vector2I size = DisplayServer.ScreenGetSize();
            DefaultOffset = new Vector2(size.X / 2f, size.Y - 100f + Radius);
        }

        ArrangeHand();
        CalculateOffset();
    }

    #endregion
}

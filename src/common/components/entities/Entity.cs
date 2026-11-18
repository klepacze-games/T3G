// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="Entity.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System.Linq;
using Godot;
using T3G.Common.Components.Bases;

namespace T3G.Common.Components.Entities;

/// <summary>
/// It's base of any other components in game. Contains shared functions and behaviousr of every one component.
/// </summary>w
public partial class Entity : Node3D
{
    private Node3D? Parent { get; set; }

    /// <inheritdoc />
    public override void _Ready()
    {
        Parent = GetParentOrNull<Node3D>();

        foreach (BaseComponent component in GetChildren().OfType<BaseComponent>())
            AddParent(component);
    }

    /// <summary>
    /// Help method for recursively adding parent to components
    /// </summary>
    /// <param name="component"></param>
    private void AddParent(BaseComponent component)
    {
        if (!component.GetChildren().OfType<BaseComponent>().Any())
        {
            component.Parent = Parent;
            return;
        }

        foreach (BaseComponent child in component.GetChildren().OfType<BaseComponent>())
            AddParent(child);
    }
}

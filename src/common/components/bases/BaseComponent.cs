// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="BaseComponent.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using System.Collections.Generic;
using Godot;
using T3G.Common.Components.Entities;

namespace T3G.Common.Components.Bases;

/// <summary>
/// Base component.
/// </summary>
[GlobalClass, Icon("res://addons/at-icons/node3d/archive.svg"), Tool]
public partial class BaseComponent : Node3D
{
    /// <summary>
    /// Gets or sets hold reference to main node of Entity.
    /// </summary>
    public Node3D? Parent { get; set; }

    /// <inheritdoc />
    public override void _EnterTree()
    {
        UpdateConfigurationWarnings();
    }

    /// <inheritdoc />
    public override string[] _GetConfigurationWarnings()
    {
        List<string> warnings = [];

        if (GetParent() is not Entity && GetTree()?.EditedSceneRoot != this)
            warnings.Add("Component must be a child of Entity");

        return [.. warnings];
    }
}

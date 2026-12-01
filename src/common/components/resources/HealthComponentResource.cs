// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="HealthComponentResource.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using Godot;

namespace T3G.Common.Components.Modules;

[Tool]
[GlobalClass, Icon("res://addons/at-icons/node3d/heart.svg")]
public partial class HealthComponentResource : Resource
{
    [Export(PropertyHint.Range, "0, 100, 0.5, prefer_slider")]
    public double MaxHealth { get; set; } = 10;


    [Export(PropertyHint.Range, "0, 100, 0.5, prefer_slider")]
    public double CurrentHealth { get; set; } = 10;
}

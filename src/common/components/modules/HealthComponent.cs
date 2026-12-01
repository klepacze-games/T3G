// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="HealthComponent.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System;
using System.Collections.Generic;
using Godot;
using T3G.Common.Components.Bases;

namespace T3G.Common.Components.Modules;

/// <summary>
/// Component managing entity health, damage, and healing.
/// </summary>
[Tool]
[GlobalClass, Icon("res://addons/at-icons/node3d/heart.svg")]
public partial class HealthComponent : BaseComponent
{
    /// <summary>
    /// Emits whenever object health level changed.
    /// </summary>
    [Signal]
    public delegate void HealthChangedEventHandler(double newHealth, double maxHealth);

    /// <summary>
    /// Emits when object health is below zero.
    /// </summary>
    [Signal]
    public delegate void DiedEventHandler();

    /// <summary>
    /// Gets or sets health data.
    /// </summary>
    [Export]
    private HealthComponentResource? HealthData
    {
        get
        {
            return _healthData;
        }

        set
        {
            _healthData = value;
            UpdateConfigurationWarnings();
        }
    }

    private double _currentHealth;
    private double _maxHealth;
    private HealthComponentResource? _healthData;

    /// <summary>
    /// Gets or sets object max health value. When Max health changed, scale current health up or down.
    /// </summary>
    public double MaxHealth
    {
        get
        {
            return _maxHealth;
        }

        set
        {
            double oldMax = _maxHealth;
            _maxHealth = Mathf.Max(value, 1);
            CurrentHealth = CurrentHealth / oldMax * value;
            EmitSignalHealthChanged(CurrentHealth, value);
        }
    }

    /// <summary>
    /// Gets or sets object current health value.
    /// </summary>
    public double CurrentHealth
    {
        get
        {
            return _currentHealth;
        }

        set
        {
            _currentHealth = Math.Clamp(value, 0, _maxHealth);
            EmitSignalHealthChanged(_currentHealth, _maxHealth);
            if (_currentHealth == 0) EmitSignalDied();
        }
    }

    /// <summary>
    /// Gets current health percentage in range 0.0 to 1.0.
    /// </summary>
    public double HealthLevel => CurrentHealth / MaxHealth;

    /// <summary>
    /// Gets a value indicating whether object is fully healed.
    /// </summary>
    public bool IsHealthFull => CurrentHealth >= MaxHealth;

    /// <summary>
    /// Gets a value indicating whether object is dead.
    /// </summary>
    public bool IsDead => CurrentHealth == 0;

    /// <inheritdoc/>
    public override string[] _GetConfigurationWarnings()
    {
        List<string> warnings = [];

        if (HealthData is null) warnings.Add("Cannot initialize health data! Add HealthData to component using inspector.");

        return [.. warnings, .. base._GetConfigurationWarnings()];
    }

    /// <inheritdoc/>
    public override void _Ready() => Initialize();

    /// <summary>
    /// Initialize health component parameters.
    /// </summary>
    public void Initialize()
    {
        if (HealthData is null) return;
        _currentHealth = HealthData.CurrentHealth;
        MaxHealth = HealthData.MaxHealth;
    }

    /// <summary>
    /// Restore object's health by given amount to <see cref="_maxHealth">MaxHealth</see> value.
    /// </summary>
    /// <param name="hpToHeal">Health amount to restore.</param>
    public void Heal(double hpToHeal)
    {
        if (IsHealthFull) return;
        CurrentHealth += hpToHeal;
    }

    /// <summary>
    /// Deals damages of given amount to object.
    /// </summary>
    /// <param name="damageAmount">Damage to deal.</param>
    public void TakeDamage(double damageAmount)
    {
        if (IsDead) return;
        CurrentHealth -= damageAmount;
    }

    /// <summary>
    /// Increase object max health by given amount and return its current value.
    /// </summary>
    /// <param name="healthToIncrease">Health amount to increase <see cref="MaxHealth"/>.</param>
    /// <returns>Current value of <see cref="MaxHealth"/>.</returns>
    public double IncreaseMaxHealth(double healthToIncrease)
    {
        MaxHealth += healthToIncrease;
        return MaxHealth;
    }

    /// <summary>
    /// Decrease object <see cref="MaxHealth"/> by given value.
    /// </summary>
    /// <param name="healthToDecrease">Health amount to decrease.</param>
    /// <returns>Current <see cref="MaxHealth"/>.</returns>
    public double DecreaseMaxHealth(double healthToDecrease)
    {
        MaxHealth -= healthToDecrease;
        return MaxHealth;
    }
}

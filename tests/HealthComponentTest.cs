// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=
// <copyright file="HealthComponentTest.cs" company="Klepacze Games">
// Copyright (c) Klepacze Games. All rights reserved.
// </copyright>
// =-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=

using System.Threading.Tasks;
using GdUnit4;
using T3G.Common.Components.Modules;
using static GdUnit4.Assertions;

namespace T3G.Tests;


/// <summary>
/// Test Health Componenet mechanisms.
/// </summary>
[TestSuite]
[RequireGodotRuntime]
public class HealthComponentTest
{
    private HealthComponent _healthComponent = null!;

    /// <summary>
    /// Tests configuration.
    /// </summary>
    [BeforeTest]
    public void Setup()
    {
        _healthComponent = AutoFree(new HealthComponent());
        _healthComponent.MaxHealth = 100;
        _healthComponent.CurrentHealth = 50;
    }

    /// <summary>
    /// Healing method test.
    /// </summary>
    [TestCase]
    public void HealthComponent_HealTest()
    {
        _healthComponent.Heal(25u);
        AssertThat(_healthComponent.CurrentHealth).IsEqual(75u);
    }

    /// <summary>
    /// Health changed test.
    /// </summary>
    [TestCase]
    public void HealthComponent_HealthChangedSignalTest()
    {
        _healthComponent.Heal(25u);
        AssertSignal(_healthComponent).IsEmitted(HealthComponent.SignalName.HealthChanged, "75", "100");
        AssertSignal(_healthComponent).IsEmitted(HealthComponent.SignalName.HealthChanged, "75", "100");
    }

    /// <summary>
    /// Take Damage method test.
    /// </summary>
    [TestCase]
    public void HealthComponent_TakeDamageTest()
    {
        _healthComponent.TakeDamage(50u);
        AssertThat(_healthComponent.CurrentHealth).IsEqual(0);
    }

    /// <summary>
    /// Died signal test.
    /// </summary>
    [TestCase]
    public void HealthComponent_DiedSignalTest()
    {
        _healthComponent.TakeDamage(50u);
        AssertSignal(_healthComponent).IsEmitted(HealthComponent.SignalName.Died);
    }

    /// <summary>
    /// Test thath heal is in max range.
    /// </summary>
    [TestCase]
    public void HealthComponent_MaxHeal()
    {
        _healthComponent.Heal(100u);
        AssertThat(_healthComponent.CurrentHealth).IsEqual(100u);
    }

    /// <summary>
    /// Test percentage value object health.
    /// </summary>
    [TestCase]
    public void HealthComponent_Percentage()
    {
        AssertThat(_healthComponent.HealthLevel).IsEqual(0.5);
    }

    /// <summary>
    /// Test that current health value changes when max health changes.
    /// </summary>
    [TestCase]
    public void HealthCompoent_CurrentHealthChangeOnMaxChange()
    {
        _healthComponent.IncreaseMaxHealth(100);
        AssertThat(_healthComponent.CurrentHealth).IsEqual(100);
    }
}

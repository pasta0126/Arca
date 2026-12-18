// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Domain.Setup;
using Xunit;

namespace Arca.Domain.Tests.Setup;

/// <summary>The two marks the guided setup keeps: skipped steps and the dismissal (configuracio-inicial, D2).</summary>
public sealed class SetupChoicesTests
{
    const string Spec = "configuracio-inicial/assistent-de-configuracio";

    [Fact]
    [Trait("spec", Spec + ": Estado de los pasos derivado de los datos (Omitir un paso opcional)")]
    public void Skipping_a_step_twice_keeps_it_once()
    {
        var choices = SetupChoices.New();

        Assert.True(choices.Skip("Students"));
        Assert.False(choices.Skip("Students"));
        Assert.True(choices.Skip("Zones"));

        Assert.Equal(["Students", "Zones"], choices.Skipped);
    }

    [Fact]
    [Trait("spec", Spec + ": Reapertura desde ajustes (Volver a abrir un paso omitido)")]
    public void Forgetting_a_skip_leaves_the_others()
    {
        var choices = SetupChoices.New();
        choices.Skip("Students");
        choices.Skip("Zones");

        Assert.True(choices.Forget("Students"));
        Assert.False(choices.Forget("Students"));

        Assert.Equal(["Zones"], choices.Skipped);
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Descartado)")]
    public void The_first_dismissal_is_kept()
    {
        var choices = SetupChoices.New();
        var first = new DateTimeOffset(2026, 9, 1, 8, 0, 0, TimeSpan.Zero);

        choices.Dismiss(first);
        choices.Dismiss(first.AddDays(3));

        Assert.True(choices.IsDismissed);
        Assert.Equal(first, choices.DismissedAtUtc);
    }
}

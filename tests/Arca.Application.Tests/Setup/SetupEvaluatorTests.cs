// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.Setup;
using Xunit;

namespace Arca.Application.Tests.Setup;

/// <summary>The state of every step worked out from the facts alone (configuracio-inicial, D1, D2 and D6).</summary>
public sealed class SetupEvaluatorTests
{
    const string Spec = "configuracio-inicial/assistent-de-configuracio";

    static readonly SetupFacts _complete = new(HasActiveYear: true, ActiveYearConceptCount: 3, HasCentreName: true, ActiveZoneCount: 2, LockerCount: 300, ActiveYearStudentCount: 200);

    static SetupStepState State(SetupFacts facts, SetupStepId id) => SetupEvaluator.Evaluate(facts).Single(s => s.Id == id);

    static bool Done(SetupFacts facts, SetupStepId id) => State(facts, id).IsDone;

    [Fact]
    [Trait("spec", Spec + ": Pasos del asistente (Lista de pasos)")]
    public void The_catalogue_has_the_six_steps_in_order()
    {
        Assert.Equal(
            [SetupStepId.SchoolYear, SetupStepId.Amounts, SetupStepId.Identity, SetupStepId.Zones, SetupStepId.Lockers, SetupStepId.Students],
            SetupSteps.All.Select(s => s.Id));
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos obligatorios")]
    public void Only_the_school_year_and_the_amounts_are_required()
    {
        Assert.Equal([SetupStepId.SchoolYear, SetupStepId.Amounts], SetupSteps.All.Where(s => s.IsRequired).Select(s => s.Id));
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos del asistente")]
    public void Every_step_has_a_title_and_an_explanation_key_of_the_setup_capability()
    {
        Assert.All(SetupSteps.All, step =>
        {
            Assert.StartsWith("Setup.Label.", step.TitleKey, StringComparison.Ordinal);
            Assert.StartsWith("Setup.Label.", step.ExplanationKey, StringComparison.Ordinal);
        });
    }

    [Fact]
    [Trait("spec", Spec + ": Estado de los pasos derivado de los datos")]
    public void On_an_empty_database_every_step_is_pending()
    {
        Assert.All(SetupEvaluator.Evaluate(SetupFacts.Empty), state => Assert.False(state.IsDone));
    }

    [Fact]
    [Trait("spec", Spec + ": Navegación y progreso (Terminado)")]
    public void With_every_fact_in_place_every_step_is_done()
    {
        Assert.All(SetupEvaluator.Evaluate(_complete), state => Assert.True(state.IsDone));
    }

    [Fact]
    [Trait("spec", Spec + ": Estado de los pasos derivado de los datos (Estados derivados)")]
    public void An_active_year_with_amounts_and_two_zones_and_no_lockers_leaves_identity_lockers_and_students_pending()
    {
        var facts = SetupFacts.Empty with { HasActiveYear = true, ActiveYearConceptCount = 3, ActiveZoneCount = 2 };

        var done = SetupEvaluator.Evaluate(facts).Where(s => s.IsDone).Select(s => s.Id);

        Assert.Equal([SetupStepId.SchoolYear, SetupStepId.Amounts, SetupStepId.Zones], done);
    }

    [Theory]
    [Trait("spec", Spec + ": Paso de importes")]
    [InlineData(0, false)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    public void The_amounts_are_done_only_when_the_active_year_has_the_three_concepts(int concepts, bool expected)
    {
        var facts = SetupFacts.Empty with { HasActiveYear = true, ActiveYearConceptCount = concepts };

        Assert.Equal(expected, Done(facts, SetupStepId.Amounts));
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Aparece un paso pendiente nuevo)")]
    public void Without_an_active_year_because_the_last_one_is_closing_the_year_and_the_amounts_are_pending_again()
    {
        // The year being closed is no longer active: its amounts and students do not count for the new one (D8).
        var facts = _complete with { HasActiveYear = false, ActiveYearConceptCount = 0, ActiveYearStudentCount = 0 };

        Assert.False(Done(facts, SetupStepId.SchoolYear));
        Assert.False(Done(facts, SetupStepId.Amounts));
        Assert.False(Done(facts, SetupStepId.Students));
        Assert.True(Done(facts, SetupStepId.Zones));
        Assert.True(Done(facts, SetupStepId.Lockers));
    }

    [Fact]
    [Trait("spec", Spec + ": Paso de importes (Sin curso activo)")]
    public void Without_an_active_year_the_amounts_say_the_school_year_comes_first()
    {
        Assert.Equal([SetupStepId.SchoolYear], State(SetupFacts.Empty, SetupStepId.Amounts).MissingPrerequisites);
    }

    [Fact]
    [Trait("spec", Spec + ": Paso de alumnos (Sin curso activo)")]
    public void Without_an_active_year_the_students_say_the_school_year_comes_first()
    {
        Assert.Equal([SetupStepId.SchoolYear], State(SetupFacts.Empty, SetupStepId.Students).MissingPrerequisites);
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos de zonas y taquillas (Taquillas sin zonas)")]
    public void Without_zones_the_lockers_say_a_zone_comes_first()
    {
        var state = State(SetupFacts.Empty, SetupStepId.Lockers);

        Assert.True(state.IsBlocked);
        Assert.Equal([SetupStepId.Zones], state.MissingPrerequisites);
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos de zonas y taquillas")]
    public void Lockers_left_in_deactivated_zones_count_as_done_but_say_an_active_zone_is_missing()
    {
        var state = State(SetupFacts.Empty with { LockerCount = 10 }, SetupStepId.Lockers);

        Assert.True(state.IsDone);
        Assert.Equal([SetupStepId.Zones], state.MissingPrerequisites);
    }

    [Fact]
    [Trait("spec", Spec + ": Paso de identidad del centro")]
    public void The_identity_is_done_when_the_centre_has_a_name()
    {
        Assert.False(Done(SetupFacts.Empty, SetupStepId.Identity));
        Assert.True(Done(SetupFacts.Empty with { HasCentreName = true }, SetupStepId.Identity));
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos del asistente")]
    public void The_identity_and_the_zones_have_no_prerequisites()
    {
        Assert.Empty(State(SetupFacts.Empty, SetupStepId.Identity).MissingPrerequisites);
        Assert.Empty(State(SetupFacts.Empty, SetupStepId.Zones).MissingPrerequisites);
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos del asistente")]
    public void A_new_step_is_only_a_definition()
    {
        var extra = new SetupStep(SetupStepId.Students, "Setup.Label.X", "Setup.Label.Y", IsRequired: false, [SetupStepId.Zones], f => f.LockerCount > 5);

        var states = SetupEvaluator.Evaluate([SetupSteps.Get(SetupStepId.Zones), extra], SetupFacts.Empty with { ActiveZoneCount = 1, LockerCount = 6 });

        Assert.True(states[1].IsDone);
        Assert.False(states[1].IsBlocked);
    }
}

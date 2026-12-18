// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Domain.ConceptAmounts;

namespace Arca.Application.Setup;

/// <summary>
/// The catalogue of the guided setup, in order: school year, amounts, identity of the centre, zones, lockers and students
/// (configuracio-inicial, D1, D6 and D10). Only the active year and its amounts are required (D3).
/// </summary>
public static class SetupSteps
{
    static readonly int _conceptCount = Enum.GetValues<ChargeConcept>().Length;

    public static IReadOnlyList<SetupStep> All { get; } =
    [
        new(SetupStepId.SchoolYear, "Setup.Label.SchoolYear", "Setup.Label.SchoolYearExplanation", IsRequired: true, [],
            facts => facts.HasActiveYear),
        new(SetupStepId.Amounts, "Setup.Label.Amounts", "Setup.Label.AmountsExplanation", IsRequired: true, [SetupStepId.SchoolYear],
            facts => facts.HasActiveYear && facts.ActiveYearConceptCount >= _conceptCount),
        new(SetupStepId.Identity, "Setup.Label.Identity", "Setup.Label.IdentityExplanation", IsRequired: false, [],
            facts => facts.HasCentreName),
        new(SetupStepId.Zones, "Setup.Label.Zones", "Setup.Label.ZonesExplanation", IsRequired: false, [],
            facts => facts.ActiveZoneCount > 0),
        new(SetupStepId.Lockers, "Setup.Label.Lockers", "Setup.Label.LockersExplanation", IsRequired: false, [SetupStepId.Zones],
            facts => facts.LockerCount > 0),
        new(SetupStepId.Students, "Setup.Label.Students", "Setup.Label.StudentsExplanation", IsRequired: false, [SetupStepId.SchoolYear],
            facts => facts.HasActiveYear && facts.ActiveYearStudentCount > 0),
    ];

    public static SetupStep Get(SetupStepId id) => All.First(step => step.Id == id);
}

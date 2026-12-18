// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>
/// What the guided setup needs to know about the data, read in one query (configuracio-inicial, D2). The state of every
/// step is worked out from these facts alone, so changes made outside the guide, a restored copy or another database
/// are reflected without anything being stored.
/// </summary>
/// <param name="HasActiveYear">Whether there is an active school year.</param>
/// <param name="ActiveYearConceptCount">How many of the concepts have an amount in the active year (0 without an active year).</param>
/// <param name="HasCentreName">Whether the centre has a name.</param>
/// <param name="ActiveZoneCount">Zones that are not deactivated.</param>
/// <param name="LockerCount">Lockers that are not retired.</param>
/// <param name="ActiveYearStudentCount">Students enrolled in the active year (0 without an active year).</param>
public sealed record SetupFacts(
    bool HasActiveYear,
    int ActiveYearConceptCount,
    bool HasCentreName,
    int ActiveZoneCount,
    int LockerCount,
    int ActiveYearStudentCount)
{
    /// <summary>An empty database.</summary>
    public static SetupFacts Empty { get; } = new(false, 0, false, 0, 0, 0);
}

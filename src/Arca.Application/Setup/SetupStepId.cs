// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>The steps of the guided setup, by their stable names, in the order the guide shows them (configuracio-inicial, D1).</summary>
public enum SetupStepId
{
    SchoolYear,
    Amounts,
    Identity,
    Zones,
    Lockers,
    Students,
}

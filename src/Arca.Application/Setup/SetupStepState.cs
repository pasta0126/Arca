// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>Where one step stands against the data: done or pending, and which of its prerequisites are still pending.</summary>
/// <param name="Step">The definition of the step.</param>
/// <param name="IsDone">Whether the data fulfils the step.</param>
/// <param name="MissingPrerequisites">Prerequisites that are not done yet, in catalogue order; empty when the step can be done now.</param>
public sealed record SetupStepState(SetupStep Step, bool IsDone, IReadOnlyList<SetupStepId> MissingPrerequisites)
{
    public SetupStepId Id => Step.Id;

    public bool IsBlocked => MissingPrerequisites.Count > 0;
}

// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>How a step is shown.</summary>
public enum SetupStepStatus
{
    Pending,
    Done,

    /// <summary>Pending, but the centre chose to do it later. Only optional steps can be skipped.</summary>
    Skipped,
}

/// <summary>Where one step stands against the data: done, pending or skipped, and which of its prerequisites are still pending.</summary>
/// <param name="Step">The definition of the step.</param>
/// <param name="IsDone">Whether the data fulfils the step.</param>
/// <param name="MissingPrerequisites">Prerequisites that are not done yet, in catalogue order; empty when the step can be done now.</param>
/// <param name="IsSkipped">Whether the centre skipped the step; never true for a step that is done.</param>
public sealed record SetupStepState(SetupStep Step, bool IsDone, IReadOnlyList<SetupStepId> MissingPrerequisites, bool IsSkipped = false)
{
    public SetupStepId Id => Step.Id;

    public bool IsBlocked => MissingPrerequisites.Count > 0;

    public SetupStepStatus Status => IsDone ? SetupStepStatus.Done : IsSkipped ? SetupStepStatus.Skipped : SetupStepStatus.Pending;
}

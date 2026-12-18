// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>What the start of the application does with the guided setup.</summary>
/// <param name="ShouldOpen">Whether to open the guide.</param>
/// <param name="StartAt">The step to open it at.</param>
public sealed record SetupLaunch(bool ShouldOpen, SetupStepId? StartAt)
{
    public static SetupLaunch None { get; } = new(false, null);

    /// <summary>
    /// The rule of configuracio-inicial, D4: open while a required step is pending, even after a dismissal (a year that
    /// went into closing brings the school year back); otherwise open only while the guide was never dismissed nor
    /// finished and some step is still pending and not skipped. It opens at the first pending step.
    /// </summary>
    public static SetupLaunch Decide(SetupStatus status)
    {
        if (status.HasRequiredPending)
        {
            return new(true, status.Steps.First(s => !s.IsDone).Id);
        }

        return !status.IsDismissed && status.NextPending is { } next ? new(true, next) : None;
    }
}

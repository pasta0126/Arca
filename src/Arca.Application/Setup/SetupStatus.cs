// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>
/// The guided setup as a whole: the state of every step, the progress «N de M», the next step to suggest and whether the
/// guide can be dismissed (configuracio-inicial, D3 and D4).
/// </summary>
/// <param name="Steps">Every step, in catalogue order.</param>
/// <param name="IsDismissed">Whether the centre dismissed or finished the guide.</param>
public sealed record SetupStatus(IReadOnlyList<SetupStepState> Steps, bool IsDismissed)
{
    public int DoneCount => Steps.Count(s => s.IsDone);

    public int Total => Steps.Count;

    public bool IsComplete => Steps.All(s => s.IsDone);

    /// <summary>Whether a required step is still pending: then the guide cannot be dismissed and opens at every start.</summary>
    public bool HasRequiredPending => Steps.Any(s => s.Step.IsRequired && !s.IsDone);

    /// <summary>The first step that is pending and not skipped, or null if there is none.</summary>
    public SetupStepId? NextPending => Steps.FirstOrDefault(s => s.Status == SetupStepStatus.Pending)?.Id;
}

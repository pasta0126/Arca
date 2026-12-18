// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>
/// The only place that works out the state of the steps (configuracio-inicial, D2 and D6): a pure function of the facts,
/// with no data access, clock or network (docs/convenciones.md, section 7).
/// </summary>
public static class SetupEvaluator
{
    public static IReadOnlyList<SetupStepState> Evaluate(SetupFacts facts, IReadOnlyCollection<SetupStepId>? skipped = null) =>
        Evaluate(SetupSteps.All, facts, skipped);

    /// <summary>The state of each step. A skip only counts for a pending step: once the data fulfils it, the step is done.</summary>
    public static IReadOnlyList<SetupStepState> Evaluate(IReadOnlyList<SetupStep> steps, SetupFacts facts, IReadOnlyCollection<SetupStepId>? skipped = null)
    {
        skipped ??= [];
        var done = steps.ToDictionary(step => step.Id, step => step.IsDone(facts));
        return steps
            .Select(step => new SetupStepState(
                step,
                done[step.Id],
                step.Prerequisites.Where(prerequisite => !done.GetValueOrDefault(prerequisite)).ToList(),
                IsSkipped: !done[step.Id] && skipped.Contains(step.Id)))
            .ToList();
    }
}

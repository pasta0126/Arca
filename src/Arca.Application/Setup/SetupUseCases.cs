// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.Common;
using Arca.Domain.Common;
using Arca.Domain.Setup;

namespace Arca.Application.Setup;

/// <summary>
/// Reads the state of the guided setup. A skip whose step the data now fulfils is forgotten here (configuracio-inicial,
/// D2), so the step is pending again, and not skipped, if the data later stops fulfilling it.
/// </summary>
public sealed class GetSetupStatusHandler(ISetupSummaryReader summary, ISetupChoicesRepository choices, IUnitOfWork unit)
{
    public Task<Result<SetupStatus>> HandleAsync(CancellationToken ct) => unit.RunAsync(async token =>
    {
        var facts = await summary.ReadAsync(token);
        var stored = await choices.GetAsync(token);
        var skipped = SkippedOf(stored);
        var states = SetupEvaluator.Evaluate(facts, skipped);

        if (stored is not null)
        {
            var forgotten = false;
            foreach (var state in states.Where(s => s.IsDone && skipped.Contains(s.Id)))
            {
                forgotten |= stored.Forget(state.Id.ToString());
            }

            if (forgotten)
            {
                await choices.UpdateAsync(stored, token);
            }
        }

        return Result<SetupStatus>.Success(new SetupStatus(states, stored?.IsDismissed ?? false));
    }, ct);

    internal static IReadOnlyCollection<SetupStepId> SkippedOf(SetupChoices? stored) =>
        stored is null ? [] : stored.Skipped.Select(name => Enum.TryParse<SetupStepId>(name, out var id) ? id : (SetupStepId?)null)
            .OfType<SetupStepId>().ToHashSet();
}

/// <summary>Decides at start whether the guided setup opens, and at which step (configuracio-inicial, D4).</summary>
public sealed class DecideSetupLaunchHandler(GetSetupStatusHandler status)
{
    public async Task<Result<SetupLaunch>> HandleAsync(CancellationToken ct)
    {
        var read = await status.HandleAsync(ct);
        return read.IsSuccess ? Result<SetupLaunch>.Success(SetupLaunch.Decide(read.Value!)) : Result<SetupLaunch>.Failure(read.Error!);
    }
}

/// <summary>Skips an optional step, to do it later. A required step is refused (configuracio-inicial, D3).</summary>
public sealed class SkipSetupStepHandler(ISetupChoicesRepository choices, IUnitOfWork unit)
{
    public Task<Result<SetupStepId>> HandleAsync(SetupStepId step, CancellationToken ct) => unit.RunAsync(async token =>
    {
        if (SetupSteps.Get(step).IsRequired)
        {
            return Result<SetupStepId>.Failure(SetupErrors.RequiredStepCannotBeSkipped);
        }

        var stored = await choices.GetAsync(token);
        if (stored is null)
        {
            stored = SetupChoices.New();
            stored.Skip(step.ToString());
            await choices.AddAsync(stored, token);
        }
        else if (stored.Skip(step.ToString()))
        {
            await choices.UpdateAsync(stored, token);
        }

        return Result<SetupStepId>.Success(step);
    }, ct);
}

/// <summary>
/// Dismisses or finishes the guided setup: it no longer opens by itself and stays available from the settings. Refused
/// while the school year or the amounts are pending (configuracio-inicial, D3).
/// </summary>
public sealed class DismissSetupHandler(ISetupSummaryReader summary, ISetupChoicesRepository choices, IUnitOfWork unit, IClock clock)
{
    public Task<Result<bool>> HandleAsync(CancellationToken ct) => unit.RunAsync(async token =>
    {
        var states = SetupEvaluator.Evaluate(await summary.ReadAsync(token));
        if (states.Any(s => s.Step.IsRequired && !s.IsDone))
        {
            return Result<bool>.Failure(SetupErrors.RequiredStepsPending);
        }

        var stored = await choices.GetAsync(token);
        if (stored is null)
        {
            stored = SetupChoices.New();
            stored.Dismiss(clock.UtcNow);
            await choices.AddAsync(stored, token);
        }
        else if (!stored.IsDismissed)
        {
            stored.Dismiss(clock.UtcNow);
            await choices.UpdateAsync(stored, token);
        }

        return Result<bool>.Success(true);
    }, ct);
}

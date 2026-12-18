// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Domain.Setup;

/// <summary>
/// The only things the guided setup keeps (configuracio-inicial, D2): which steps the centre chose to skip and whether it
/// dismissed the guide. Everything else is worked out from the data. One row in the database, so it travels with the
/// backups; a skip restored from an old copy is harmless, because it only changes how a pending step is shown. No personal data.
/// </summary>
public sealed class SetupChoices
{
    /// <summary>The choices are a single row; this is its identity in the table.</summary>
    public static readonly Guid SingleId = new("5b8e2c41-7d3a-4f19-a6c0-2e9d1b7f4a83");

    const char Separator = ',';

    public SetupChoices(Guid id, string skippedSteps, DateTimeOffset? dismissedAtUtc)
    {
        Id = id;
        SkippedSteps = skippedSteps;
        DismissedAtUtc = dismissedAtUtc;
    }

    public Guid Id { get; }

    /// <summary>The stable names of the skipped steps, separated by commas, in the order they were skipped.</summary>
    public string SkippedSteps { get; private set; }

    /// <summary>When the guide was dismissed or finished, or null while it never was.</summary>
    public DateTimeOffset? DismissedAtUtc { get; private set; }

    public bool IsDismissed => DismissedAtUtc is not null;

    public static SetupChoices New() => new(SingleId, string.Empty, null);

    public IReadOnlyList<string> Skipped =>
        SkippedSteps.Split(Separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public bool IsSkipped(string step) => Skipped.Contains(step, StringComparer.Ordinal);

    /// <summary>Marks a step as skipped. Returns false if it already was.</summary>
    public bool Skip(string step)
    {
        if (string.IsNullOrWhiteSpace(step) || step.Contains(Separator, StringComparison.Ordinal))
        {
            throw new ArgumentException("A step name is a single word.", nameof(step));
        }

        if (IsSkipped(step))
        {
            return false;
        }

        SkippedSteps = string.Join(Separator, Skipped.Append(step));
        return true;
    }

    /// <summary>Forgets that a step was skipped, for example because the data now fulfils it. Returns false if it was not skipped.</summary>
    public bool Forget(string step)
    {
        if (!IsSkipped(step))
        {
            return false;
        }

        SkippedSteps = string.Join(Separator, Skipped.Where(s => !string.Equals(s, step, StringComparison.Ordinal)));
        return true;
    }

    /// <summary>Records that the guide was dismissed or finished. The first time is kept.</summary>
    public void Dismiss(DateTimeOffset nowUtc) => DismissedAtUtc ??= nowUtc;
}

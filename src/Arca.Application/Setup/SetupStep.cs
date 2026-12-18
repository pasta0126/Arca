// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>
/// One step of the guided setup, declared rather than coded into the guide (configuracio-inicial, D1): adding a step is
/// adding a definition to <see cref="SetupSteps"/>. <paramref name="IsDone"/> is a pure function of the facts.
/// </summary>
/// <param name="Id">The stable name of the step.</param>
/// <param name="TitleKey">Resource key of the title.</param>
/// <param name="ExplanationKey">Resource key of the sentence that says what the step is for.</param>
/// <param name="IsRequired">Whether the step can neither be skipped nor the guide dismissed while it is pending (D3).</param>
/// <param name="Prerequisites">Steps that must be done first; the step can still be opened, and says what is missing (D6).</param>
/// <param name="IsDone">Whether the data already fulfils the step.</param>
public sealed record SetupStep(
    SetupStepId Id,
    string TitleKey,
    string ExplanationKey,
    bool IsRequired,
    IReadOnlyList<SetupStepId> Prerequisites,
    Func<SetupFacts, bool> IsDone);

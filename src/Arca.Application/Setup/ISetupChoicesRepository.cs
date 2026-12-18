// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Domain.Setup;

namespace Arca.Application.Setup;

/// <summary>Where the choices of the guided setup are kept: one row in the database.</summary>
public interface ISetupChoicesRepository
{
    /// <summary>The choices, or null while nothing was ever skipped or dismissed.</summary>
    Task<SetupChoices?> GetAsync(CancellationToken ct);

    Task AddAsync(SetupChoices choices, CancellationToken ct);

    /// <summary>Saves the changes made to the choices that were loaded from here.</summary>
    Task UpdateAsync(SetupChoices choices, CancellationToken ct);
}

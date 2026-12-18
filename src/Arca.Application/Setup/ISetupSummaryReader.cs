// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

namespace Arca.Application.Setup;

/// <summary>Reads the facts of the guided setup in a single query, with nothing loaded lazily (configuracio-inicial, D2).</summary>
public interface ISetupSummaryReader
{
    Task<SetupFacts> ReadAsync(CancellationToken ct);
}

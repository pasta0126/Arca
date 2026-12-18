// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.Setup;
using Arca.Domain.Setup;
using Arca.Infrastructure.Inventory;
using Microsoft.EntityFrameworkCore;

namespace Arca.Infrastructure.Setup;

sealed class EfSetupChoicesRepository(EfInventory owner) : ISetupChoicesRepository
{
    public Task<SetupChoices?> GetAsync(CancellationToken ct) =>
        owner.UseAsync(context => context.Set<SetupChoices>().FirstOrDefaultAsync(ct));

    public Task AddAsync(SetupChoices choices, CancellationToken ct) => owner.WriteAsync(async context =>
    {
        context.Set<SetupChoices>().Add(choices);
        await context.SaveChangesAsync(ct);
    });

    public Task UpdateAsync(SetupChoices choices, CancellationToken ct) => owner.WriteAsync(context => context.SaveChangesAsync(ct));
}

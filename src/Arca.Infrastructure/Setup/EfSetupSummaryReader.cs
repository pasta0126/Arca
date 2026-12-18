// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.Setup;
using Arca.Domain.ConceptAmounts;
using Arca.Domain.Enrollments;
using Arca.Domain.Identity;
using Arca.Domain.Lockers;
using Arca.Domain.SchoolYears;
using Arca.Domain.Zones;
using Arca.Infrastructure.Inventory;
using Microsoft.EntityFrameworkCore;

namespace Arca.Infrastructure.Setup;

/// <summary>The facts of the guided setup over the encrypted database: counts only, never the rows themselves.</summary>
sealed class EfSetupSummaryReader(EfInventory owner) : ISetupSummaryReader
{
    public Task<SetupFacts> ReadAsync(CancellationToken ct) => owner.UseAsync(async context =>
    {
        var activeYearId = await context.Set<AcademicYear>().Where(y => y.IsActive).Select(y => (Guid?)y.Id).FirstOrDefaultAsync(ct);
        var concepts = activeYearId is { } yearId
            ? await context.Set<ConceptAmount>().Where(a => a.YearId == yearId).Select(a => a.Concept).Distinct().CountAsync(ct)
            : 0;
        var students = activeYearId is { } enrolledYear
            ? await context.Set<Enrollment>().Where(e => e.YearId == enrolledYear).Select(e => e.StudentId).Distinct().CountAsync(ct)
            : 0;
        var hasName = await context.Set<CentreIdentity>().AnyAsync(i => i.Name != null && i.Name != "", ct);
        var zones = await context.Set<Zone>().CountAsync(z => z.IsActive, ct);
        var lockers = await context.Set<Locker>().CountAsync(l => l.RetiredAtUtc == null, ct);
        return new SetupFacts(activeYearId is not null, concepts, hasName, zones, lockers, students);
    });
}

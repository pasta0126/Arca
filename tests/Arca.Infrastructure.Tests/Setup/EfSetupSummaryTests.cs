// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.ConceptAmounts.SetConceptAmounts;
using Arca.Application.Identity;
using Arca.Application.Lockers.CreateLockerRange;
using Arca.Application.SchoolYears.CreateAcademicYear;
using Arca.Application.Setup;
using Arca.Application.Storage;
using Arca.Application.Zones.CreateZone;
using Arca.Infrastructure.Inventory;
using Arca.Infrastructure.Storage;
using Arca.Infrastructure.Tests.Storage;
using Arca.Testing;
using Xunit;

namespace Arca.Infrastructure.Tests.Setup;

/// <summary>The facts of the guided setup read from a real encrypted database (configuracio-inicial, D2).</summary>
public sealed class EfSetupSummaryTests : IDisposable
{
    const string Spec = "configuracio-inicial/assistent-de-configuracio";

    readonly TempDirectory _dir = new();
    readonly DatabaseKey _key = TestKeys.FromSeed("setup");

    public void Dispose() => _dir.Dispose();

    async Task<EfInventory> NewStoreAsync()
    {
        var path = _dir.File("arca.db");
        var created = await ArcaDatabase.CreateAsync(path, _key);
        await created.Value!.DisposeAsync();
        return new EfInventory(() => new ArcaDbContext(path, _key));
    }

    [Fact]
    [Trait("spec", Spec + ": Estado de los pasos derivado de los datos")]
    public async Task A_new_database_reads_as_empty()
    {
        var store = await NewStoreAsync();

        Assert.Equal(SetupFacts.Empty, await store.SetupSummary.ReadAsync(default));
    }

    [Fact]
    [Trait("spec", Spec + ": Estado de los pasos derivado de los datos (Cambio fuera del asistente)")]
    public async Task What_the_usual_screens_create_is_read_back_as_facts()
    {
        var store = await NewStoreAsync();
        var clock = new FakeClock(new DateTimeOffset(2026, 9, 15, 8, 0, 0, TimeSpan.Zero));
        var year = (await new CreateAcademicYearHandler(store.Years, store).HandleAsync(new CreateAcademicYearRequest(new DateOnly(2026, 9, 1), new DateOnly(2027, 6, 30)), default)).Value!;
        await new SetConceptAmountsHandler(store.Years, store.ConceptAmounts, store.ConceptAmountEvents, store, clock)
            .HandleAsync(new SetConceptAmountsRequest(year.Id, 50m, 20m, 10m), default);
        await new SaveCentreIdentityHandler(store.Identity, store).HandleAsync(new SaveCentreIdentityRequest("Institut Exemple", LogoChange.Keep, null, null), default);
        var zone = (await new CreateZoneHandler(store.Zones, store).HandleAsync(new CreateZoneRequest("Planta 0"), default)).Value!;
        var range = new CreateLockerRangeHandler(store.Lockers, store.Zones, store.Events, store, clock);
        var plan = (await range.AnalyzeAsync(new CreateLockerRangeRequest(1, 12, zone.Id), null, default)).Value!;
        await range.ApplyAsync(plan, null, default);

        var facts = await store.SetupSummary.ReadAsync(default);

        Assert.Equal(new SetupFacts(HasActiveYear: true, ActiveYearConceptCount: 3, HasCentreName: true, ActiveZoneCount: 1, LockerCount: 12, ActiveYearStudentCount: 0), facts);
    }
}

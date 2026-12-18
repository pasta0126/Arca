// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.Setup;
using Arca.Application.Storage;
using Arca.Infrastructure.Inventory;
using Arca.Infrastructure.Storage;
using Arca.Infrastructure.Tests.Storage;
using Arca.Testing;
using Xunit;

namespace Arca.Infrastructure.Tests.Setup;

/// <summary>The marks of the guided setup over a real encrypted database: they survive closing the application (configuracio-inicial, D2).</summary>
public sealed class EfSetupChoicesTests : IDisposable
{
    const string Spec = "configuracio-inicial/assistent-de-configuracio";

    readonly TempDirectory _dir = new();
    readonly DatabaseKey _key = TestKeys.FromSeed("setup-choices");

    public void Dispose() => _dir.Dispose();

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Retomar tras cerrar)")]
    public async Task A_skip_and_a_dismissal_are_read_back_after_reopening_the_database()
    {
        var path = _dir.File("arca.db");
        var created = await ArcaDatabase.CreateAsync(path, _key);
        await created.Value!.DisposeAsync();
        var store = new EfInventory(() => new ArcaDbContext(path, _key));
        var clock = new FakeClock(new DateTimeOffset(2026, 9, 1, 8, 0, 0, TimeSpan.Zero));

        Assert.True((await new SkipSetupStepHandler(store.SetupChoices, store).HandleAsync(SetupStepId.Students, default)).IsSuccess);
        Assert.Equal(SetupErrors.RequiredStepsPending, (await new DismissSetupHandler(store.SetupSummary, store.SetupChoices, store, clock).HandleAsync(default)).Error);

        var reopened = new EfInventory(() => new ArcaDbContext(path, _key));
        var status = (await new GetSetupStatusHandler(reopened.SetupSummary, reopened.SetupChoices, reopened).HandleAsync(default)).Value!;

        Assert.Equal(SetupStepStatus.Skipped, status.Steps.Single(s => s.Id == SetupStepId.Students).Status);
        Assert.False(status.IsDismissed);
        Assert.Equal(new SetupLaunch(true, SetupStepId.SchoolYear), SetupLaunch.Decide(status));
    }
}

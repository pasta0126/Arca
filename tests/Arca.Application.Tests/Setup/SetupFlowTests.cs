// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Application.Common;
using Arca.Application.Setup;
using Arca.Domain.Common;
using Arca.Domain.Setup;
using Arca.Testing;
using Xunit;

namespace Arca.Application.Tests.Setup;

/// <summary>Skipping, dismissing and the decision to open the guide at start (configuracio-inicial, D2, D3 and D4).</summary>
public sealed class SetupFlowTests
{
    const string Spec = "configuracio-inicial/assistent-de-configuracio";

    static readonly SetupFacts _requiredDone = SetupFacts.Empty with { HasActiveYear = true, ActiveYearConceptCount = 3 };

    readonly Facts _facts = new();
    readonly Choices _choices = new();
    readonly ImmediateUnit _unit = new();
    readonly FakeClock _clock = new(new DateTimeOffset(2026, 9, 1, 8, 0, 0, TimeSpan.Zero));

    GetSetupStatusHandler Status => new(_facts, _choices, _unit);

    Task<Result<SetupLaunch>> LaunchAsync() => new DecideSetupLaunchHandler(Status).HandleAsync(default);

    Task<Result<SetupStepId>> SkipAsync(SetupStepId step) => new SkipSetupStepHandler(_choices, _unit).HandleAsync(step, default);

    Task<Result<bool>> DismissAsync() => new DismissSetupHandler(_facts, _choices, _unit, _clock).HandleAsync(default);

    [Fact]
    [Trait("spec", Spec + ": Pasos obligatorios (Omitir un paso obligatorio)")]
    public async Task Skipping_the_school_year_is_refused()
    {
        var result = await SkipAsync(SetupStepId.SchoolYear);

        Assert.Equal(SetupErrors.RequiredStepCannotBeSkipped, result.Error);
        Assert.Null(_choices.Stored);
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos obligatorios (Omitir un paso obligatorio)")]
    public async Task Skipping_the_amounts_is_refused()
    {
        Assert.Equal(SetupErrors.RequiredStepCannotBeSkipped, (await SkipAsync(SetupStepId.Amounts)).Error);
    }

    [Fact]
    [Trait("spec", Spec + ": Estado de los pasos derivado de los datos (Omitir un paso opcional)")]
    public async Task A_skipped_optional_step_shows_as_skipped_and_does_not_stop_finishing()
    {
        _facts.Value = _requiredDone with { HasCentreName = true, ActiveZoneCount = 1, LockerCount = 10 };

        await SkipAsync(SetupStepId.Students);
        var status = (await Status.HandleAsync(default)).Value!;

        Assert.Equal(SetupStepStatus.Skipped, status.Steps.Single(s => s.Id == SetupStepId.Students).Status);
        Assert.Null(status.NextPending);
        Assert.True((await DismissAsync()).IsSuccess);
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos obligatorios (Descartar sin lo obligatorio)")]
    public async Task Dismissing_with_the_amounts_pending_is_refused()
    {
        _facts.Value = SetupFacts.Empty with { HasActiveYear = true, ActiveYearConceptCount = 1 };

        var result = await DismissAsync();

        Assert.Equal(SetupErrors.RequiredStepsPending, result.Error);
        Assert.Null(_choices.Stored);
    }

    [Fact]
    [Trait("spec", Spec + ": Pasos obligatorios (Descartar con lo obligatorio hecho)")]
    public async Task Dismissing_with_the_required_steps_done_leaves_the_rest_pending_for_the_settings()
    {
        _facts.Value = _requiredDone;

        Assert.True((await DismissAsync()).IsSuccess);
        var status = (await Status.HandleAsync(default)).Value!;

        Assert.True(status.IsDismissed);
        Assert.Equal(SetupStepId.Identity, status.NextPending);
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Retomar tras cerrar)")]
    public async Task With_the_amounts_pending_the_guide_opens_at_the_amounts()
    {
        _facts.Value = SetupFacts.Empty with { HasActiveYear = true };

        var launch = (await LaunchAsync()).Value!;

        Assert.Equal(new SetupLaunch(true, SetupStepId.Amounts), launch);
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación")]
    public async Task On_a_new_database_the_guide_opens_at_the_school_year()
    {
        Assert.Equal(new SetupLaunch(true, SetupStepId.SchoolYear), (await LaunchAsync()).Value);
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Retomar tras cerrar)")]
    public async Task Never_dismissed_with_the_required_steps_done_the_guide_opens_at_the_first_pending_step_not_skipped()
    {
        _facts.Value = _requiredDone;
        await SkipAsync(SetupStepId.Identity);

        Assert.Equal(new SetupLaunch(true, SetupStepId.Zones), (await LaunchAsync()).Value);
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Descartado)")]
    public async Task Dismissed_with_the_required_steps_done_the_guide_does_not_open_by_itself()
    {
        _facts.Value = _requiredDone;
        await DismissAsync();

        Assert.Equal(SetupLaunch.None, (await LaunchAsync()).Value);
    }

    [Fact]
    [Trait("spec", Spec + ": Reanudación (Aparece un paso pendiente nuevo)")]
    public async Task Dismissed_and_then_without_an_active_year_the_guide_opens_again_at_the_school_year()
    {
        _facts.Value = _requiredDone;
        await DismissAsync();
        _facts.Value = SetupFacts.Empty with { ActiveZoneCount = 2, LockerCount = 100 }; // the year went into closing

        Assert.Equal(new SetupLaunch(true, SetupStepId.SchoolYear), (await LaunchAsync()).Value);
    }

    [Fact]
    [Trait("spec", Spec + ": Navegación y progreso (Terminado)")]
    public async Task With_every_step_done_the_guide_does_not_open()
    {
        _facts.Value = new SetupFacts(true, 3, true, 1, 1, 1);

        Assert.Equal(SetupLaunch.None, (await LaunchAsync()).Value);
    }

    [Fact]
    [Trait("spec", Spec + ": Reapertura desde ajustes (Volver a abrir un paso omitido)")]
    public async Task A_skipped_step_the_data_fulfils_is_forgotten_and_is_pending_again_if_the_data_goes()
    {
        _facts.Value = _requiredDone;
        await SkipAsync(SetupStepId.Zones);

        _facts.Value = _requiredDone with { ActiveZoneCount = 1 };
        var done = (await Status.HandleAsync(default)).Value!;
        Assert.Equal(SetupStepStatus.Done, done.Steps.Single(s => s.Id == SetupStepId.Zones).Status);
        Assert.Empty(_choices.Stored!.Skipped);

        _facts.Value = _requiredDone; // the zone was deleted afterwards
        var pending = (await Status.HandleAsync(default)).Value!;
        Assert.Equal(SetupStepStatus.Pending, pending.Steps.Single(s => s.Id == SetupStepId.Zones).Status);
    }

    [Fact]
    [Trait("spec", Spec + ": Navegación y progreso (Progreso)")]
    public async Task The_progress_counts_the_steps_done_out_of_six()
    {
        _facts.Value = _requiredDone with { ActiveZoneCount = 1 };

        var status = (await Status.HandleAsync(default)).Value!;

        Assert.Equal((3, 6), (status.DoneCount, status.Total));
    }

    sealed class Facts : ISetupSummaryReader
    {
        public SetupFacts Value { get; set; } = SetupFacts.Empty;

        public Task<SetupFacts> ReadAsync(CancellationToken ct) => Task.FromResult(Value);
    }

    sealed class Choices : ISetupChoicesRepository
    {
        public SetupChoices? Stored { get; private set; }

        public Task<SetupChoices?> GetAsync(CancellationToken ct) => Task.FromResult(Stored);

        public Task AddAsync(SetupChoices choices, CancellationToken ct)
        {
            Stored = choices;
            return Task.CompletedTask;
        }

        public Task UpdateAsync(SetupChoices choices, CancellationToken ct) => Task.CompletedTask;
    }

    sealed class ImmediateUnit : IUnitOfWork
    {
        public Task<Result<T>> RunAsync<T>(Func<CancellationToken, Task<Result<T>>> work, CancellationToken ct) => work(ct);
    }
}

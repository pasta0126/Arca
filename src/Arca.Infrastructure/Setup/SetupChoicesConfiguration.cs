// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using Arca.Domain.Setup;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Arca.Infrastructure.Setup;

sealed class SetupChoicesConfiguration : IEntityTypeConfiguration<SetupChoices>
{
    public void Configure(EntityTypeBuilder<SetupChoices> choices)
    {
        choices.ToTable("SetupChoices");
        choices.HasKey(c => c.Id);
        choices.Property(c => c.Id).ValueGeneratedNever();
        choices.Property(c => c.SkippedSteps).HasMaxLength(200).IsRequired();
        choices.Property(c => c.DismissedAtUtc);
        choices.Ignore(c => c.Skipped);
        choices.Ignore(c => c.IsDismissed);
    }
}

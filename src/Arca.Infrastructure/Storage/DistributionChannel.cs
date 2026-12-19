// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using System.Reflection;

namespace Arca.Infrastructure.Storage;

/// <summary>How this build reaches the user. It decides where the data lives and how new versions are looked for.</summary>
public enum DistributionChannel
{
    /// <summary>Every build that does not come from the Microsoft Store.</summary>
    Portable,

    /// <summary>The MSIX package of the Microsoft Store.</summary>
    Store,
}

/// <summary>
/// The channel is fixed when building, with the MSBuild property ArcaChannel, and never guessed at run time
/// (distribucio-store, D1).
/// </summary>
public static class DistributionChannels
{
    const string MetadataKey = "ArcaChannel";

    public static DistributionChannel Current { get; } = Parse(
        typeof(DistributionChannels).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(a => a.Key == MetadataKey).Value);

    public static DistributionChannel Parse(string? value) => value switch
    {
        nameof(DistributionChannel.Portable) => DistributionChannel.Portable,
        nameof(DistributionChannel.Store) => DistributionChannel.Store,
        _ => throw new InvalidOperationException($"Unknown distribution channel: '{value}'"),
    };
}

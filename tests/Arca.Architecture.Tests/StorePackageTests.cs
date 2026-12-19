// SPDX-License-Identifier: GPL-3.0-or-later
// Copyright (c) 2026 Guillermo Garcia Carballo

using System.Xml.Linq;
using Xunit;

namespace Arca.Architecture.Tests;

/// <summary>The Store package takes its version and identity from their only sources (distribucio-store).</summary>
public sealed class StorePackageTests
{
    static string Build(params string[] path)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Arca.slnx")))
        {
            dir = dir.Parent;
        }

        return Path.Combine([dir!.FullName, .. path]);
    }

    [Fact]
    [Trait("spec", "distribucio-store: Versión del paquete")]
    public void The_manifest_is_a_template_filled_from_the_version_and_identity_sources()
    {
        var manifest = XDocument.Load(Build("build", "store", "Package.appxmanifest"));
        var identity = manifest.Root!.Elements().Single(e => e.Name.LocalName == "Identity");

        Assert.Equal("@VERSION@", identity.Attribute("Version")!.Value);
        Assert.Equal("@NAME@", identity.Attribute("Name")!.Value);
        Assert.Equal("@PUBLISHER@", identity.Attribute("Publisher")!.Value);

        var script = File.ReadAllText(Build("build", "package-store.sh"));
        Assert.Contains("prop Directory.Build.props Version", script, StringComparison.Ordinal);
        Assert.Contains("build/publish.sh win-x64 Store", script, StringComparison.Ordinal);
    }

    [Fact]
    [Trait("spec", "distribucio-store: Paquete MSIX para la Store")]
    public void Every_logo_of_the_manifest_exists()
    {
        var manifest = XDocument.Load(Build("build", "store", "Package.appxmanifest"));
        var logos = manifest.Descendants().Attributes().Select(a => a.Value)
            .Concat(manifest.Descendants().Where(e => !e.HasElements).Select(e => e.Value))
            .Where(v => v.StartsWith(@"Assets\", StringComparison.Ordinal)).ToList();

        Assert.Equal(3, logos.Count);
        Assert.All(logos, l => Assert.True(File.Exists(Build("assets", "icon", "store", l[@"Assets\".Length..])), l));
    }
}

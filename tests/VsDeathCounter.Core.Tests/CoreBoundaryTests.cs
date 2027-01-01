using System;
using System.Linq;
using System.Reflection;
using VsDeathCounter.Core.Config;
using Xunit;

namespace VsDeathCounter.Core.Tests;

public class CoreBoundaryTests
{
    // Core must build and test without the game (CI has no game DLLs), so it may not reference any of them.
    // The same names that build/Package.targets keeps out of the mod zip.
    private static readonly string[] GameAssemblyNames =
    [
        "VintagestoryAPI",
        "VintagestoryLib",
        "VSEssentials",
        "VSSurvivalMod",
        "VSCreativeMod",
        "Newtonsoft.Json",
        "0Harmony",
        "protobuf-net",
    ];

    [Fact]
    public void Core_references_no_game_assembly()
    {
        Assembly core = typeof(DeathCounterConfig).Assembly;

        string[] gameReferences = core.GetReferencedAssemblies()
            .Select(reference => reference.Name ?? string.Empty)
            .Where(name => GameAssemblyNames.Contains(name, StringComparer.Ordinal))
            .ToArray();

        Assert.Empty(gameReferences);
    }
}

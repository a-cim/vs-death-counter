using System;
using VsDeathCounter.Core.Config;
using Xunit;

namespace VsDeathCounter.Core.Tests;

public class StartupLineTests
{
    [Fact]
    public void An_enabled_mod_says_the_death_suffix_is_on()
    {
        var result = new ConfigLoadResult(new DeathCounterConfig(), ConfigSource.FromFile, null);

        Assert.Equal("VS Death Counter 0.1.0 loaded. Death suffix: on.", StartupLine.For("0.1.0", result, patchAttached: true));
    }

    [Fact]
    public void A_disabled_mod_says_where_to_turn_it_back_on()
    {
        var result = new ConfigLoadResult(new DeathCounterConfig { Enabled = false }, ConfigSource.FromFile, null);

        Assert.Equal(
            "VS Death Counter 0.1.0 loaded. Death suffix: off (Enabled is false in ModConfig/vsdeathcounter.json).",
            StartupLine.For("0.1.0", result, patchAttached: false));
    }

    [Fact]
    public void An_enabled_mod_whose_patch_failed_says_the_suffix_is_off_and_why()
    {
        var result = new ConfigLoadResult(new DeathCounterConfig(), ConfigSource.FromFile, null);

        Assert.Equal(
            "VS Death Counter 0.1.0 loaded. Death suffix: off (it could not be added to the death message, see the warning above).",
            StartupLine.For("0.1.0", result, patchAttached: false));
    }

    [Fact]
    public void A_newly_created_config_file_is_mentioned_in_the_same_line()
    {
        var result = new ConfigLoadResult(new DeathCounterConfig(), ConfigSource.CreatedFile, null);

        string line = StartupLine.For("0.1.0", result, patchAttached: true);

        Assert.StartsWith("VS Death Counter 0.1.0 loaded. Death suffix: on.", line, StringComparison.Ordinal);
        Assert.EndsWith("Created ModConfig/vsdeathcounter.json with the default settings.", line, StringComparison.Ordinal);
        Assert.DoesNotContain("\n", line, StringComparison.Ordinal);
    }

    [Fact]
    public void Defaults_after_a_problem_are_called_out()
    {
        var result = new ConfigLoadResult(new DeathCounterConfig(), ConfigSource.Defaults, "could not read");

        Assert.EndsWith(
            "Using the default settings (see the warning above).",
            StartupLine.For("0.1.0", result, patchAttached: true),
            StringComparison.Ordinal);
    }
}

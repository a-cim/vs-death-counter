using System;
using System.Collections.Generic;
using VsDeathCounter.Core.Config;
using Xunit;

namespace VsDeathCounter.Core.Tests;

public class ConfigLoaderTests
{
    private readonly List<DeathCounterConfig> _written = [];

    private ConfigLoadResult Load(Func<DeathCounterConfig?> read) =>
        ConfigLoader.LoadOrCreate(read, config => _written.Add(config));

    [Fact]
    public void A_missing_file_is_created_with_the_defaults()
    {
        ConfigLoadResult result = Load(() => null);

        Assert.True(result.Config.Enabled);
        Assert.Equal(ConfigSource.CreatedFile, result.Source);
        Assert.Null(result.Problem);
        DeathCounterConfig written = Assert.Single(_written);
        Assert.True(written.Enabled);
    }

    [Fact]
    public void An_existing_file_is_used_and_not_rewritten()
    {
        ConfigLoadResult result = Load(() => new DeathCounterConfig { Enabled = false });

        Assert.False(result.Config.Enabled);
        Assert.Equal(ConfigSource.FromFile, result.Source);
        Assert.Null(result.Problem);
        Assert.Empty(_written);
    }

    [Fact]
    public void An_unreadable_file_gives_the_defaults_and_one_problem_and_is_left_untouched()
    {
        ConfigLoadResult result = Load(() => throw new FormatException("Unexpected character at line 2."));

        Assert.True(result.Config.Enabled);
        Assert.Equal(ConfigSource.Defaults, result.Source);
        Assert.NotNull(result.Problem);
        Assert.Contains(DeathCounterConfig.DisplayPath, result.Problem, StringComparison.Ordinal);
        Assert.Contains("Unexpected character at line 2.", result.Problem, StringComparison.Ordinal);
        Assert.DoesNotContain("\n", result.Problem, StringComparison.Ordinal);
        Assert.Empty(_written);
    }

    [Fact]
    public void A_file_that_cannot_be_created_gives_the_defaults_and_one_problem()
    {
        ConfigLoadResult result = ConfigLoader.LoadOrCreate(
            () => null,
            _ => throw new UnauthorizedAccessException("Access denied."));

        Assert.True(result.Config.Enabled);
        Assert.Equal(ConfigSource.Defaults, result.Source);
        Assert.NotNull(result.Problem);
        Assert.Contains(DeathCounterConfig.DisplayPath, result.Problem, StringComparison.Ordinal);
        Assert.Contains("Access denied.", result.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void The_config_file_is_named_after_the_mod_id()
    {
        // ADR 0003: the mod ID names the config file.
        Assert.Equal("vsdeathcounter.json", DeathCounterConfig.FileName);
        Assert.Equal("ModConfig/vsdeathcounter.json", DeathCounterConfig.DisplayPath);
    }
}

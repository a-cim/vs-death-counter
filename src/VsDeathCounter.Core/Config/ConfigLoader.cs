using System;

namespace VsDeathCounter.Core.Config;

/// <summary>Where the settings in a <see cref="ConfigLoadResult"/> came from.</summary>
public enum ConfigSource
{
    /// <summary>Read from the existing config file.</summary>
    FromFile,

    /// <summary>There was no file, so one was written with the defaults.</summary>
    CreatedFile,

    /// <summary>The file couldn't be read or created, so the defaults are used for this run only.</summary>
    Defaults,
}

/// <summary>The settings to use, where they came from, and the warning to log if something went wrong.</summary>
/// <param name="Problem">One log line for the server owner, or <c>null</c> if nothing went wrong.</param>
public sealed record ConfigLoadResult(DeathCounterConfig Config, ConfigSource Source, string? Problem);

/// <summary>
/// Loads the config, or writes one with the defaults if there's no file yet. A file that can't be read is left
/// untouched, so the owner can fix it, and the mod carries on with the defaults. Nothing here throws.
/// An empty file (or one holding just <c>null</c>) reads as "no file", so it is replaced with the defaults.
/// </summary>
public static class ConfigLoader
{
    /// <param name="read">Reads the file: the config, or <c>null</c> if there is no file. May throw.</param>
    /// <param name="write">Writes the file. May throw.</param>
    public static ConfigLoadResult LoadOrCreate(Func<DeathCounterConfig?> read, Action<DeathCounterConfig> write)
    {
        DeathCounterConfig? config;
        try
        {
            config = read();
        }
        catch (Exception e)
        {
            // Message only: the stack trace says nothing useful to a server owner.
            return new ConfigLoadResult(
                new DeathCounterConfig(),
                ConfigSource.Defaults,
                $"VS Death Counter could not read {DeathCounterConfig.DisplayPath}, so it is using the default settings. Fix the file (or delete it to get a fresh one) and restart. Cause: {OneLine(e.Message)}");
        }

        if (config is not null)
        {
            return new ConfigLoadResult(config, ConfigSource.FromFile, null);
        }

        var defaults = new DeathCounterConfig();
        try
        {
            write(defaults);
        }
        catch (Exception e)
        {
            return new ConfigLoadResult(
                defaults,
                ConfigSource.Defaults,
                $"VS Death Counter could not create {DeathCounterConfig.DisplayPath}, so it is using the default settings for this run. Cause: {OneLine(e.Message)}");
        }

        return new ConfigLoadResult(defaults, ConfigSource.CreatedFile, null);
    }

    // Json.NET messages can span lines; the warning must stay one log line.
    private static string OneLine(string text) => text.ReplaceLineEndings(" ");
}

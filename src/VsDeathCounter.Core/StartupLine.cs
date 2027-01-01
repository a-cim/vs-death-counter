using VsDeathCounter.Core.Config;

namespace VsDeathCounter.Core;

/// <summary>The one line the mod logs when it loads: its version, whether the death suffix is on, and why.</summary>
public static class StartupLine
{
    /// <param name="patchAttached">Whether the death message patch is in place. Always false when the mod is disabled.</param>
    public static string For(string modVersion, ConfigLoadResult result, bool patchAttached)
    {
        string state = (result.Config.Enabled, patchAttached) switch
        {
            (false, _) => $"Death suffix: off ({nameof(DeathCounterConfig.Enabled)} is false in {DeathCounterConfig.DisplayPath}).",
            (true, false) => "Death suffix: off (it could not be added to the death message, see the warning above).",
            (true, true) => "Death suffix: on.",
        };

        string source = result.Source switch
        {
            ConfigSource.CreatedFile => $" Created {DeathCounterConfig.DisplayPath} with the default settings.",
            ConfigSource.Defaults => " Using the default settings (see the warning above).",
            _ => "",
        };

        return $"VS Death Counter {modVersion} loaded. {state}{source}";
    }
}

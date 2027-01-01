using VsDeathCounter.Core.Config;

namespace VsDeathCounter.Core;

/// <summary>The one line the mod logs when it loads: its version, whether the death suffix is on, and why.</summary>
public static class StartupLine
{
    public static string For(string modVersion, ConfigLoadResult result)
    {
        string state = result.Config.Enabled
            ? "Death suffix: on."
            : $"Death suffix: off ({nameof(DeathCounterConfig.Enabled)} is false in {DeathCounterConfig.DisplayPath}).";

        string source = result.Source switch
        {
            ConfigSource.CreatedFile => $" Created {DeathCounterConfig.DisplayPath} with the default settings.",
            ConfigSource.Defaults => " Using the default settings (see the warning above).",
            _ => "",
        };

        return $"VS Death Counter {modVersion} loaded. {state}{source}";
    }
}

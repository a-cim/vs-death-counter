namespace VsDeathCounter.Core.Config;

/// <summary>
/// The contents of <c>ModConfig/vsdeathcounter.json</c> (design decision 8). The game reads and writes this class with
/// Newtonsoft.Json, so every setting is a public property with a default. A setting missing from the file keeps its
/// default.
/// </summary>
public sealed class DeathCounterConfig
{
    /// <summary>File name passed to the game's mod config API; it lives in the ModConfig folder (ADR 0003).</summary>
    public const string FileName = "vsdeathcounter.json";

    /// <summary>How the file is named in log lines, so server owners know where to look.</summary>
    public const string DisplayPath = "ModConfig/" + FileName;

    /// <summary>Whether the death suffix is added to death messages.</summary>
    public bool Enabled { get; set; } = true;
}

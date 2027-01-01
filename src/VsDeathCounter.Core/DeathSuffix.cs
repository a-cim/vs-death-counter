namespace VsDeathCounter.Core;

/// <summary>
/// The death suffix: the text appended to a death message to state the death number, e.g.
/// "Player Kazimiera got pancaked. This is death number 4." (design decision 6).
/// </summary>
public static class DeathSuffix
{
    /// <summary>
    /// The lang key holding the suffix text, with <c>{0}</c> for the death number. It lives in the mod's domain
    /// (ADR 0003), so server owners can override it with their own lang file.
    /// </summary>
    public const string LangKey = "vsdeathcounter:death-suffix";

    /// <summary>
    /// Appends <paramref name="suffix"/> to <paramref name="deathMessage"/>, after a full stop if the death message
    /// doesn't already end in <c>.</c>, <c>!</c> or <c>?</c>. An empty death message is returned unchanged.
    /// </summary>
    public static string Append(string deathMessage, string suffix)
    {
        string trimmed = deathMessage.TrimEnd();
        if (trimmed.Length == 0)
        {
            return deathMessage;
        }

        char last = trimmed[^1];
        string separator = last is '.' or '!' or '?' ? " " : ". ";
        return trimmed + separator + suffix;
    }
}

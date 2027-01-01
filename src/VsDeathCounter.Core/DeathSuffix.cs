using System;
using System.Globalization;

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

    /// <summary>The English text, used when the lang entry is missing or unusable. Matches <c>lang/en.json</c>.</summary>
    public const string DefaultTemplate = "This is death number {0}.";

    /// <summary>
    /// Checks the suffix text read from the lang files. <paramref name="langValue"/> is what the game's lang lookup
    /// returned, which is the key itself when no language has an entry. An unusable value gives the built-in English
    /// text and a one-line problem for the log.
    /// </summary>
    public static SuffixTemplate ResolveTemplate(string langValue)
    {
        if (string.IsNullOrWhiteSpace(langValue) || string.Equals(langValue, LangKey, StringComparison.Ordinal))
        {
            return new SuffixTemplate(
                DefaultTemplate,
                $"VS Death Counter found no text for the lang key {LangKey}, so it is using the built-in English suffix.");
        }

        try
        {
            _ = string.Format(CultureInfo.InvariantCulture, langValue, 1);
        }
        catch (FormatException)
        {
            return new SuffixTemplate(
                DefaultTemplate,
                $"VS Death Counter can't use the text for {LangKey} (\"{langValue}\"): only {{0}}, for the death number, is allowed. Using the built-in English suffix.");
        }

        return new SuffixTemplate(langValue, null);
    }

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

/// <summary>The checked suffix text, and the warning to log if the lang entry couldn't be used.</summary>
/// <param name="Problem">One log line for the server owner, or <c>null</c> if the lang entry was used.</param>
public sealed record SuffixTemplate(string Text, string? Problem)
{
    /// <summary>The suffix for one death, e.g. "This is death number 4."</summary>
    public string Format(int deathNumber) => string.Format(CultureInfo.InvariantCulture, Text, deathNumber);
}

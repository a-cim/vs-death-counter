using System;
using System.IO;
using System.Text.Json;
using Xunit;

namespace VsDeathCounter.Core.Tests;

public class DeathSuffixTests
{
    private const string Suffix = "This is death number 4.";

    [Theory]
    [InlineData("Player Kazimiera got pancaked.", "Player Kazimiera got pancaked. This is death number 4.")]
    [InlineData("Player Kazimiera exploded!", "Player Kazimiera exploded! This is death number 4.")]
    [InlineData("Did Player Kazimiera really fall?", "Did Player Kazimiera really fall? This is death number 4.")]
    public void A_death_message_with_closing_punctuation_gets_only_a_space(string deathMessage, string expected)
    {
        Assert.Equal(expected, DeathSuffix.Append(deathMessage, Suffix));
    }

    [Fact]
    public void A_death_message_without_closing_punctuation_gets_a_full_stop_first()
    {
        Assert.Equal(
            "Player Kazimiera died. This is death number 4.",
            DeathSuffix.Append("Player Kazimiera died", Suffix));
    }

    [Fact]
    public void Trailing_whitespace_is_dropped_before_the_suffix()
    {
        Assert.Equal(
            "Player Kazimiera got pancaked. This is death number 4.",
            DeathSuffix.Append("Player Kazimiera got pancaked.  ", Suffix));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void An_empty_death_message_is_left_alone(string deathMessage)
    {
        // With nothing to append to, a lone "This is death number 4." would read as a broken message.
        Assert.Equal(deathMessage, DeathSuffix.Append(deathMessage, Suffix));
    }

    [Fact]
    public void The_template_from_the_lang_file_is_used_when_it_is_usable()
    {
        SuffixTemplate template = DeathSuffix.ResolveTemplate("C'est la mort numéro {0}.");

        Assert.Null(template.Problem);
        Assert.Equal("C'est la mort numéro 7.", template.Format(7));
    }

    [Fact]
    public void A_missing_lang_entry_falls_back_to_the_built_in_english_with_a_problem()
    {
        // Lang.GetUnformatted returns the key itself when no language has an entry for it.
        SuffixTemplate template = DeathSuffix.ResolveTemplate(DeathSuffix.LangKey);

        Assert.Equal("This is death number 3.", template.Format(3));
        Assert.NotNull(template.Problem);
        Assert.Contains(DeathSuffix.LangKey, template.Problem, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void An_empty_lang_entry_falls_back_to_the_built_in_english_with_a_problem(string langValue)
    {
        SuffixTemplate template = DeathSuffix.ResolveTemplate(langValue);

        Assert.Equal("This is death number 3.", template.Format(3));
        Assert.NotNull(template.Problem);
    }

    [Theory]
    [InlineData("Death number {1}.")]
    [InlineData("Death number {0.")]
    public void A_template_that_cannot_be_formatted_falls_back_with_a_problem(string langValue)
    {
        SuffixTemplate template = DeathSuffix.ResolveTemplate(langValue);

        Assert.Equal("This is death number 3.", template.Format(3));
        Assert.NotNull(template.Problem);
        Assert.Contains(langValue, template.Problem, StringComparison.Ordinal);
    }

    [Fact]
    public void A_template_without_the_placeholder_is_allowed()
    {
        // A server owner may want a suffix without the number; that's their call.
        SuffixTemplate template = DeathSuffix.ResolveTemplate("Oops.");

        Assert.Null(template.Problem);
        Assert.Equal("Oops.", template.Format(3));
    }

    [Fact]
    public void The_built_in_english_matches_the_english_lang_file()
    {
        string enJson = Path.Combine(RepoRoot(), "src", "VsDeathCounter", "assets", "vsdeathcounter", "lang", "en.json");

        using JsonDocument lang = JsonDocument.Parse(File.ReadAllText(enJson));
        string keyInFile = DeathSuffix.LangKey[(DeathSuffix.LangKey.IndexOf(':', StringComparison.Ordinal) + 1)..];

        Assert.Equal(DeathSuffix.DefaultTemplate, lang.RootElement.GetProperty(keyInFile).GetString());
    }

    [Fact]
    public void The_lang_key_is_in_the_mod_domain()
    {
        // ADR 0003: every lang key is prefixed with the mod ID.
        Assert.Equal("vsdeathcounter:death-suffix", DeathSuffix.LangKey);
    }

    [Fact]
    public void The_built_in_english_has_the_death_number_placeholder()
    {
        Assert.Equal("This is death number {0}.", DeathSuffix.DefaultTemplate);
    }

    private static string RepoRoot()
    {
        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "VsDeathCounter.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("Could not find the repo root (the folder with VsDeathCounter.slnx).");
    }
}

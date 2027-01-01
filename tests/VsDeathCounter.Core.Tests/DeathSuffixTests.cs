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
    public void The_lang_key_is_in_the_mod_domain()
    {
        // ADR 0003: every lang key is prefixed with the mod ID.
        Assert.Equal("vsdeathcounter:death-suffix", DeathSuffix.LangKey);
    }

    [Fact]
    public void The_english_lang_file_has_the_suffix_with_the_death_number_placeholder()
    {
        string enJson = Path.Combine(RepoRoot(), "src", "VsDeathCounter", "assets", "vsdeathcounter", "lang", "en.json");

        using JsonDocument lang = JsonDocument.Parse(File.ReadAllText(enJson));
        string keyInFile = DeathSuffix.LangKey["vsdeathcounter:".Length..];

        Assert.Equal("This is death number {0}.", lang.RootElement.GetProperty(keyInFile).GetString());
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

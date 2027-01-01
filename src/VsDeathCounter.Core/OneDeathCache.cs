using System;
using System.Collections.Generic;

namespace VsDeathCounter.Core;

/// <summary>
/// Remembers the finished death message (death suffix included) for each player's latest death, keyed on player and
/// death number (ADR 0001). The game picks a random death message variant on every call, and a relay such as
/// grug-bot calls it once more for its own copy, so without this General and Discord can word the same death
/// differently. Holds at most one sentence per player.
/// </summary>
public sealed class OneDeathCache
{
    private readonly object _lock = new();
    private readonly Dictionary<string, (int DeathNumber, string Sentence)> _latestByPlayer = new(StringComparer.Ordinal);

    /// <summary>How many players have a remembered sentence.</summary>
    public int Count
    {
        get
        {
            lock (_lock)
            {
                return _latestByPlayer.Count;
            }
        }
    }

    /// <summary>
    /// Returns the sentence remembered for this player's death number, or builds it, remembers it and returns it.
    /// A higher (or any other) death number replaces the player's previous entry.
    /// </summary>
    public string GetOrAdd(string playerUid, int deathNumber, Func<string> buildSentence)
    {
        lock (_lock)
        {
            if (_latestByPlayer.TryGetValue(playerUid, out (int DeathNumber, string Sentence) latest)
                && latest.DeathNumber == deathNumber)
            {
                return latest.Sentence;
            }

            string sentence = buildSentence();
            _latestByPlayer[playerUid] = (deathNumber, sentence);
            return sentence;
        }
    }
}

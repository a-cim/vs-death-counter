using Xunit;

namespace VsDeathCounter.Core.Tests;

public class OneDeathCacheTests
{
    private readonly OneDeathCache _cache = new();
    private int _builds;

    private string Build(string sentence)
    {
        _builds++;
        return sentence;
    }

    [Fact]
    public void The_first_call_for_a_death_builds_and_keeps_the_sentence()
    {
        string sentence = _cache.GetOrAdd("player-a", 4, () => Build("fell to their death. 4"));

        Assert.Equal("fell to their death. 4", sentence);
        Assert.Equal(1, _builds);
    }

    [Fact]
    public void A_second_call_for_the_same_death_gets_the_first_sentence_without_building()
    {
        // grug-bot's call comes first and rolls one random variant; the game's call must reuse it.
        _cache.GetOrAdd("player-a", 4, () => Build("fell to their death. 4"));

        string second = _cache.GetOrAdd("player-a", 4, () => Build("got pancaked. 4"));

        Assert.Equal("fell to their death. 4", second);
        Assert.Equal(1, _builds);
    }

    [Fact]
    public void A_new_death_of_the_same_player_builds_a_new_sentence_and_replaces_the_old_one()
    {
        _cache.GetOrAdd("player-a", 4, () => Build("fell to their death. 4"));

        string next = _cache.GetOrAdd("player-a", 5, () => Build("got pancaked. 5"));
        string again = _cache.GetOrAdd("player-a", 5, () => Build("should not be built"));

        Assert.Equal("got pancaked. 5", next);
        Assert.Equal("got pancaked. 5", again);
        Assert.Equal(2, _builds);
        Assert.Equal(1, _cache.Count);
    }

    [Fact]
    public void Two_players_dying_with_the_same_death_number_each_get_their_own_sentence()
    {
        string a = _cache.GetOrAdd("player-a", 3, () => Build("A drowned. 3"));
        string b = _cache.GetOrAdd("player-b", 3, () => Build("B starved. 3"));

        Assert.Equal("A drowned. 3", a);
        Assert.Equal("B starved. 3", b);
        Assert.Equal("A drowned. 3", _cache.GetOrAdd("player-a", 3, () => Build("x")));
        Assert.Equal("B starved. 3", _cache.GetOrAdd("player-b", 3, () => Build("x")));
        Assert.Equal(2, _cache.Count);
    }

    [Fact]
    public void Player_ids_are_compared_exactly()
    {
        _cache.GetOrAdd("abc", 1, () => Build("first"));

        string other = _cache.GetOrAdd("ABC", 1, () => Build("second"));

        Assert.Equal("second", other);
    }
}

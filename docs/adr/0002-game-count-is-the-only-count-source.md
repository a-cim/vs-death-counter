# The game count is the only source of the death number

The death number comes from the game's own per-world death total (`IWorldPlayerData.Deaths`, read through `player.WorldData.Deaths`), not from the thebasics mod's `/playerstats` count. The game count is public API, saved with the world, never reset, covers every death since the player first joined, and is already updated before any mod's `PlayerDeath` handler runs.

The thebasics count was rejected even as an opt-in. It can be reset with `/clearstats` and misses deaths from while its stat was off. When it's on, we can't reliably detect it from outside. It is also updated in thebasics' own `PlayerDeath` handler, so a relay that builds its copy earlier (grug-bot) would get a number one too low.

## Consequences

- On servers running thebasics, the death number can differ from `/playerstats`. Matching it could be a separate feature later.
- The mod only reads the game count, never writes it. The game also uses this count for the "player lives" world setting, so changing it would change how many lives players have left. This is why there's no reset command.

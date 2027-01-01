# Add the death suffix with a Harmony postfix on GetDeathMessage, with a one-death cache

The death suffix has to appear in game chat and in anything that relays the death message, such as grug-bot's Discord bridge, without changes to those mods. We patch the private `ServerSystemEntitySimulation.GetDeathMessage` with a Harmony postfix that appends the suffix to its result. The vanilla broadcast, the audit log line and any mod that calls the method itself all get the full sentence.

Because the method picks a random variant on every call and grug-bot calls it too, for Discord (from its `PlayerDeath` handler, so before the game's own call), the postfix caches the finished sentence per player plus death number. Every call for the same death returns the same sentence. If the patch cannot attach after a game update, the mod logs one warning and does nothing.

## Considered Options

- **Turn on `disableDeathMessages` and broadcast our own message.** Rejected: it changes the world config on the owner's behalf, means copying the game's chat routing (chat groups, the 50-player rule for General), and removes the sentence from every other mod that reads it.
- **Post a second chat line one tick later.** Rejected: two lines per death, and relays only pick it up if they forward that kind of message.

## Consequences

- With `disableDeathMessages` on, the game never calls the method, so the mod does nothing.
- The patch targets a private method, so each game update needs a check that it still attaches.

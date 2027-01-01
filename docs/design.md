# vs-death-counter: design decisions

Settled in a grilling session, 2026-11-22 to 2026-12-15. Terms are defined in `CONTEXT.md`; the hard-to-reverse choices have ADRs in `docs/adr/`. Supersedes the open questions in the original handoff.

## Decisions

1. **Mechanism:** a Harmony postfix on `ServerSystemEntitySimulation.GetDeathMessage` appends the death suffix (ADR 0001).
2. **One-death cache:** the postfix stores the finished sentence per player plus death number, so every call for the same death returns the same sentence, whichever comes first. grug-bot's call for its Discord copy comes before the game's own (ADR 0001).
3. **Count source:** the game count only, `player.WorldData.Deaths`. Read only, never written. No thebasics support in v1 (ADR 0002).
4. **Side:** server-only for now. This is a preference, not a rule: a later feature may add a client part if it needs one.
5. **Language:** the server language (`ServerLanguage` in `serverconfig.json`). v1 ships `en.json` only. `Lang.Get` already falls back to English when the server language has no entry for the key, so a server in another language shows the English suffix, not the raw key. The mod reads the text once at server start, because in singleplayer the client reloads the lang tables without server-only mods' entries. *(Corrected 2027-01-01: this said the game doesn't fall back by itself.)* **Follow-up ticket: ship more languages once the English version is tested and working.**
6. **Wording:** `<death message> This is death number {0}.` Add a full stop first if the death message doesn't already end in `.`, `!` or `?`. The suffix lives in a lang key under the `vsdeathcounter` domain.
7. **When it shows:** on every death, including the first death and PvP deaths.
8. **Config:** `ModConfig/vsdeathcounter.json` with `Enabled` (default `true`). It's minimal on purpose; the file exists so future settings (for example, when the suffix appears) have a home.
9. **Commands:** none in v1. Never a reset for the game count, because the game also uses it for player lives (ADR 0002).
10. **Vanilla death messages off:** with `disableDeathMessages` on, the game never builds the sentence, so the mod does nothing. The README says so.
11. **Failure handling:** if the patch can't attach, log one warning and do nothing. Never throw into the game's death handling.
12. **Game versions:** 1.22.x only, tested on 1.22.7.
13. **Mod ID:** `vsdeathcounter` (ADR 0003). The display name is "VS Death Counter" for now; it's only a label and can change.

## Verified facts this design relies on (1.22.7 decompile)

- Per death, `SendPlayerEntityDeaths` adds 1 to `client.WorldData.Deaths`, raises `PlayerDeath`, sends the death packet, calls `GetDeathMessage` (only when `disableDeathMessages` is off), broadcasts the result, then writes the audit line.
- `GetDeathMessage` has one call site and runs once per death in vanilla. grug-bot calls it again from its `PlayerDeath` handler, so grug-bot's call comes **first**.
- The death message uses `Lang.Get`, so it's in the server language. Language details: `research/death-message-language.md`.
- `IWorldPlayerData.Deaths` is public, read-only, saved with the world (`ProtoMember(17)`), and never reset in vanilla code.

## To check against `VintagestoryAPI.xml` while building

- `IWorldPlayerData.Deaths`, `Lang.GetUnformatted`.
- `GetDeathMessage`'s parameter `ConnectedClient` is internal to VintagestoryLib, so the postfix reaches the player by reflection or a typed `object`.

## Pinned for later (not v1)

### Death log ("fun to have")

Idea from SiiMeR's Player Death Counter: record each death with its cause. Starts only after the baseline mod is tested and working. Needs its own grilling round before any ticket.

Owner's constraints:
- **Not** in the game's player data (other things read it, and many deaths would bloat it).
- Simple and fast to write.
- Stored somewhere an analytics tool could read later.

Starting idea, to be challenged then (nothing here is verified against the API yet):
- An append-only **JSON Lines** file (one death per line) in the mod's own data folder, per world, not in the save file. It's readable by DuckDB, pandas or a spreadsheet import without parsing game formats.
- Possible fields: time, player UID and name, death number, raw cause (damage source, damage type, cause entity code, killer player if PvP), the death message as sent, maybe position.
- Store the **raw cause codes**, not just the death message. The message is localized and often a random variant, so it's a poor key for analysis.
- Open points: file rotation (per month?), whether writes happen off the main thread, privacy of storing positions and player names, and whether to back-fill from the audit log (`Death message:` lines).

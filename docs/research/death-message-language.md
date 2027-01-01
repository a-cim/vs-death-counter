# Which language the death message is in

Checked 2026-12-01 against community decompiles of VintagestoryLib (`ServerSystemEntitySimulation.GetDeathMessage`).

| Version | Call used | Language of the death message |
|---|---|---|
| 1.20.7 | `Lang.GetL(client.Player.LanguageCode, ...)` | The **dying player's** language, sent as one string to everyone |
| 1.22.6, 1.22.7 | `Lang.Get(...)` | The **server's** language, sent as one string to everyone |

- Neither version translates per viewer. The client gets plain text in a `ChatLine` packet.
- The change happened somewhere between 1.20.7 and 1.22.6. No 1.21.x decompile was checked, and no changelog entry was found.
- 1.16 wasn't checked. The owner remembers the 1.20.7 behavior from around 1.16, which fits.
- 1.20.7 also had a bug: with no damage source, the "Player {0} died." result was thrown away (missing `return`), so the code went on to dereference the null source. 1.22.x returns it correctly.
- In 1.20.7 the death message used the player's language, but the creature name inside it (`prefixandcreature-*`) used the server's language, so mixed-language sentences were possible.
- The server knows each player's language (`IPlayer.LanguageCode`, `Lang.GetL`); 1.22's own commands reply that way.

## How the server's language is chosen (1.22.7)

Checked 2026-12-15.

- `ServerSystemModHandler` calls `Lang.Load(..., server.Config.ServerLanguage)`. `ServerLanguage` is the `serverconfig.json` setting, default `"en"`. It can also be set with the server's language launch argument or from the in-game server dashboard.
- If that language isn't in `languages.json`, the game logs an error and uses English.

## What happens when a mod has no translation for the server's language (1.22.7)

Checked 2026-12-15, **corrected 2027-01-01**.

- Each language's `TranslationService` only loads files named `<code>.json`, and its own `Get(key)` returns the key itself when the key is missing. The 2026-12-15 note stopped there and wrongly concluded that a mod without a translation shows its raw key.
- But the static `Lang.Get(key)`, which the death message and mods use, first checks the current language and, **if it has no entry, reads the key from `AvailableLanguages[DefaultLocale]`** (`DefaultLocale` is `"en"`). `Lang.GetIfExists` and `Lang.GetL` fall back the same way.
- The English service is built in `Lang.Load` with the server's asset manager, so it lazily loads every origin's `lang/en.json`, mods included.
- So a mod that ships only `en.json`, on a server set to `de`, shows the **English** text, not the raw key. No fallback code is needed in the mod.
- **Singleplayer catch (found in testing, 2027-01-01):** `Lang` is static, and in singleplayer the client and the server share one process. When the client joins, it calls `Lang.Load` with **its own** asset manager (`Client/NoObf/SystemModHandler.cs`), which rebuilds every language table. A server-only mod is never loaded on the client, so its lang entries disappear, and a later `Lang.Get` returns the raw key. A dedicated server isn't affected. The fix is to read server-only mod text once at server start (`StartServerSide` runs before any client joins) and keep it.

Sources:
- 1.22.6/1.22.7: https://github.com/caffeineLover/vintage-story-reference, `versions/1.22.7/API/VintagestoryLib_decompiled_1.22.7/Vintagestory/Server/ServerSystemEntitySimulation.cs`, `.../Server/ServerSystemModHandler.cs`, `.../Server/ServerConfig.cs`, and `versions/1.22.7/API/VintagestoryAPI_decompiled_1.22.7/Vintagestory/API/Config/Lang.cs` and `TranslationService.cs`
- 1.20.7: https://github.com/Primer81/vintage-story-mods, `references/1.20.7/DecompiledSource/VintagestoryLib/Vintagestory/Server/ServerSystemEntitySimulation.cs`

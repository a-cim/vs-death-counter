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

Checked 2026-12-15 in `VintagestoryAPI` `TranslationService`.

- A language only loads files named `<code>.json`. It does **not** fill gaps from `en.json`.
- `Lang.Get(key)` with a missing key returns **the key itself**. A mod that ships only `en.json`, on a server set to `de`, shows its raw key in chat.
- `Lang.GetIfExists(key)` returns `null` for a missing key, and `Lang.GetL("en", key)` reads English directly. Together they allow a "server language, else English" fallback.

Sources:
- 1.22.6/1.22.7: https://github.com/caffeineLover/vintage-story-reference, `versions/1.22.7/API/VintagestoryLib_decompiled_1.22.7/Vintagestory/Server/ServerSystemEntitySimulation.cs`, `.../Server/ServerSystemModHandler.cs`, `.../Server/ServerConfig.cs`, and `versions/1.22.7/API/VintagestoryAPI_decompiled_1.22.7/Vintagestory/API/Config/Lang.cs` and `TranslationService.cs`
- 1.20.7: https://github.com/Primer81/vintage-story-mods, `references/1.20.7/DecompiledSource/VintagestoryLib/Vintagestory/Server/ServerSystemEntitySimulation.cs`

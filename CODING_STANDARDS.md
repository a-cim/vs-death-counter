# Coding standards

Rules for vs-death-counter code. Each one comes from a decision already made; the reference says where. Formatting (LF, 4 spaces, file-scoped namespaces) and the string-comparison warnings are in `.editorconfig`. Terms are defined in `CONTEXT.md`.

## Boundaries

- **`VsDeathCounter.Core` references no Vintage Story assemblies.** The death suffix wording, the full-stop rule, the one-death cache and config defaults live there, with unit tests, so CI can check them. A test enforces this. *(repo setup, #1)*
- **Harmony is used for one patch only: the postfix on `GetDeathMessage`.** Anything else reads public game state instead. *(ADR 0001)*
- **The game count is only ever read, never written.** The game also uses it for limited player lives. *(ADR 0002)*
- **No code from thebasics, and no reference to it.** *(ADR 0002)*

## Safety

- **Never let an exception escape into the game's death handling.** Catch inside the patch, fall back to the unchanged death message, and log. *(design decision 11)*
- **Log a repeated failure at most once per run.** A broken patch must not flood the server log on every death. *(design decision 11)*
- **Log through a `"{0}"` format argument**, e.g. `Mod.Logger.Warning("{0}", text)`, never `Warning(text)`. The game's logger runs even its one-string overloads through `string.Format`, so a `{` or `}` in the text (an exception message, a player name) throws inside the logger and the line is lost. *(PR #8 review)*
- **Check every game API call against `VintagestoryAPI.xml`** (or the public `anegostudios/vsapi` source) before using it. Agent sessions can't compile the mod. *(`AGENTS.md`, Building and testing)*

## Language

- **Death suffix text comes from lang keys in the `vsdeathcounter` domain, read once at server start with `Lang.GetUnformatted`.** That gives the server language, or English when the server language has no translation. Never look the text up later: in singleplayer the client reloads the shared lang tables without this server-only mod's entries. *(design decision 5, `docs/research/death-message-language.md`)*
- **String comparisons are ordinal**, or name their culture. *(`.editorconfig`, CA1309/CA1310)*

## Build traps

- **Write `System.Func`, not `Func`, in files that import `Vintagestory.API.Common`.** That namespace declares its own `Func<T1, TResult>`, and the unqualified name fails with CS0104. *(found while building grug-bot against VS 1.22.7)*

## Packaging

- **Vintage Story DLLs are referenced with `Private=false` and never end up in the mod zip.** That includes `VintagestoryAPI.dll`, `Newtonsoft.Json.dll`, `0Harmony.dll` and `protobuf-net.dll`. The packaging step fails the build if one slips in. *(`build/Package.targets`)*
- **`modinfo.json` is the single source of the mod version.** The assembly version and the zip name follow it.

## Naming

- **Code names follow `CONTEXT.md`.** For example `DeathSuffix`, `DeathNumber` and `GameCount`, not "death text" or "deaths".

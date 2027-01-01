# vs-death-counter

A server-side **Vintage Story** mod that adds the player's death number to the death message, e.g. *Player Kazimiera got pancaked. This is death number 4.* It changes the message itself, so the number shows in game chat and in anything that relays the death message, such as a Discord bridge.

> **Status: in development.** Nothing to install yet. The design is in `docs/design.md`, the terms in `CONTEXT.md` and the key decisions in `docs/adr/`.

## Target

- Vintage Story **1.22.x** (.NET 10), server-side only.

## Building

- **Core and tests** (no game needed): `dotnet test tests/VsDeathCounter.Core.Tests`
- **The mod zip:** set the `VINTAGE_STORY` environment variable to your Vintage Story 1.22.x install folder (the one containing `VintagestoryAPI.dll`), then run `dotnet publish src/VsDeathCounter/VsDeathCounter.csproj -c Release`. The zip lands in `dist/`.

## License

MIT, see `LICENSE`.

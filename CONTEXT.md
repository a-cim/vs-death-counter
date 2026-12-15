# vs-death-counter

A server-side Vintage Story mod that adds the dying player's death number to the death message, so it shows in game chat and anywhere else the death message is relayed.

## Language

**Death message**:
The sentence the game builds when a player dies, such as "Player Kazimiera got pancaked." It is chosen from the game's `deathmsg-*` lang variants, often at random, and is written in the server's language.
_Avoid_: death line, death notice, death text

**Death suffix**:
The text this mod appends to a death message to state the death number, such as "This is death number 4."
_Avoid_: death counter text, tail

**Death number**:
The ordinal of the current death for a player: 1 for their first death, 4 for their fourth.
_Avoid_: death count (when talking about a single death)

**Game count**:
The running total of a player's deaths that Vintage Story keeps for each world, from the player's first join. It is never reset, and the game also uses it for limited player lives. This mod's only source for the death number.
_Avoid_: death stat, deaths

**thebasics count**:
The death total kept by the thebasics mod and shown by `/playerstats`. It can be reset and can miss deaths. This mod does not use it.
_Avoid_: player stats count

**Server language**:
The language set by the server's `ServerLanguage` setting. Every death message and death suffix is written in it, whatever language each player uses.
_Avoid_: locale, client language

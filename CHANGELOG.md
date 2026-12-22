# Changelog

## Nucleus Dissonance 0.3.1

- Moved the developer AI skill to `Skills/nucleus-dissonance` so both Package Manager and .unitypackage installs include it.
- Rename overrides of `IsTalkHeld` to `IsPushToTalkHeld` in subclasses of `NucleusPushToTalkTrigger`.
- Requires Nucleus 0.8.0, and follows its renames: `NucleusUnity.CoreManager`, `NetworkRole` and `MemberWriteAction.Reject`.

## Nucleus Dissonance 0.3.0
- `NucleusPushToTalkTrigger`: push to talk with an Input System key, ignored while a uGUI or TextMesh Pro text field has focus. It was the demo's `NucleusDemoPushToTalkTrigger`.
- `NucleusCommsNetwork`: the server drops a client's packets past 200 a second (`MaximumPacketsPerSecond`, 0 for no limit) and any packet over 1024 bytes.
- `NucleusDissonancePlayer`: the server writes the name each client joined the voice session with, where the client used to write it itself. `NucleusDissonancePlayerComponent.MaximumPlayerIdLength` is removed.
- All peers need the same version.

## Nucleus Dissonance 0.2.2
- Nucleus Players Demo: corrected the proximity chat labels. At the demo's range of 6, a voice can carry up to about 24 units.

## Nucleus Dissonance 0.2.1
- Nucleus Players Demo: fixed proximity chat in builds, where the broadcast and receipt triggers had different ranges.
- Demo scenes: the address, port and message fields show their text.
- Demo panel: the dot beside a player lights while they speak, for remote players and your own.

## Nucleus Dissonance 0.2.0
- `NucleusDissonancePlayer.PlayerIdChanged`: raised when the player starts being tracked, moves to a new id, or stops.
- `DissonanceSetup` prefab: a `DissonanceComms` with a `NucleusCommsNetwork`, ready to drop into the scene that starts the session.
- The Quick Start sample is replaced by the Demo sample, in two scenes built from Unity primitives and built-in UI:
  - Nucleus Players Demo: push to talk to everyone on V (through the Input System) or voice activated, proximity chat, voice rooms A and B on the floor, name tags with a speaking icon, and text chat to Global, Room A or Room B.
  - Nucleus Basic Demo: one global room with no player objects.

## Nucleus Dissonance 0.1.0
- First release: Dissonance Voice Chat over Nucleus messages, for Nucleus 0.6.0 or later and Dissonance 9.0.9 or later.
- `NucleusCommsNetwork`: runs Dissonance as Host, Dedicated Server or Client to match the session's roles, and stops it when the session ends.
- `NucleusDissonancePlayer`: replicates each player's Dissonance name and gives Dissonance the player object's position for 3D voice.
- An editor script manages the `NUCLEUS_DISSONANCE` define, so the package compiles to nothing until Dissonance is imported.
- Quick Start sample: host, server or join, move a capsule, and talk in a global room.
- Ships as a UPM package by git URL, and as a `.unitypackage` that installs to `Assets/Dissonance/Integrations/Nucleus`, built by `Tools~/Export-UnityPackage.ps1`.

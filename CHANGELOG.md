# Changelog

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

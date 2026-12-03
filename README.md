# Nucleus Dissonance

A [Dissonance Voice Chat](https://assetstore.unity.com/packages/tools/audio/dissonance-voice-chat-70078) network integration for the Nucleus netcode engine. Voice is sent as Nucleus messages over the session's own transport. Dissonance starts and stops with the session, as host, dedicated server or client, and can play each voice from its player object for 3D audio.

## Requirements

- Unity 6.5 (6000.5) or later.
- Nucleus 0.6.0 or later, in `Assets/Nucleus`.
- Dissonance Voice Chat 9.0.9 or later, from the Unity Asset Store.

## Install

Import [Nucleus](https://nucleus-networking.com/) and Dissonance Voice Chat first, then either:

- In the Package Manager, **+ > Install package from git URL**, add this package:
  ```
  https://github.com/maxkratt/nucleus-dissonance.git
  ```
  Append `#v0.x.y` to the URL for a specific version. The Demo sample is in the package's Samples tab.
- Or download `Nucleus-Dissonance-<version>.unitypackage` from [Releases](https://github.com/maxkratt/nucleus-dissonance/releases) and import it. It installs to `Assets/Dissonance/Integrations/Nucleus`, where Dissonance's integration window finds it. The demo is in its `Demo` folder. The tests and the agent skill are left out.

Don't install both, since they share asset GUIDs and assembly names.

The package compiles to nothing until Dissonance is imported. An editor script adds the `NUCLEUS_DISSONANCE` scripting define when it finds the `DissonanceVoip` assembly and removes it when the assembly is gone, and all the other code needs that define.

## Quick start

1. Add the `DissonanceSetup` prefab (a `DissonanceComms` with a `NucleusCommsNetwork`) to the scene that starts the session, the one with the `UnityCoreManager`. It has to exist before any player spawns. Add Dissonance's `VoiceBroadcastTrigger` and `VoiceReceiptTrigger` to it, both set to a room such as `Global`.
2. On the player prefab, beside its `NetworkSystemObject`, add `NucleusDissonancePlayer`. The voice plays from its Tracking Transform, which defaults to the object's own transform. For name tags, use its `PlayerIdChanged` event, which fires when tracking starts, stops or moves to a new name.
3. Start the session as usual (`StartHostAsync`, `StartServerAsync`, `StartClientAsync`). Dissonance follows it.

Turn on **Run In Background** in Project Settings > Player, or Dissonance logs an error and a peer that loses focus stops sending.

## How it works

- `NucleusCommsNetwork` runs Dissonance as Host, Dedicated Server or Client to match the session, and stops it when the session ends. It updates on `TransportManager.ConnectionLocalStateChanged` and `ClientManager.LocalClientAuthenticated`.
- Packets are sent as one message type, `DissonanceVoiceMessage`, on `Channel.Reliable` for control traffic and `Channel.Unreliable` for voice. Interest does not affect messages, so voice can reach every client in the session. Sends read directly from Dissonance's buffer and received arrays are pooled, so steady voice allocates nothing.
- A host's own client and server exchange packets through an in-process queue, read on the next frame.
- `NucleusDissonancePlayer` replicates the controlling client's Dissonance player name in a `NetworkMember<string>`, and every client that observes the object tracks it under that name. Late joiners get the name with the object. A dedicated server tracks nobody.
- A client that leaves the Nucleus session is removed from the voice session on `ServerManager.ClientDisconnecting`.

## Limits

- A remote player outside a client's interest has no object on that client, so proximity rooms cannot place its voice. Global rooms are not affected.
- The server accepts any player name from 1 to 64 characters that a client writes to its own player object; it does not check it against the name Dissonance recorded for that connection.
- Nucleus has no flood cap for messages, so a hostile client can send voice packets as fast as its link allows, and the server relays them.
- Dissonance's push to talk reads the legacy input manager, which throws in a project set to the Input System only. To use other input, subclass `VoiceBroadcastTrigger` and override `IsUserActivated`. The demo's `NucleusDemoPushToTalkTrigger` is an example.

## Demo

The sample has two scenes. Nucleus Players Demo spawns a player per connection and has push to talk to everyone, proximity chat, two voice rooms on the floor, name tags and text chat. Nucleus Basic Demo is one global room with no player objects. Both need Dissonance, the Input System and the Universal Render Pipeline.

## License

MIT. Dissonance Voice Chat is made by Placeholder Software and has its own Asset Store license. It is not included in this package.

---
name: nucleus-dissonance
description: Covers voice chat in Nucleus games through Dissonance Voice Chat and the Nucleus Dissonance package (com.maxkratt.nucleus.dissonance). Explains NucleusCommsNetwork beside DissonanceComms, how Dissonance follows the session's roles (Host, DedicatedServer, Client, None), DissonanceVoiceMessage on Channel.Reliable and Channel.Unreliable, the host loopback, NucleusDissonancePlayer and its replicated PlayerId for positional voice, the NUCLEUS_DISSONANCE define and its installer, rooms and triggers, push to talk with the Input System, and the package's limits (interest and proximity rooms, unverified player names, no message flood cap). Load it when a Nucleus project uses Dissonance, when code touches any of these names, when voice is silent, one-way or not positional, or when someone asks how to add voice chat to a Nucleus game.
---

# Dissonance voice over Nucleus

Messages, channels and handlers in general belong to **nucleus-messaging-and-rpcs**; replicated members to **nucleus-state-replication**. This skill covers the Dissonance integration.

Confirm any API against the package source (`Packages/com.maxkratt.nucleus.dissonance/Runtime/`, `Library/PackageCache/` when installed by git URL, or `Assets/Dissonance/Integrations/Nucleus/` when imported from the `.unitypackage`) and Dissonance's own source (`Assets/Plugins/Dissonance/`) before using it.

## Setup

- Import Nucleus 0.6.0 or later and Dissonance 9.0.9 or later, then this package. The `Installer` assembly adds `NUCLEUS_DISSONANCE` to the scripting defines while the `DissonanceVoip` assembly exists and removes it when it does not. Every other assembly is constrained to that define. If it is missing, Dissonance is missing or the editor has not reloaded since the import.
- One GameObject, in the scene that starts the session: `DissonanceComms`, `NucleusCommsNetwork` (together, the package's `DissonanceSetup` prefab), and Dissonance's `VoiceBroadcastTrigger` and `VoiceReceiptTrigger` on the same room. `NucleusCommsNetwork` resolves `NucleusUnity.BoundCoreManager` in `Awake`; a scene without a `UnityCoreManager` logs an error and disables it.
- The player prefab gets `NucleusDissonancePlayer` beside its `NetworkSystemObject`. `_trackingTransform` places the voice (defaults to the object's transform).
- Player Settings > Run In Background on.

## Roles and packets

| Nucleus roles | Dissonance mode |
|---|---|
| server and client | `Host` |
| server only, local client still connecting | wait |
| server only | `DedicatedServer` |
| client only | `Client` |
| none | `None` (stopped) |

- The mode follows `TransportManager.ConnectionLocalStateChanged` and `ClientManager.LocalClientAuthenticated`; never call `RunAsHost`, `RunAsClient` or `Stop` yourself. The wait only applies once the host's own client link exists. If the server reports started before that, the host runs `DedicatedServer` for a frame or two and then restarts as `Host`, which is harmless because nobody has joined yet.
- A client leaving reaches Dissonance's server through `ServerManager.ClientDisconnecting`.
- Packets are `DissonanceVoiceMessage` (`ArraySegment<byte> Packet`): reliable control on `Channel.Reliable`, voice on `Channel.Unreliable`. Messages ignore interest, so every client of the session is in the voice session. `IsAuthenticationRequired` stays true.
- A host's own client and server exchange packets through `NucleusVoiceLoopback`, delivered on the next frame from each half's `ReadMessages`.

## Positional voice

- The controlling client writes `DissonanceComms.LocalPlayerName` into `NucleusDissonancePlayerComponent.PlayerId`; observers, late joiners included, track the object under that id. `IDissonancePlayer.PlayerId` returns the id Dissonance was last told, so a name change stops the old tracker before starting the new one. `PlayerIdChanged` fires after each start, move or stop; redraw name tags on it.
- `NucleusCommsNetwork.TryGet(CoreManager, out NucleusCommsNetwork)` finds a session's network, which must exist before players spawn.
- The server's `IMemberWriteValidator<string>` accepts 1 to `MaximumPlayerIdLength` (64) characters and does not check the id against Dissonance's record for that connection.

## Troubleshooting

- **No mode change at all**: `NucleusCommsNetwork` is disabled (no bound CoreManager) or `NUCLEUS_DISSONANCE` is missing.
- **Players listed but no 3D placement**: the player prefab lacks `NucleusDissonancePlayer`, the remote player is outside this client's interest (no object), or the comms network spawned after the player (an error is logged).
- **Push to talk throws** `InvalidOperationException` in an Input-System-only project: Dissonance's `VoiceBroadcastTrigger` reads `Input.GetAxis`. Subclass it and override `IsUserActivated` (the Demo sample's `NucleusDemoPushToTalkTrigger` reads a key this way), or use voice activation and `IsMuted`.
- **Collider-triggered rooms never activate**: the trigger box needs a rigidbody (kinematic is fine) or the player collider does, and that collider must sit on the same GameObject as `NucleusDissonancePlayer`, since Dissonance looks the player up with `GetComponent<IDissonancePlayer>` on the collider it touched.
- **Voice drops when the window loses focus**: Run In Background is off.

## Limits

- Proximity rooms cannot place players outside a client's interest. Global rooms are unaffected.
- Nucleus has no flood cap for messages; the server relays whatever a client sends.
- Host migration is untested.

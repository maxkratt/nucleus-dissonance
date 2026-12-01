# Quick Start

Voice chat over a Nucleus session. One peer hosts or runs a server and the others join by address. Each player moves a capsule with WASD or the arrow keys, and its head lights up while the player speaks.

## Requirements

- Nucleus 0.6.0 or later, Dissonance Voice Chat 9.0.9 or later, the Input System package, and the Universal Render Pipeline (the materials use URP Lit).
- A microphone, and headphones if two peers run on one machine, or the speakers feed back into the microphone.

## Setup

1. Open `Scenes/DissonanceQuickStart`. It has:
   - `NetworkManager` holds `UnityCoreManager`, `UnityTransportManager`, `SynapseTransport` and `NetworkPlayerSpawner`, which spawns `Prefabs/DissonancePlayer`.
   - `DissonanceSetup` holds `DissonanceComms`, `NucleusCommsNetwork`, and a `VoiceBroadcastTrigger` and `VoiceReceiptTrigger` on the room `Global`.
   - `QuickStartPanel` draws the controls.
2. Open **Tools > Nucleus** and rebuild the Network Prefab Collection on the Build tab. This registers the player prefab and only needs doing once.
3. Turn on **Run In Background** in Project Settings > Player, so a peer that loses focus keeps sending and receiving.
4. Allow microphone access when the system asks.

## Testing with one editor

1. Press Play and press **Host**. The panel shows the roles (server and client), the Dissonance mode (Host) and the status (Connected).
2. Speak. Your own capsule lights while you do, and you appear in the player list as speaking and tracked. You won't hear yourself.
3. Tick **Mute my voice** to stop sending, and untick it to send again.

## Testing with two peers

1. Make a Windows build and keep the editor open beside it. Wear headphones on both.
2. In one, press **Host**. In the other, keep `127.0.0.1` and the port (the Synapse default, 7777) and press **Join**.
3. Speak in one peer. The other hears it from where that capsule stands, quieter as the capsules move apart, and the speaker's capsule lights on both screens.
4. Press **Leave** to end the session. **Server** runs a server with no player of its own, which relays voice between the clients.

## Scripts and components

- `NucleusCommsNetwork` sets the Dissonance mode from the Nucleus roles. The panel shows the mode and the connection status.
- `NucleusDissonancePlayer` publishes the Dissonance name and gives Dissonance the head's position. The panel's player list shows whether each player is tracked.
- `SpeakingIndicator` uses `VoicePlayerState.OnStartedSpeaking` and `OnStoppedSpeaking`.
- Dissonance's push to talk reads the legacy input manager, which throws when the project uses the Input System only, so the sample has a mute toggle instead. To add push to talk, subclass `VoiceBroadcastTrigger` and override `IsUserActivated`.

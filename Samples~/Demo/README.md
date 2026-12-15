# Demo

Two voice chat scenes. One peer hosts or runs a server and the others join by address. The panel in the top left lists the players, with a dot that lights while they speak. You won't hear yourself.

- Nucleus Players Demo: a player per connection on a tiled floor. Walk with WASD or the arrow keys.
  - Hold **V** to talk to everyone (the `Global` room), or tick **Voice activated global chat** in the bottom left.
  - Nearby players hear you through Dissonance's proximity chat, which is voice activated. The range is set to 6, but Dissonance matches players by grid cells twice that size, so a voice can carry up to about 24 units.
  - Rooms A and B carry voice to anyone standing in the same room.
  - Press **Y**, **U** or **I** to type to everyone, Room A or Room B; Enter sends and Esc cancels.
  - Your own player is blue and the others are red. Each has its Dissonance name above it, with a speaker icon while it speaks.
- Nucleus Basic Demo: everyone is in the `Global` room, voice activated, with no player objects. Press **Y** to type to everyone.

The speaker icon is CC0 (public domain).

## Requirements

- Nucleus 0.6.0 or later, Dissonance Voice Chat 9.0.9 or later, the Input System package, and the Universal Render Pipeline (the materials use URP Lit and Unlit).
- A microphone, and headphones if two peers run on one machine, or the speakers feed back into the microphone.

## Setup

1. Open `Scenes/Nucleus Players Demo` or `Scenes/Nucleus Basic Demo`. Each has:
   - `NetworkManager`, with `UnityCoreManager`, `UnityTransportManager` and `SynapseTransport`. In the Players demo it also has a `NetworkPlayerSpawner` that spawns `Prefabs/NucleusDemoPlayer`.
   - `DissonanceSetup`, the package's prefab with the scene's broadcast and receipt triggers added.
   - `Canvas`, with the panel, the chat and, in the Players demo, the voice activation toggle.
2. Open **Tools > Nucleus** and rebuild the Network Prefab Collection on the Build tab. This registers the player prefab and only needs doing once.
3. Turn on **Run In Background** in Project Settings > Player, so a peer that loses focus keeps sending and receiving.
4. Allow microphone access when the system asks.

## Testing

1. Make a Windows build with the demo scene first in the build list, and keep the editor open beside it. Wear headphones on both.
2. In one, press **Host**. In the other, keep `127.0.0.1` and the port (the Synapse default, 7777) and press **Join**.
3. Hold V and speak in one peer. The other hears it, and both screens show the dot and the speaker icon. To talk without V, walk the two players close together or into the same room.
4. Press **Leave** or **Stop** to end the session. **Server** runs a server with no player of its own, which relays voice between the clients.

## Scripts and components

- `NucleusCommsNetwork` sets the Dissonance mode from the Nucleus roles. The panel shows both.
- `NucleusDissonancePlayer` publishes the Dissonance name and gives Dissonance the position of the player's `Head` child. `NucleusDemoNameTag` follows its `PlayerIdChanged` event.
- Rooms A and B are Dissonance's own `VoiceBroadcastTrigger` and `VoiceReceiptTrigger` with **Use Collider Trigger**, on a trigger box with a kinematic rigidbody. They detect the local player's capsule collider, which has to be on the same object as its `NucleusDissonancePlayer`.
- `NucleusDemoPushToTalkTrigger` is a `VoiceBroadcastTrigger` whose push to talk reads a key through the Input System. Dissonance's own push to talk reads the legacy input manager, which throws when the project uses the Input System only.
- `NucleusDemoTextChat` sends with `DissonanceComms.Text`, over the same Nucleus messages as voice.

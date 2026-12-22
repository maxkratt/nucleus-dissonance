Nucleus Dissonance Integration
==============================

Runs Dissonance voice chat over Nucleus messages, on the session's own transport. The voice session starts as host,
client or dedicated server when the Nucleus session does, and stops when it stops. All voice is relayed through the
server; there is no peer to peer.

Requirements: Unity 6.5 (6000.5) or newer, Nucleus 0.8.0 or newer, Dissonance 9.0.9 or newer.
Developer AI skill in Skills/nucleus-dissonance/SKILL.md. Copy the skill folder without Unity .meta files.
Full documentation: https://github.com/maxkratt/nucleus-dissonance


Setup
=====

1. Drag the DissonanceSetup prefab (DissonanceComms + NucleusCommsNetwork) into the scene that starts the session, the
   one with the UnityCoreManager. It has to exist before any player spawns. Add Dissonance's VoiceBroadcastTrigger and
   VoiceReceiptTrigger to it, both set to a room such as "Global".
2. For positional audio or proximity chat, add NucleusDissonancePlayer to your player prefab, next to its
   NetworkSystemObject. The voice plays from its Tracking Transform, which defaults to the object's own
   transform.
3. Start the session as usual (StartHostAsync, StartServerAsync, StartClientAsync). Dissonance follows it.
4. Tick "Run In Background" in Edit > Project Settings > Player, or voice stops while the window is unfocused.

An editor script in the Installer folder adds the NUCLEUS_DISSONANCE scripting define while Dissonance is in the project
and removes it when it is not. All the other code needs that define, so you can remove Dissonance without compile errors.


Demo
====

Both scenes are in Demo/Scenes. Before the first run, open Tools > Nucleus and rebuild the Network Prefab Collection on
its Build tab. Then start a host in one instance and join from another (a build or a second editor). The panel in the
top left has the Host, Join and Server buttons and lists the players, with a dot that lights while they speak. You won't
hear yourself. The demos need the Input System package and the Universal Render Pipeline.

- Nucleus Players Demo: a player per connection on a tiled floor. Walk with WASD. Hold V to talk to everyone, or tick
  the box in the bottom left to make that voice activated. Nearby players hear you, and Rooms A and B carry
  voice to anyone standing in the same room. Press Y, U or I to type to everyone, Room A or Room B.
- Nucleus Basic Demo: one global room with no player objects. Voice activated.

Demo/README.md has more detail.


Notes
=====

- Voice is sent on Channel.Unreliable and Dissonance's control traffic on Channel.Reliable.
- A host's own client and server exchange packets in process, without the transport.
- A remote player outside a client's interest has no object on that client, so their proximity voice plays there at
  full volume with no direction. Keep the interest range larger than the reach of proximity chat, which is up to 4
  times the trigger's range along each axis. Global rooms are not affected.
- The server drops a client's voice packets past 200 a second (Maximum Packets Per Second on NucleusCommsNetwork).
- Dissonance's push to talk reads the legacy input manager, which throws in a project set to the Input System only.
  Use NucleusPushToTalkTrigger in place of VoiceBroadcastTrigger.

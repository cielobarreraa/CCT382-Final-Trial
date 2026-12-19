# CCT382: The Final Trial

Brave ninja apprentice, prove yourself to Sensei on graduation day! Train in the dojo's gym, master your Kaginawa grappling hook, then sneak past the training guard and reach the green exit without getting caught. Can you move stealthily unseen and make Sensei proud?

![Stealth and escape demo](StealthandEscape.gif)

## Controls

- WASD for basic movement
- [SHIFT] + WASD to sprint
- [SPACE] to jump
- [C] to crouch, C + WASD to crouch-walk
- Hold Left Click - Fire the Kaginawa grapple at a teal surface

## Mechanics

**Movement**

![Jumping demo](JumpingMechanic.gif)

Run, jump and climb through the gym's obstacle course with a third-person camera that follows behind you. Movement follows the direction the camera is facing.

**Sprint**

![Sprint demo](Sprint.gif)

Hold Shift to sprint through open areas. Your footsteps get faster and dust kicks up behind you.

**Crouch**

![Crouch demo](Crouch.gif)

Press C to crouch, and hold C + WASD to crouch-walk under low walls.

**Kaginawa Grapple**

![Grapple demo](KaginawaGrappleMechanic.gif)

Aim your crosshair at a teal surface and hold left click to fire your Kaginawa. The crosshair turns cyan when a target is in range, the rope glows, and you get pulled to the anchor with a small hop when you let go. Each grapple uses Kaginawa Power, which refills over time, so choose wisely when to use it.

**Training Guard**

![Guard AI demo](GuardAIAttack.gif)

The training guard patrols the courtyard and changes colour so you always know what it's doing: dark grey when patrolling, yellow when it spots you and the Guard Detection bar starts filling, red when it chases, magenta when it attacks, and orange when it searches where it last saw you. Hide behind cover to break its line of sight, and grapple across the gap to get a head start, since the guard has to take the slower way around.

## Architecture

Unity 6.3 LTS (6000.3.11f1) is the game's engine, using URP, Cinemachine and ProBuilder.

**How things are structured**

- Config driven: the grapple's tuning numbers live in a ScriptableObject config asset (GrappleConfigSO) in M2_Grapple/Data. There are two presets, Standard and Heavy, and the final game uses Heavy (slower pull, 2 charges) so the player has to plan each grapple.
- Event channels: systems talk through ScriptableObject event assets (GameEventSO) and shared values (FloatVariableSO). The grapple raises events like OnGrappleFire and OnGrappleAttach, and the sounds, target flash, HUD and speed effects listen for them.

**Player**

CharacterAnimationInput is the controller, built on a CharacterController and the New Input System. It handles walking, sprinting, jumping, crouching, animation and footsteps. GrappleController handles aiming, firing and pulling the player to the anchor, tuned by GrappleConfigSO.

**Guard**

GuardAI is a finite state machine with five states: Patrol, Alert, Chase, Attack and Investigate. It sees the player only if they are within range, inside its vision cone, and not blocked by cover. The guard moves on a baked NavMesh, and a NavMesh Link lets it cross the gap between rooms 2 and 3.

**Camera**

A Cinemachine FreeLook camera follows the player. Cover pieces and the spiral staircase sit on a Cover layer the camera ignores, so it doesn't flicker when you hide.

**Game flow**

MeterUI shows the Kaginawa Power, Guard Detection and Your Health bars. WinZoneTrigger on the green exit shows the win screen, and WinLossManager shows the loss screen when health reaches 0. HazardTrigger is the fall zone under the gap. The restart button reloads the scene.

## Credits

**Course and collaboration**
- CCT382 (Prototyping Digital Games), University of Toronto Mississauga. Michael Nixon.
- Milestone 1 character controller built with Manuel Caputo.

**Textbook**
- Ferrone, H. (2025). *Learning C# by developing games with Unity 6* (8th ed.). Packt Publishing.

**Third-party assets**

| Asset | Creator | Source |
|---|---|---|
| Ninja character model and textures | Mixamo (Adobe) | [Mixamo](https://www.mixamo.com/#/?page=1&query=ninja&type=Character) |
| Basic Character Animations | Burak Uzun | [Unity Asset Store](https://assetstore.unity.com/packages/package/409552) |
| Human Animations | Kevin Iglesias | [Unity Asset Store](https://assetstore.unity.com/packages/3d/animations/basic-motions-free-154271) |
| Retro Action Music - Final Punch EX (intro music) | Maxstack | [Unity Asset Store](https://assetstore.unity.com/packages/audio/music/electronic/retro-action-music-final-punch-ex-197262) |
| Retrowave Skies Lite | Suggo Creations | [Unity Asset Store](https://assetstore.unity.com/packages/vfx/shaders/retrowave-skies-lite-dynamic-synthwave-skybox-asset-pack-282063) |
| Effort Sounds (Male) - NPC/Player Audio Pack | VoiceBosch | [Unity Asset Store](https://assetstore.unity.com/packages/audio/sound-fx/voices/effort-sounds-male-npc-player-audio-pack-285382) |
| Footstep (Snow and Grass) | MGWSoundDesign | [Unity Asset Store](https://assetstore.unity.com/packages/audio/sound-fx/footstep-snow-and-grass-90678) |
| "Motor, Small, Fast, Front, 04-01, LOOP.wav" (guard attack sound), CC BY 4.0 | InspectorJ | [Freesound](https://freesound.org/people/InspectorJ/sounds/485355/) |
| "Incorrect Buzzer" (grapple miss sound), CC0 | Producing_RayLite | [Freesound](https://freesound.org/people/Producing_RayLite/sounds/700641/) |
| "Sound Design Elements Impact SFX PS 098" (grapple hook sound), CC0 | AudioPapkin | [Freesound](https://freesound.org/people/AudioPapkin/sounds/822422/) |
| "Click / Snap Sound", CC BY 4.0 | drobin96 | [Freesound](https://freesound.org/people/drobin96/sounds/617288/) |

**Unity packages:** Universal Render Pipeline, Cinemachine, AI Navigation, ProBuilder, Input System, TextMesh Pro.

## How to run

Download the CCT382_M3_FinalTrial.zip file and extract it, then run The Final Trial.exe to play the game.

To open the project in Unity, install Unity 6.3 LTS (6000.3.11f1), add this repo with Unity Hub, open Assets/FinalTrial_M3.unity and press Play.

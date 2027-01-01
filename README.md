# AR-Based Campus Navigation System

Unity 2021.3.45f2 desktop demonstration of an AR-inspired campus navigator. It deliberately simulates the visual navigation layer; it does not claim real camera or AR tracking.

## Generate and run

Open the project in Unity 2021.3.45f2. From the Unity menu choose **Tools > AR Campus Navigation > Generate Complete Project**. This safely rebuilds `Assets/ARCampusNavigation/Scenes/ARCampusNavigation.unity`, creates materials, animation assets, minimap RenderTexture, scene objects, links UI events, and registers the scene in Build Settings. Open the generated scene and press Play.

## Controls

- W/A/S/D or arrow keys — move the Explorer
- Q / E — rotate left / right
- R / F — scale up / down (clamped to safe limits)
- UI destination buttons — activate routes
- Recalculate / Cancel / Reset — navigation controls
- Start Walking / Stop Walking — Animator `mb` parameter demonstration

## Lab program integration

`CampusPlayerController` preserves the Program 1 learning objectives: `Input.GetAxis`, `transform.Translate`, `transform.Rotate`, `transform.localScale`, and `Time.deltaTime`. Campus boundaries and scale clamps are added for safe demonstration.

`AnimatorController` and `AnimationButton` preserve Program 2's public calls. The builder creates an Animator Controller with the exact Boolean `mb`, Idle and Walking states, plus both transitions.

## Navigation design

Each destination has a named waypoint and instruction. The manager samples a dependable route from the player to its destination, redraws it as a cyan ground line and directional markers, updates distance/direction each frame, and announces arrival within three meters. The overhead minimap camera renders the full layout to a generated RenderTexture.

## Demonstration flow

1. Generate the project and enter Play mode.
2. Move/rotate/scale the blue Explorer to demonstrate Program 1.
3. Press Start Walking and Stop Walking to demonstrate the `mb` animation state machine.
4. Select Library; point out the cyan route, movement-aware distance, instruction text, and directional status.
5. Walk to the highlighted building and show the reached notification. Use Reset Player and select a second destination.

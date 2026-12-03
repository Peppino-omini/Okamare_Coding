# Okamare – Fixed-Camera Survival Horror Demo

A third-person survival horror demo inspired by the classic Resident Evil games, developed in **Unity** with **C#**.
This repository contains the main scripts I wrote for the project.

![Game screenshot](https://github.com/user-attachments/assets/cb670cec-383f-4e4c-8bce-41c96a57e54e)

▶️ **Gameplay video:** [Watch on YouTube](https://www.youtube.com/watch?v=o6Ue-6Mgzmg)

## Features

- **Dynamic fixed cameras:** camera switching is handled through trigger zones and takes the player's direction into account
- **Classic "tank" controls:** character-relative movement and rotation, running and a 180° quick turn
- **Aiming and shooting system:** dedicated animation layer for aiming with smooth blending, ammo management and UI updates
- **Slot-based inventory:** weapon pickup, equipping from the inventory and game pause while it is open
- **Environmental interactions:** examinable objects and doors with text descriptions, locked doors
- **Dynamic footsteps:** footstep sounds change based on the ground surface, detected with a raycast

## Scripts

| Script | Description |
|---|---|
| `GameManager.cs` | Central manager (singleton): interactions, inventory, pause, UI, footstep audio, FPS counter |
| `PlayerManager.cs` | Rigidbody-based movement, animations (Animator), aiming and shooting |
| `Controls.cs` | Player input handling, with keyboard and mouse support |
| `CameraSwitch.cs` | Trigger-based camera switching |
| `Door.cs` | Door interaction, locked doors and required keys |
| `PropInteraction.cs` | Object examination with descriptive text |
| `Weapon.cs` | Data for pickable weapons |

## Controls

| Action | Key |
|---|---|
| Move / Rotate | W A S D |
| Run | Shift + W |
| Quick turn | Q (or Back + Action) |
| Interact | E |
| Aim / Shoot | Right / Left mouse button |
| Inventory | Tab |
| Pause | Esc |

## Tech

- Unity 6000.3.5f2 · C#
- Animator (layers, crossfade, animation events)
- Unity physics (Rigidbody, triggers, OverlapSphere, Raycast)
- Coroutines for UI transitions

## Notes

Educational and portfolio project, not released. This repository only contains code I wrote; third-party assets are not included.

## Author

**Giuseppe Vicedomini** – Junior C# Developer | Unity
📧 g.vicedomini3@libero.it

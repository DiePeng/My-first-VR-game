# My-first-VR-game

A VR furniture assembly prototype built with Unity and the XR Interaction Toolkit. Players pick up seven chair parts in any order and assemble them by aligning and joining mortise-and-tenon joints.

## Team

- DiePeng
- Eiboo
- andreakouampi
- Hetpatel2105

## Requirements

- **Unity 6000.3.24f1** (Unity 6). Use Unity Hub to install this exact version if it is not already available.
- A VR headset (e.g. Meta Quest) with OpenXR set up, **or** no headset at all — the scene includes an XR Device Simulator so you can play with mouse and keyboard.

## How to run

1. Open Unity Hub, click **Open / Add**, and select this project folder (the one containing `Assets`, `Packages`, `ProjectSettings`). If you downloaded a ZIP, extract it first and select the extracted folder.
2. On first open Unity will import and compile several thousand assets. This can take a few minutes; wait until the loading bar finishes.
3. Open the scene `Assets/Scenes/Game.unity` (double-click it in the Project window, or press `Ctrl+O` and type its path). The Hierarchy should show `XR Origin`, `TargetChair` and `XR Device Simulator`.
4. Press the **Play** button at the top of the editor.

### Controls

- **With a VR headset**: use the controllers to grab chair parts. Move a part close to its matching slot and release to join the joint.
- **Without a headset**: the `XR Device Simulator` in the scene emulates two controllers. Use `WASD` to move the left controller and hold the **left mouse button** to grip; use the arrow keys to move the right controller and hold the **right mouse button** to grip. The simulator's on-screen panel shows the full key mapping.

## Known issues

- The Console may show a warning that the old Input Manager is deprecated. This is expected and does not affect gameplay.
- On a non-6000.3.24f1 Unity version the project may fail to open or show import errors. Install the exact version listed above.

## Project structure

- `Assets/Scenes/Game.unity` — main game scene
- `Assets/FurnitureAssembly/` — assembly scripts (`ChairAssemblyController.cs`, `ChairAssemblyGroup.cs`, `ChairAssemblyJoint.cs`, `ChairAssemblyAlignment.cs`, `ChairAssemblyGuide.cs`)
- `Assets/FurnitureAssembly/Editor/` — in-editor validation scripts for assembly rules
- `Assets/Prefabs/` — chair parts and guide UI prefabs

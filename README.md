# Drag & Dung | Dungeon adventure

A top-down dungeon prototype with combat, enemies, collectables and transitions between scenes.

**Unity 2022.3.11f1** · **C#** · **Game development prototype**

![Gameplay preview](media/gameplay.png)

## Gameplay

**Gameplay preview** (30-second excerpt; full recording linked below)

https://github.com/user-attachments/assets/221c6412-fb09-4829-a558-69affb3cac06

https://github.com/user-attachments/assets/f512f9e8-1ee1-419b-a51f-023fbf3d5ea0

- [Watch gameplay recording 1](media/gameplay-1.mp4)
- [Watch gameplay recording 2](media/gameplay-2.mp4)

The recordings were captured in the Unity Editor.

## Code highlights

- **[Combat foundation](Assets/Scripts/Fighter.cs)** — Tracks hit points, an immunity interval and knockback direction when damage is received.
- **[Movement and collision](Assets/Scripts/Mover.cs)** — Chooses an input axis, flips the sprite and uses 2D box casts to check blocking layers.
- **[Weapons and encounters](Assets/Scripts/Weapon.cs)** — Works alongside enemy, player and damage scripts to support dungeon encounters.

These links point to the actual implementation, making it easy to explore the mechanics in context.

## Open in Unity

1. Install Unity Hub, Unity **2022.3.11f1**, and [Git LFS](https://git-lfs.com/).
2. Run `git lfs install`, then clone this repository.
3. Add the cloned directory in Unity Hub and allow Unity to import its assets.
4. Open `Assets/Scenes/Spawning Scene.unity` and press Play.

## Repository layout

- `Assets/` — C# scripts, scenes, prefabs and game assets
- `Packages/` — Unity package configuration
- `ProjectSettings/` — Unity project and build settings
- `media/` — gameplay recording(s) and preview image

## Status and credits

The project is shared as a learning and portfolio prototype; behaviour and full rule coverage have not been independently verified in Unity.
> **Project note:** This is a development prototype. Review third-party asset licenses and verify individual contributions before reuse or attribution.


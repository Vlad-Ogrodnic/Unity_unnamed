# Unity Dungeon Crawler

A 3D top-down roguelite dungeon crawler with an orthographic camera. Explore a procedurally assembled floor of handcrafted rooms and fight enemies using ranged and melee attacks.

## Play the current prototype

1. Open the project with **Unity 6000.6.6f1**.
2. In the **Project** panel, go to `Assets → _Game → Scenes → Sandbox`.
3. Double-click [Sandbox_M3_Floor.unity](Assets/_Game/Scenes/Sandbox/Sandbox_M3_Floor.unity), then press **Play** in the Unity toolbar.

`Sandbox_M3_Floor` brings together floor generation, combat, room transitions, and the minimap. Open it directly in the editor for playtesting. The current build settings still point to `SampleScene`.

To play through the handcrafted room layouts in a fixed arrangement, open [Sandbox_M3_Rooms.unity](Assets/_Game/Scenes/Sandbox/Sandbox_M3_Rooms.unity).

### Controls

| Input | Action |
| --- | --- |
| WASD | Move |
| Mouse | Aim |
| Hold left click | Fire ranged projectiles |
| Right click | Melee attack |
| Q | Drink a healing potion |
| R | Restart from the death screen |

Potions are picked up automatically when you touch them, provided you have room in your inventory.

## Current gameplay

- The floor is generated from a seed using handcrafted room layouts.
- Combat rooms lock when you enter and reopen after you defeat all enemies inside.
- Three enemy types are available. Chasers pursue you, Shooters keep their distance and fire projectiles, and Chargers signal before rushing toward you.
- Combat includes knockback, brief invulnerability after taking damage, and melee impact effects such as hit stop and screen shake.
- The camera transitions between rooms and follows you within the bounds of larger rooms. The minimap shows your current room, visited rooms, and discovered neighbors.

The current prototype covers a single floor. Multi-floor runs, a boss encounter, coins, passive items, and Forge upgrades are planned for the next milestone.

## Project structure

- `Assets/_Game/Scripts/Runtime/` contains the gameplay code.
- `Assets/_Game/Scripts/Editor/` contains Unity editor tools, including the room prefab builder.
- `Assets/_Game/Scripts/Tests/` contains EditMode and PlayMode tests.
- `Assets/_Game/Data/` contains gameplay configuration and text-based room layouts.
- `Assets/_Game/Prefabs/` contains the player, enemies, projectiles, pickups, and rooms.
- `Assets/_Game/Scenes/Sandbox/` contains the gameplay and feature test scenes.

## Documentation

- [Game design document](docs/gdd/GDD.md)
- [Feature plan](docs/FEATURE_PLAN.md)
- [Code architecture](docs/ARCHITECTURE.md)
- [Room layout format](Assets/_Game/Data/RoomLayouts/README.md)
- [Contribution guide](CONTRIBUTING.md)

## Team Members

- Marta Gabriela Popescu (Team Leader)
- Vlad Ogrodnic
- Miruna Alexandra Vișan
- Alexandru Morteanu
- Miruna Bianca Maxim

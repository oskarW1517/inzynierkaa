# Dig & Collect - 2D mining game (Unity, C#)

A Motherload-inspired 2D mining game. You pilot a digging vehicle, drill
through procedurally generated terrain, collect ores, sell them at the
surface and upgrade your rig to reach deeper, richer layers.

![gameplay](images_for_github/game1.png)

## Features that work

- Procedural map generation: chunked terrain with biomes and ore
  distribution (see `images_for_github/chunks.png`,
  `biom_map500x500.png`)
- Player movement and jumping with vehicle physics
- Ore collecting: drilling and resource pickup
- Economy loop: selling ores, upgrading the vehicle (speed, capacity,
  drill)
- HUD and UI: inventory, money, equipment, station tabs

## Controls

- WASD / arrow keys - move and jump
- Q - toggle inventory
- E - interact with stations (sell ores, buy upgrades)

## Tech

- Unity 2022.3 LTS, C#
- 24 custom gameplay scripts in `Assets/scripts` and
  `Assets/UITabs/scripts`
- Custom chunk/biome terrain generation (`TerrainGeneration.cs`)
- Sprite-based 2D rendering with a voxel-style asset pack

## Assets

Terrain and voxel art comes from the [Kenney voxel pack](https://kenney.nl/assets/voxel-pack)
(CC0). The pack is not committed to this repository - download it for
free and place it at `Assets/kenney_voxel-pack/` to run the game with
textures. Placeholder art that was ripped from a commercial game for
private testing is kept out of the repository (see `.gitignore`) and
will be replaced before any release.

## Status

The core loop (dig -> collect -> sell -> upgrade) is complete and
playable. The project is paused on art direction; the full design
document (planets/maps, events, dialogues, story) is written and ready
to implement.

## Roadmap

- Final art pass and consistent visual style
- Multiple planets with distinct maps and ore tables
- Events, dialogues and story elements
- Audio and polish for a playable demo

## Screenshots

More captures in `images_for_github/`: game1.png, game2.png, map.png,
eq.png, work.png, cave_map_texture_100x100.png.

## License

MIT (see LICENSE).

This game started as my engineering thesis at Wrocław University of Science and Technology: "Projekt gry na silniku Unity" (a game project built on the Unity engine), supervisor: dr inż. Maciej Pawłowski. The thesis covers the design and implementation - procedural terrain generation, vehicle physics, the ore economy and the UI - and this repository is its working code.

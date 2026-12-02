# Verification

## Release 1.0.0

Built against the Windows Xbox Stardew Valley 1.6.15 build 24354 and SMAPI 4.5.2 assemblies, using .NET SDK 8. The runtime target is `net6.0`; standalone placement tests target `net8.0`.

Six standalone placement tests cover nearest clear space, occupied tiles, a completely blocked search, map boundaries through the clearance predicate, the radius limit, and avoiding the player's own tile.

The original release was exercised in the actual game on a disposable copied save:

- Summon one separate car and reuse it on repeated calls.
- Preserve a normal horse and avoid its occupied collision footprint. The overlap regression was reproduced before the fix and passed after it.
- Mount through the native horse interaction.
- Move in all four directions using native game movement.
- Travel from Farm to Bus Stop and retain the same mount.
- Dismount and retain the parked car.
- Exercise the actual Saving/Saved events; confirm the serialized copied-save XML has no car tag.
- Recall the car after saving.
- Inspect rendered frames for car visibility, the hidden cabin rider, and the farmer reappearing after exit.

The automated runtime test used the registered SMAPI console-command summon callback. The keyboard handler was code-reviewed; physical keyboard input was not part of that automated test. Movement used the game's native movement methods.

Online multiplayer, other platforms, and combinations with other mods were not playtested. Split-screen is disabled. The test harness, test saves, and game reference assemblies are excluded from the public source and release archives.

For this public package, the unchanged runtime source was rebuilt and the six placement tests rerun. See the release checksums for the exact downloadable artifacts.

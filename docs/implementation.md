# Implementation notes

The car is a tagged vanilla `Horse`. It uses the game's normal mounting, movement, collision, and map-transition behavior. Its owner ID is zero, so it remains separate from the player's real horse and Horse Flute ownership.

`VehicleRenderer` draws a custom 32-pixel sprite at the game's normal scale and hides the mounted farmer's world sprite inside the closed cabin. Both changes apply only to a tagged car. UI portraits and ordinary horses use the original rendering.

`SpawnSearch` scans outward by Manhattan distance, excluding the player's tile and searching at most six tiles away. `ModEntry` accepts a candidate only if its full horse collision footprint fits inside the map and is clear of the player, other farmers, characters, collision, and map exits. If no clear space exists, the call is refused.

Repeated calls relocate the same car. The car is removed before save serialization and can be summoned again after saving or on the next day. No custom serialized vehicle type, item, or building is introduced.

Solo play is the supported, tested use. The host-only guards and render behavior for online play are implemented but not playtested; every participant would need the mod. Split-screen summon/drive is disabled. See the README for compatibility limits.

using LittleRedCar;

int passed = 0;
void Check(string name, Action test)
{
    try { test(); Console.WriteLine($"PASS {name}"); passed++; }
    catch (Exception e) { Console.WriteLine($"FAIL {name}: {e.Message}"); Environment.ExitCode = 1; }
}
void Assert(bool condition, string message) { if (!condition) throw new Exception(message); }

Check("finds an adjacent clear tile, never player's own tile", () => {
    var tile = SpawnSearch.Find(10, 10, 4, (_, _) => true);
    Assert(tile.HasValue, "No car parking tile was found on open ground.");
    Assert(Math.Abs(tile!.Value.X - 10) + Math.Abs(tile.Value.Y - 10) == 1, "Car should appear adjacent on open ground.");
});
Check("skips blocked nearby tiles and takes the next clear footprint", () => {
    var tile = SpawnSearch.Find(10, 10, 4, (x, y) => x == 12 && y == 10);
    Assert(tile == new ParkingTile(12, 10), "Car was not placed in the only safe space.");
});
Check("returns no position on completely blocked map", () => {
    Assert(SpawnSearch.Find(10, 10, 4, (_, _) => false) == null, "Blocked location must refuse spawning.");
});
Check("respects map boundaries through the clearance predicate", () => {
    var tile = SpawnSearch.Find(0, 0, 4, (x, y) => x >= 0 && y >= 0 && x + 1 < 2 && y < 2);
    Assert(tile == new ParkingTile(0, 1), "Two-tile car footprint must remain inside map.");
});
Check("does not search beyond reach or return player's occupied tile", () => {
    Assert(SpawnSearch.Find(5, 5, 3, (x, y) => x == 9 && y == 5) == null, "Search exceeded radius.");
    Assert(SpawnSearch.Find(5, 5, 3, (x, y) => x == 5 && y == 5) == null, "Search returned player's tile.");
});
Check("nearest space wins over distant clear tiles", () => {
    var tile = SpawnSearch.Find(10, 10, 4, (x, y) => (x == 10 && y == 11) || (x == 13 && y == 10));
    Assert(tile == new ParkingTile(10, 11), "Picked a distant tile over an adjacent space.");
});
Console.WriteLine($"{passed}/6 placement tests passed.");

namespace LittleRedCar;

internal readonly record struct ParkingTile(int X, int Y);

internal static class SpawnSearch
{
    internal static ParkingTile? Find(int x, int y, int radius, System.Func<int, int, bool> isClear)
    {
        for (int distance = 1; distance <= radius; distance++)
        {
            for (int dx = distance; dx >= -distance; dx--)
            {
                int dy = distance - System.Math.Abs(dx);
                if (isClear(x + dx, y + dy))
                    return new ParkingTile(x + dx, y + dy);
                if (dy != 0 && isClear(x + dx, y - dy))
                    return new ParkingTile(x + dx, y - dy);
            }
        }
        return null;
    }
}

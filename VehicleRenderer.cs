using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Characters;

namespace LittleRedCar;

internal static class VehicleRenderer
{
    private static Texture2D Texture = null!;

    internal static void Initialize(Harmony harmony, Texture2D texture)
    {
        Texture = texture;
        harmony.Patch(AccessTools.Method(typeof(Horse), nameof(Horse.draw), new[] { typeof(SpriteBatch) }),
            prefix: new HarmonyMethod(typeof(VehicleRenderer), nameof(DrawCar)));
        harmony.Patch(AccessTools.Method(typeof(FarmerRenderer), nameof(FarmerRenderer.draw), new[] {
            typeof(SpriteBatch), typeof(FarmerSprite), typeof(Rectangle), typeof(Vector2), typeof(Vector2),
            typeof(float), typeof(Color), typeof(float), typeof(Farmer)
        }), prefix: new HarmonyMethod(typeof(VehicleRenderer), nameof(DrawDriver)));
    }

    private static bool DrawDriver(Farmer who)
        => FarmerRenderer.isDrawingForUI || !ModEntry.IsCar(who.mount);

    private static bool DrawCar(Horse __instance, SpriteBatch b)
    {
        if (!ModEntry.IsCar(__instance))
            return true;
        Rectangle bounds = __instance.GetBoundingBox();
        int column = __instance.FacingDirection switch { Game1.down => 0, Game1.right => 1, Game1.up => 2, _ => 3 };
        bool moving = __instance.rider?.isMoving() == true && !__instance.dismounting.Value;
        int row = moving ? 1 + (int)(Game1.currentGameTime.TotalGameTime.TotalMilliseconds / 120 % 2) : 0;
        Vector2 screen = Game1.GlobalToLocal(Game1.viewport, new Vector2(bounds.Center.X - 64, bounds.Bottom - 120));
        b.Draw(Texture, screen, new Rectangle(column * 32, row * 32, 32, 32), Color.White,
            0, Vector2.Zero, 4, SpriteEffects.None, bounds.Bottom / 10000f);
        return false;
    }
}

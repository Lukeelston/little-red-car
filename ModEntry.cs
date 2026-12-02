using System.Globalization;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Characters;

namespace LittleRedCar;

public sealed class ModEntry : Mod
{
    internal const string CarKey = "Luke.LittleRedCar/Car";
    private const string DriverKey = "Luke.LittleRedCar/Driver";
    private ModConfig Config = new();
    private Horse? Car;
    private bool Ready;

    public override void Entry(IModHelper helper)
    {
        Config = helper.ReadConfig<ModConfig>();
        helper.WriteConfig(Config);
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.Input.ButtonPressed += OnButtonPressed;
        helper.Events.GameLoop.SaveLoaded += (_, _) => {
            RemoveCars();
            Monitor.Log($"Little Red Car ready. Press {Config.SummonKey} outdoors, then interact to enter or exit.", LogLevel.Info);
        };
        helper.Events.GameLoop.DayEnding += (_, _) => RemoveCars();
        helper.Events.GameLoop.Saving += (_, _) => RemoveCars();
        helper.Events.GameLoop.ReturnedToTitle += (_, _) => Car = null;
        helper.ConsoleCommands.Add("littlecar", "Call your little red car to a clear nearby outdoor space.", (_, _) => Summon());
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        var harmony = new Harmony(ModManifest.UniqueID);
        try
        {
            var texture = Helper.ModContent.Load<Texture2D>("assets/car.png");
            if (texture.Width != 128 || texture.Height != 96)
                throw new InvalidOperationException("The car sprite must be a 128 by 96 pixel atlas.");
            VehicleRenderer.Initialize(harmony, texture);
            harmony.Patch(AccessTools.Method(typeof(Horse), nameof(Horse.dismount)),
                postfix: new HarmonyMethod(typeof(ModEntry), nameof(AfterDismount)));
            harmony.Patch(AccessTools.Method(typeof(Horse), nameof(Horse.checkAction)),
                prefix: new HarmonyMethod(typeof(ModEntry), nameof(BeforeInteraction)));
            Ready = true;
        }
        catch (Exception ex)
        {
            harmony.UnpatchAll(ModManifest.UniqueID);
            Monitor.Log($"The car could not initialize and is disabled: {ex}", LogLevel.Error);
        }
    }

    internal static bool IsCar(Horse? horse) => horse?.modData.ContainsKey(CarKey) == true;

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (e.Button != Config.SummonKey || !Context.IsPlayerFree)
            return;
        Helper.Input.Suppress(e.Button);
        Summon();
    }

    private void Summon()
    {
        if (!Ready || !Context.IsPlayerFree || Game1.player.isAnimatingMount)
            return;
        if (!Context.IsMainPlayer || Context.IsSplitScreen)
        {
            Notice("The car is available to the host in solo or online play. Split-screen is not supported.");
            return;
        }
        var player = Game1.player;
        var location = player.currentLocation;
        if (!location.IsOutdoors || Game1.eventUp || location.currentEvent != null)
        {
            Notice("Call your car outside, after the event.");
            return;
        }
        if (player.mount != null || Car?.rider != null)
        {
            Notice("Hop out of your current ride before calling the car.");
            return;
        }

        Horse candidate = Car ?? new Horse(Guid.NewGuid(), player.TilePoint.X, player.TilePoint.Y);
        Vector2 oldPosition = candidate.Position;
        int oldFacing = candidate.FacingDirection;
        ParkingTile? parking;
        try
        {
            candidate.faceDirection(Game1.down);
            parking = SpawnSearch.Find(player.TilePoint.X, player.TilePoint.Y, 6, (x, y) => {
                candidate.Position = new Vector2(x * Game1.tileSize, y * Game1.tileSize);
                Rectangle bounds = candidate.GetBoundingBox();
                Rectangle mapBounds = new(0, 0, location.Map.Layers[0].LayerWidth * Game1.tileSize,
                    location.Map.Layers[0].LayerHeight * Game1.tileSize);
                if (!mapBounds.Contains(bounds) || bounds.Intersects(player.GetBoundingBox()))
                    return false;
                // Horse collision probes don't include NPCs by default. Explicitly
                // preserve space for the real horse, pets, villagers and players.
                if (location.characters.Any(npc => !ReferenceEquals(npc, candidate) && bounds.Intersects(npc.GetBoundingBox()))
                    || location.farmers.Any(farmer => bounds.Intersects(farmer.GetBoundingBox())))
                    return false;
                // Keep the parked car off map exits, including partially covered exit tiles.
                if (location.warps.Any(w => bounds.Intersects(new Rectangle(w.X * 64, w.Y * 64, 64, 64))))
                    return false;
                return !location.isCollidingPosition(bounds, Game1.viewport, false, 0, false, candidate,
                    pathfinding: false, skipCollisionEffects: true);
            });
        }
        finally
        {
            candidate.Position = oldPosition;
            candidate.faceDirection(oldFacing);
        }
        if (parking is not { } tile)
        {
            Notice("No room to park here. Try a more open spot.");
            return;
        }

        candidate.currentLocation?.characters.Remove(candidate);
        candidate.currentLocation = location;
        candidate.Position = new Vector2(tile.X * Game1.tileSize, tile.Y * Game1.tileSize);
        candidate.faceDirection(Game1.down);
        candidate.Name = "Little Red Car";
        candidate.displayName = "Little Red Car";
        candidate.ownerId.Value = 0; // Must not take over the real horse or Horse Flute.
        candidate.modData[CarKey] = "1";
        candidate.modData[DriverKey] = player.UniqueMultiplayerID.ToString(CultureInfo.InvariantCulture);
        candidate.hideFromAnimalSocialMenu.Value = true;
        candidate.onFootstepAction = _ => { };
        candidate.Halt();
        location.addCharacter(candidate);
        Car = candidate;
        location.localSound("smallSelect");
        Notice("Your car is here. Interact with it to drive.");
    }

    private static bool BeforeInteraction(Horse __instance, Farmer who, ref bool __result)
    {
        if (!IsCar(__instance) || who == null)
            return true;
        // A new split-screen player must never trap the existing driver inside.
        if (ReferenceEquals(__instance.rider, who))
            return true;
        if (!__instance.modData.TryGetValue(DriverKey, out string driver)
            || driver != who.UniqueMultiplayerID.ToString(CultureInfo.InvariantCulture)
            || Context.IsSplitScreen)
        {
            if (who.IsLocalPlayer)
                Notice("This car belongs to the host player.");
            __result = false;
            return false;
        }
        return true;
    }

    private static void AfterDismount(Horse __instance, bool from_demolish)
    {
        if (from_demolish || !IsCar(__instance) || !Context.IsMainPlayer)
            return;
        var location = __instance.currentLocation;
        if (__instance.rider == null && location != null && !location.characters.Contains(__instance))
            location.addCharacter(__instance);
    }

    private void RemoveCars()
    {
        if (!Context.IsMainPlayer)
        {
            Car = null;
            return;
        }
        var cars = new HashSet<Horse>();
        if (Car != null) cars.Add(Car);
        foreach (var farmer in Game1.getAllFarmers())
            if (IsCar(farmer.mount)) cars.Add(farmer.mount);
        Utility.ForEachLocation(location => {
            foreach (var horse in location.characters.OfType<Horse>())
                if (IsCar(horse)) cars.Add(horse);
            return true;
        });
        foreach (var car in cars)
        {
            if (car.rider != null) car.dismount(from_demolish: true);
            car.mounting.Value = false;
            car.dismounting.Value = false;
            car.currentLocation?.characters.Remove(car);
        }
        Car = null;
    }

    private static void Notice(string text) => Game1.addHUDMessage(new HUDMessage(text));
}

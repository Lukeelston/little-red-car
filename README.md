# Little Red Car

A callable little red runabout for Stardew Valley. Your horse keeps its job.

[Download v1.0.0](https://github.com/Lukeelston/little-red-car/releases/download/v1.0.0/LittleRedCar-1.0.0.zip) · [Project page](https://elston.works/little-red-car) · [Report an issue](https://github.com/Lukeelston/little-red-car/issues)

![Four directions and rolling-wheel frames](art/car-preview.png)

## Install

1. Install [SMAPI](https://smapi.io/) and launch Stardew Valley through it.
2. Download the [LittleRedCar-1.0.0.zip release archive](https://github.com/Lukeelston/little-red-car/releases/download/v1.0.0/LittleRedCar-1.0.0.zip).
3. Extract its `LittleRedCar` folder into your game's `Mods` folder.
4. Load your farm and press **V** outdoors.

The installed folder should contain `LittleRedCar.dll`, `manifest.json`, and `assets/car.png`. Do not put the ZIP itself in `Mods`, or leave an extra nested `LittleRedCar` folder inside it. No Content Patcher or other mod is required.

**Tested:** Windows PC, Stardew Valley **1.6.15**, SMAPI **4.5.2**. The mod requires SMAPI 4.5.2 or newer. Other game versions and platforms have not been validated.

## Controls

| Action | Control |
| --- | --- |
| Call or recall the car outdoors | **V** |
| Get in or out beside the car | **Right-click / normal action button** |
| Drive | Your normal movement controls |

The car uses horse speed, collision, and map travel. It needs no stable, fuel, money, or crafting. It stays parked when you get out; V recalls the same car to a nearby clear space. Normal horse restrictions apply, including narrow paths and entering buildings.

The car is removed before saving. Call it again the next day. Existing horses and their stable/ownership links are unchanged.

To change the key, close the game and edit `SummonKey` in this mod's generated `config.json` to a [SMAPI button name](https://stardewvalleywiki.com/Modding:Player_Guide/Key_Bindings). The SMAPI console command `littlecar` also calls the car.

## Compatibility and removal

Solo play is the primary target. Online host control is implemented but **multiplayer has not been playtested**. Every player needs this mod installed to see the car; only the host can summon or drive it. Mixed installations are unsupported. **Split-screen is disabled.** Mods that replace horse or farmer rendering may conflict.

To uninstall, close Stardew Valley and remove `Mods/LittleRedCar`. This mod introduces no custom item or building, and its temporary car is removed during saving.

## Build from source

Install a .NET SDK that can build `net6.0` and run the `net8.0` placement tests; .NET SDK 8 was used for this release. You need your own installed copy of Stardew Valley with SMAPI.

From the repository root in PowerShell, set `GamePath` to the directory containing your game's DLLs:

```powershell
.\build.ps1 -GamePath 'C:\path\to\Stardew Valley'
```

The script copies only the required local reference DLLs into ignored `.build-refs`, builds the release, and runs six placement tests. Copying references avoids protected Xbox executable probes during MSBuild. **Do not redistribute the game or SMAPI reference DLLs.**

The runtime payload is:

```text
LittleRedCar/
  LittleRedCar.dll
  manifest.json
  assets/
    car.png
```

Those files are generated under `bin/Release/net6.0`. Include `LICENSE` when redistributing the mod. The standalone placement tests can be run with:

```powershell
dotnet run --project tests/PlacementTests.csproj
```

`art/generate_car.py` regenerates the original pixel-art atlas and preview using Python with Pillow. Columns are Down, Right, Up, Left; rows are parked and two rolling frames. See [implementation notes](docs/implementation.md) and [verification](docs/verification.md) for behavior and tested limits.

## Credits and license

Created by Luke Elston with AI-assisted coding. Original mod code and car art are released under the [MIT License](LICENSE). Implementation was informed by Pathoschild's [Tractor Mod](https://github.com/Pathoschild/StardewMods/tree/develop/TractorMod) and checked against installed game assemblies. No game assets or game DLLs are included.

This is an unofficial Stardew Valley mod, not affiliated with or endorsed by ConcernedApe.

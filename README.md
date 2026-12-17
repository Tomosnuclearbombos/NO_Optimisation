# PTA Optimisation and Fixes Pack

A fork of [NO Optimisation](https://github.com/Appulcake/NO_Optimisation) by Appulcake, brought up to Nuclear Option 0.35 (Unity 6), with [SoundLimit](https://github.com/Tomosnuclearbombos/nuclear-option-soundlimit) built in. MIT licence, same as the original.

Use one or the other: with NO Optimisation also installed, this one does not load.

## What it does in your game
- **Sound limit**: 255 sounds at once instead of 64, and 1024 tracked instead of 512. If SoundLimit is installed on its own, this part leaves it to that.
- **Distant units**: planes, vehicles and ships more than 15 km away are not drawn or animated. Your targets and the unit you follow always are.
- **Distant bullets**: fewer of other people's bullets are drawn far away. It only changes what you see.
- **Map**: icons outside the small map are not drawn, and objective markers on it update twice a second.
- **Liveries**: workshop liveries saved as RGB24, which freeze the game when someone spawns with one, show the default paint instead.
- **Turrets**: your game stops searching for targets for other units' turrets, which only the server needs.
- **Missiles**: cruise missiles and shells do less work per tick.
- **Flat HUD**: marker updates are spread out. The 3D HUD of 0.35 does not need it.

## On a dedicated server
- The server skips sounds, smoke, sparks, decals and animations nobody sees.
- This part has only been checked offline, not on a running server.

## Install with NOMM

[NOMM, the Nuclear Option Mod Manager](https://github.com/Combat787/NuclearOptionModManager/releases/latest): search for PTA Optimisation and Fixes Pack and press install. It appears there once NOMM's list has taken it in.

## Install by hand

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64, tested with 5.4.23.5) in your Nuclear Option folder and start the game once.
2. Download `PTA_Optimisation.zip` from the [latest release](https://github.com/Tomosnuclearbombos/pta-optimisation-and-fixes-pack/releases/latest) and unzip it into `BepInEx/plugins/`.
3. Remove NO Optimisation, and SoundLimit if you want the built in sound limit, then start the game. `BepInEx/LogOutput.log` shows `10 of 10 parts on, 26 game methods hooked`.

On Linux with Proton, add `WINEDLLOVERRIDES="winhttp=n,b" %command%` to the game's Steam launch options so BepInEx loads.

Settings are in `BepInEx/config/tomo.optimisation.cfg`, and every part can be switched off.

## What changed from NO Optimisation
- Dropped, because the game does it since 0.35: skipping scenery in target searches, switching off distant engine sounds, starting the laser clear of its own plane.
- Dropped copies of the game's own laser, flare, gun heat, fire and blast code. The game's 0.35 code runs and only the visuals are taken off.
- A livery that can't be checked is loaded as normal instead of being hidden.
- Missile code matched to 0.35 (water, terrain avoidance, air density).

## Build
Put the game's `Managed` DLLs plus `BepInEx.dll` and `0Harmony.dll` into a `libs` folder next to this file, then run `dotnet build NO_OPT/PTA_Optimisation.csproj -c Release`.

## A note on AI
AI was used to port the mod to 0.35 and to write the docs here.

## Credits
NO Optimisation is by Appulcake ([licence](LICENSE)). AssetsTools.NET is by nesrak1 ([licence](THIRD-PARTY.txt)).

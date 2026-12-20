# PTA Optimisation and Fixes Pack

A fork of [NO Optimisation](https://github.com/Appulcake/NO_Optimisation) by Appulcake, brought up to Nuclear Option 0.35 (Unity 6), with [SoundLimit](https://github.com/Tomosnuclearbombos/nuclear-option-soundlimit) built in. MIT licence, same as the original.

Version 2.0 adds its own parts on top: presets, an FPS test, Auto FPS and an in-game settings menu, plus lighter effects, target camera, wrecks and sound.

Use one or the other: with NO Optimisation also installed, this one does not load.

## New in 2.0
- **In-game settings menu**: press F1 with [BepInEx ConfigurationManager](https://github.com/BepInEx/BepInEx.ConfigurationManager/releases/latest) installed. Settings are in numbered sections with sliders and buttons.
- **Presets**: Looks first, Balanced and Potato. Balanced and Potato also set the game's own shadows and lights, Potato also clouds, grass, trees and smoothing; Looks first puts your graphics back.
- **FPS test**: 60 seconds switching the mod on and off, then both results on screen and in `BepInEx/PTA_Optimisation_fps.txt`. An on-screen FPS readout too.
- **Auto FPS**: set a target and, while frames are below it, distances and effects are pulled in step by step, then let out again.
- **Target camera**: the target screen is redrawn 30 times a second instead of every frame, and sees 40 km instead of 60 (a target further away is still drawn).
- **Effects**: less smoke, dust, mushroom cloud particles and blast and flare light in the distance, and a limit on scorch marks.
- **Wrecks**: old wrecks far from you are not drawn. They stay solid and show again up close.
- **Zoom-aware distances**: zooming in pushes every distance out, so what you look at stays drawn. Planes, ships and ground vehicles each have their own distance.
- **Sound order**: when sounds are dropped, distant ones go first.
- **Paint jobs**: your subscribed workshop liveries are checked in the background when a mission starts, so a spawn doesn't wait.
- **Map grouping** (off by default): crowded ground and ship icons on the big map become one icon with a count.

## What it does in your game
- **Sound limit**: 255 sounds at once instead of 64, and 1024 tracked instead of 512. If SoundLimit is installed on its own, this part leaves it to that.
- **Distant units**: planes, vehicles and ships more than 15 km away are not drawn or animated. Your targets and the unit you follow always are.
- **Distant bullets**: fewer of other people's bullets are drawn far away. It only changes what you see.
- **Map**: icons outside the small map are not drawn, and objective markers on it update twice a second.
- **Liveries**: workshop liveries saved as RGB24, which freeze the game when someone spawns with one, show the default paint instead.
- **Turrets**: your game stops searching for targets for other units' turrets, which only the server needs.
- **Missiles**: cruise missiles and shells do less work per tick.
- **Flat HUD**: marker updates are spread out. The 3D HUD of 0.35 does not need it.
- Everything in New in 2.0 above.

## On a dedicated server
- The server skips sounds, smoke, sparks, decals and animations nobody sees.
- This part has only been checked offline, not on a running server.

## Install with NOMM

[NOMM, the Nuclear Option Mod Manager](https://github.com/Combat787/NuclearOptionModManager/releases/latest): search for PTA Optimisation and Fixes Pack and press install. It appears there once NOMM's list has taken it in.

## Install by hand

1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64, tested with 5.4.23.5) in your Nuclear Option folder and start the game once.
2. Download `PTA_Optimisation.zip` from the [latest release](https://github.com/Tomosnuclearbombos/pta-optimisation-and-fixes-pack/releases/latest) and unzip it into `BepInEx/plugins/`.
3. Remove NO Optimisation, and SoundLimit if you want the built in sound limit, then start the game. `BepInEx/LogOutput.log` shows `14 of 15 parts on, 39 game methods hooked` (15 of 15 with map grouping on).

On Linux with Proton, add `WINEDLLOVERRIDES="winhttp=n,b" %command%` to the game's Steam launch options so BepInEx loads.

For the F1 settings menu, also unzip [BepInEx ConfigurationManager](https://github.com/BepInEx/BepInEx.ConfigurationManager/releases/latest) (the BepInEx 5 zip) into the Nuclear Option folder. Without it the settings are in `BepInEx/config/tomo.optimisation.cfg`. Every part can be switched off.

## What changed from NO Optimisation
- Dropped, because the game does it since 0.35: skipping scenery in target searches, switching off distant engine sounds, starting the laser clear of its own plane.
- Dropped copies of the game's own laser, flare, gun heat, fire and blast code. The game's 0.35 code runs and only the visuals are taken off.
- A livery that can't be checked is loaded as normal instead of being hidden.
- Missile code matched to 0.35 (water, terrain avoidance, air density).

## Build
Put the game's `Managed` DLLs plus `BepInEx.dll` and `0Harmony.dll` into a `libs` folder next to this file, then run `dotnet build NO_OPT/PTA_Optimisation.csproj -c Release`.

## A note on AI
AI was used to port the mod to 0.35, to write the 2.0 parts and to write the docs here.

## Credits
NO Optimisation is by Appulcake ([licence](LICENSE)). AssetsTools.NET is by nesrak1 ([licence](THIRD-PARTY.txt)).

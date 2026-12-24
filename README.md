# NO Optimisation: 0.35 community update

[NO Optimisation](https://github.com/Appulcake/NO_Optimisation) is **Appulcake's** mod. This repository is an unofficial community update that keeps it working on Nuclear Option 0.35 (Unity 6) until Appulcake updates their own. All credit for the mod goes to Appulcake; it stays under Appulcake's MIT licence ([LICENSE](LICENSE)).

This is not the PTA Optimisation and Fixes Pack. That is a separate mod, written from scratch, at [Tomosnuclearbombos/pta-optimisation-and-fixes-pack](https://github.com/Tomosnuclearbombos/pta-optimisation-and-fixes-pack). From its version 2.5 the two can be installed together.

## What the 0.35 update changed
- Built against the game 0.35 files, and every hooked game method matched to 0.35.
- Dropped what the game does itself since 0.35: skipping scenery in target searches, switching off distant engine sounds, starting the laser clear of its own plane.
- Dropped copies of the game's own laser, flare, gun heat, fire and blast code. The game's 0.35 code runs and only the visuals are taken off.
- A livery that can't be checked is loaded as normal instead of being hidden.
- Missile code matched to 0.35 (water, terrain avoidance, air density).
- It keeps Appulcake's plugin id, `Apul.NO_Optimisation`, so it replaces the original rather than running next to it.

## Install by hand
1. Install [BepInEx 5](https://github.com/BepInEx/BepInEx/releases) (x64) in your Nuclear Option folder and start the game once.
2. Download the zip from the [releases](https://github.com/Tomosnuclearbombos/NO_Optimisation/releases) and unzip it into `BepInEx/plugins/`, in place of the original NO Optimisation.
3. On Linux with Proton, add `WINEDLLOVERRIDES="winhttp=n,b" %command%` to the game's Steam launch options.

It is not listed on NOMM without Appulcake's approval.

## Build
Put the game's `Managed` DLLs plus `BepInEx.dll` and `0Harmony.dll` into a `libs` folder next to this file, then run `dotnet build NO_OPT/NO_Optimisation.csproj -c Release`.

## A note on AI
AI was used to port the mod to 0.35 and to write the docs here.

## Credits
NO Optimisation is by Appulcake ([licence](LICENSE)). AssetsTools.NET is by nesrak1 ([licence](THIRD-PARTY.txt)).

# PTA Optimisation

A fork of [NO Optimisation](https://github.com/Appulcake/NO_Optimisation) by Appulcake, brought up to Nuclear Option 0.35 (Unity 6), with [SoundLimit](https://github.com/Tomosnuclearbombos/nuclear-option-soundlimit) built in. MIT licence, same as the original.

Use one or the other: with NO Optimisation also installed, this one does not load.

## What it does in your game
- **Sound limit**: 255 sounds at once instead of 64, and 1024 tracked instead of 512. If SoundLimit is installed on its own, this part leaves it to that.
- **Distant units**: planes, vehicles and ships more than 15 km away are not drawn or animated. Your targets and the unit you follow always are.
- **Distant bullets**: fewer of other people's bullets are drawn far away. It only changes what you see.
- **Map**: icons outside the small map are not drawn, and objective markers on it update twice a second.
- **Liveries**: workshop liveries saved as RGB24, which freeze the game when someone spawns with one, show the default paint instead.
- **Turrets**: your game stops searching for targets for other units' turrets, which only the server needs.
- **Flat HUD**: marker updates are spread out. The 3D HUD of 0.35 does not need it.

## On a host or a dedicated server
- Cruise missiles and shells do less work per tick.
- A dedicated server skips sounds, smoke, sparks, decals and animations nobody sees.

Settings are in `BepInEx/config/tomo.optimisation.cfg`, and every part can be switched off.

## What changed from NO Optimisation
- Dropped, because the game does it since 0.35: skipping scenery in target searches, switching off distant engine sounds, starting the laser clear of its own plane.
- Dropped copies of the game's own laser, flare, gun heat, fire and blast code. The game's 0.35 code runs and only the visuals are taken off.
- A livery that can't be checked is loaded as normal instead of being hidden.
- Missile code matched to 0.35 (water, terrain avoidance, air density).

## Building
`dotnet build NO_OPT/PTA_Optimisation.csproj -c Release -p:Game_Path=<folder>`, where the folder holds the game's `Managed` DLLs plus `BepInEx.dll` and `0Harmony.dll`. Put `PTA_Optimisation.dll` and `AssetsTools.NET.dll` together in `BepInEx/plugins/PTA_Optimisation/`.

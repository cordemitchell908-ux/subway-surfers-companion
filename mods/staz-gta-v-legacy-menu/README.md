# STAZ GTA V Legacy Mod Menu

**A customizable single-player Story Mode menu for GTA V Legacy on Windows PC.** Built as a ScriptHookVDotNet v3 C# script, with player options, vehicle tools, world settings, and non-graphic ambient NPC reactions.

> **Game version:** GTA V Legacy. This source script is not advertised as compatible with GTA V Enhanced or GTA Online.

## What's included

| Menu section | Included features |
| --- | --- |
| Player | Invincibility, super jump, sprint boost |
| Vehicles | Spawn Comet, Sultan, Banshee, Buffalo, or Elegy; custom purple/black colors; STAZ plate; repair and clean; vehicle invincibility |
| World | Cycle weather presets; set noon or midnight |
| NPC reactions | Trigger nearby ambient pedestrians to flee in panic; limited to 12 pedestrians per activation with a cooldown |

**NPC behavior note:** This version includes a basic flee reaction only. It does not currently implement blood, wound effects, screaming audio, weapon muzzle effects, or recoil features. The description is kept accurate to what the published source actually contains.

## Controls
- **F5**: Open/close menu
- **Up/Down**: Navigate
- **Enter**: Activate selected item
- **Backspace**: Close menu

## Installation
1. Back up your GTA V Legacy game folder and existing mods.
2. Install Script Hook V and ScriptHookVDotNet by following their official instructions.
3. Make sure the ScriptHookVDotNet version matches your installed game build.
4. Create a folder named `scripts` beside `GTA5.exe`, if it does not exist.
5. Copy `StazLegacyMenu.3.cs` into the `scripts` folder.
6. Start Story Mode and press **F5**.

## Requirements
- GTA V Legacy on Windows PC
- Script Hook V
- ScriptHookVDotNet v3 runtime and matching loader/DLL set
- .NET Framework 4.8 or later and supported Microsoft Visual C++ runtime

## Project status
This repository publishes the C# source and installation notes. The source has not been compiled or launched in GTA V in this environment, so in-game compatibility is not yet verified. No third-party loader binaries are included.

## Official documentation
- [ScriptHookVDotNet user guides](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/User-Guides)
- [ScriptHookVDotNet getting started](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/Getting-Started)

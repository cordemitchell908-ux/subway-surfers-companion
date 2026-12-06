# STAZ: Make Los Santos Feel Alive

**STAZ is a GTA V Legacy Story Mode mod menu focused on more believable NPC behavior and a more immersive game world.** The goal is to make the game world feel less scripted through natural ambient reactions and useful single-player customization.

> **Platform:** GTA V Legacy on Windows PC · **Mode:** Single-player Story Mode only · **Status:** Early source release

## What's working in this source version

| Menu section | Current implementation |
| --- | --- |
| Player | Invincibility, super jump, sprint boost |
| Money | Set the active Story Mode protagonist's cash to the maximum supported integer value |
| Vehicles | Spawn Comet, Sultan, Banshee, Buffalo, or Elegy; custom purple/black colors; STAZ plate; repair/clean; vehicle invincibility |
| World | Cycle weather presets; set noon or midnight |
| NPCs | Basic nearby pedestrian flee reaction, up to 12 pedestrians per activation with a cooldown |

**Money note:** The new option sets the active protagonist's Story Mode cash to the maximum value supported by the game's integer stat. It is a one-time set action, not a continuously enforced infinite-money mode. ScriptHookVDotNet's `Player.Money` property supports Michael, Franklin, and Trevor.

## STAZ direction

The project aims to expand ambient NPC realism with more varied, non-graphic reactions and crowd behavior. Additional NPC voice reactions and recovery animations are future ideas, not current features.

## Planned work

The following are **not implemented or verified** in this source version: expanded NPC voice reactions, additional reaction and recovery animations, and broader presentation improvements. This README describes the current code accurately and does not promise unfinished features.

## Controls
- **F5**: Open/close menu
- **Up/Down**: Navigate
- **Enter**: Activate selected item
- **Backspace**: Close menu

## Installation
1. Back up your GTA V Legacy game folder and existing mods.
2. Install Script Hook V and ScriptHookVDotNet using their official instructions.
3. Make sure ScriptHookVDotNet matches your installed game build.
4. Create a folder named `scripts` beside `GTA5.exe`, if it does not exist.
5. Copy `StazLegacyMenu.3.cs` into the `scripts` folder.
6. Start Story Mode and press **F5**.

## Requirements
- GTA V Legacy on Windows PC
- Script Hook V
- ScriptHookVDotNet v3 runtime and matching loader/DLL set
- .NET Framework 4.8 or later and supported Microsoft Visual C++ runtime

## Project status
This repository contains the C# source and installation notes. The source has not been compiled or launched in GTA V in this environment, so in-game compatibility is not yet verified. No third-party loader binaries are included.

## Official documentation
- [ScriptHookVDotNet user guides](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/User-Guides)
- [ScriptHookVDotNet getting started](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/Getting-Started)

# STAZ: Make Los Santos Feel Alive

**STAZ is a GTA V Legacy Story Mode menu focused on a more responsive world, useful single-player options, and a recognizable purple-and-black interface.**

> **Platform:** GTA V Legacy on Windows PC · **Mode:** Single-player Story Mode only · **Status:** Expanded source build, not yet runtime-tested

## Features in the current source

| Section | Included |
| --- | --- |
| Player | Invincibility, super jump, sprint boost |
| Money | Set the active Story Mode protagonist's cash to the maximum supported integer value |
| Vehicles | Spawn Comet, Sultan, Banshee, Buffalo, or Elegy; purple/black custom colors; STAZ plate; repair/clean; vehicle invincibility |
| World | Cycle weather presets; set noon or midnight |
| NPC reactions | Manual nearby crowd flee reaction; optional flee response when the player fires; one frightened ambient voice cue per reaction |
| Presentation | Purple/black menu panel, highlighted selection row, toggle states, optional subtle camera feedback while firing |

### NPC behavior
- **Crowd flee reaction:** sends up to 12 nearby ambient pedestrians fleeing for a short period.
- **Panic on gunfire:** optional automatic nearby-pedestrian flee response, with a cooldown to prevent constant retriggering.
- **Voice cue:** one ambient frightened speech cue is played per crowd reaction to avoid overlapping a crowd full of voices.
- These are non-graphic game-world reactions. No blood or injury effects are included.

### Camera feedback
The optional camera setting adds a very subtle, rate-limited gameplay camera shake while the player fires. It is a cosmetic in-game effect, not a real-world weapon guide. Turn it off in the menu if you prefer a steady camera.

### Money note
The cash option sets the active protagonist's Story Mode cash to the maximum value supported by the game's integer stat. It is a one-time set action, not a continuously enforced infinite-money mode. It does not affect GTA Online.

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

## Verification status
This repository contains source code and installation notes. The updated source has **not** been compiled or launched in GTA V in this environment, so API compatibility and in-game behavior still need verification on a GTA V Legacy installation. In particular, native speech and camera feedback can vary with game/runtime versions. No third-party loader binaries are included.

## Official documentation
- [ScriptHookVDotNet user guides](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/User-Guides)
- [ScriptHookVDotNet getting started](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/Getting-Started)

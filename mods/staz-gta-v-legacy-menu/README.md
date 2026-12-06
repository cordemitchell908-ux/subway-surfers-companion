# STAZ: Make Los Santos Feel Alive

**STAZ is a GTA V Legacy Story Mode menu focused on a more responsive world, useful single-player options, and a recognizable purple-and-black interface.**

> **Platform:** GTA V Legacy on Windows PC · **Mode:** Single-player Story Mode only · **Status:** Expanded source build, not yet runtime-tested

## Features in the current source

| Section | Included |
| --- | --- |
| Player | Invincibility, super jump, sprint boost, restore health and armor, clear wanted level |
| Money | Set the active Story Mode protagonist's cash to the maximum supported integer value |
| Vehicles | Spawn Comet, Sultan, Banshee, Buffalo, or Elegy; purple/black custom colors; STAZ plate; repair/clean; vehicle invincibility |
| World | Cycle weather presets; set noon or midnight |
| NPC reactions | Manual nearby crowd flee reaction; optional ambient frightened voice cue |
| Interface | Purple/black menu panel, highlighted selection row, toggle states, compact build label |

### NPC behavior
- **Crowd flee reaction:** sends up to 12 nearby ambient pedestrians fleeing for a short period.
- **Voice reactions:** optional ambient frightened speech cue, with one voice cue per crowd event to avoid stacking several voices.
- These are non-graphic game-world reactions. No blood or injury effects are included.

### Money note
The cash option sets the active protagonist's Story Mode cash to the maximum value supported by the game's integer stat. It is a one-time set action, not a continuously enforced infinite-money mode. It does not affect GTA Online.

## Controls
- **F5**: Open/close menu
- **Up/Down**: Navigate
- **Enter**: Activate selected item
- **Backspace**: Close menu

The player section also includes instant health/armor restoration and a Story Mode wanted-level clear option.

## Installation
1. Back up your GTA V Legacy game folder and existing mods.
2. Install Script Hook V and ScriptHookVDotNet using their official instructions.
3. Make sure ScriptHookVDotNet matches your installed game build.
4. Create a folder named `scripts` beside `GTA5.exe`, if it does not exist.
5. Copy `StazLegacyMenu.3.cs` into the `scripts` folder.
6. Start Story Mode and press **F5**.

## Contact
Want to ask a question or talk about STAZ? Find me here:

- **Discord:** `@zxxscar`
- **YouTube:** [@Killuaxu](https://www.youtube.com/@Killuaxu)
- **Instagram:** [@zxxcorde](https://www.instagram.com/zxxcorde/)

For your safety, keep conversations about the mod public when possible and don't share passwords, personal details, or private account information.

## Requirements
- GTA V Legacy on Windows PC
- Script Hook V
- ScriptHookVDotNet v3 runtime and matching loader/DLL set
- .NET Framework 4.8 or later and supported Microsoft Visual C++ runtime

## Verification status
This repository contains source code and installation notes. The updated source has **not** been compiled or launched in GTA V in this environment, so API compatibility and in-game behavior still need verification on a GTA V Legacy installation. Native ambient speech and the vehicle customization properties should be checked against the installed ScriptHookVDotNet/game build. No third-party loader binaries are included.

## Official documentation
- [ScriptHookVDotNet user guides](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/User-Guides)
- [ScriptHookVDotNet getting started](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/Getting-Started)

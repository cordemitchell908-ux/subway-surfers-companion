# STAZ: Make Los Santos Feel Alive

**STAZ is a GTA V Legacy Story Mode menu focused on a more responsive world, useful single-player options, and a recognizable purple-and-black interface.**

> **Platform:** GTA V Legacy on Windows PC · **Mode:** Single-player Story Mode only · **Status:** Source installer package configured; in-game testing still required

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

## Install

The Windows package workflow compiles the menu into `scripts/StazLegacyMenu.dll` and includes the `.3.cs` source as a fallback, along with the installer and instructions.

1. Back up your GTA V Legacy folder and existing mods.
2. Install compatible Script Hook V and ScriptHookVDotNet v3 using their official instructions.
3. Download the latest **STAZ-Legacy-Menu** artifact from the repository's Actions page.
4. Extract the ZIP.
5. Run `INSTALL-STAZ.ps1` and enter the GTA V Legacy folder containing `GTA5.exe`.
6. Start Story Mode and press **F5**.

The installer copies the compiled `scripts/StazLegacyMenu.dll` into the game's `scripts` folder. If the DLL is absent, it falls back to `StazLegacyMenu.3.cs`. The package does not bundle third-party loader files.

## Contact
Want to ask a question or talk about STAZ? Find me here:

- **Discord:** `@zxxscar`
- **YouTube:** [@Killuaxu](https://www.youtube.com/@Killuaxu)
- **Instagram:** [@zxxcorde](https://www.instagram.com/zxxcorde/)

For your safety, keep conversations about the mod public when possible and don't share passwords, personal details, or private account information.

## Requirements
- GTA V Legacy on Windows PC
- Script Hook V
- Latest compatible ScriptHookVDotNet v3 runtime and matching loader/DLL set (use the latest v3.7.0 nightly for current GTA V builds; stable v3.6.0 is incompatible with game builds 1.0.3258.0 and later)
- .NET Framework 4.8 or later and supported Microsoft Visual C++ runtime

## Verification status
The Windows workflow compiles the .NET Framework 4.8 DLL, assembles the installer package, and uploads it as a GitHub Actions artifact. A successful compile confirms the source builds against the ScriptHookVDotNet v3.6.0 API package. It does not prove in-game behavior. The compiled DLL and `.3.cs` fallback both still need testing on a GTA V Legacy installation. No third-party loader binaries are included.

## Official documentation
- [ScriptHookVDotNet user guides](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/User-Guides)
- [ScriptHookVDotNet nightly releases](https://github.com/scripthookvdotnet/scripthookvdotnet-nightly/releases)
- [ScriptHookVDotNet getting started](https://github.com/scripthookvdotnet/scripthookvdotnet/wiki/Getting-Started)


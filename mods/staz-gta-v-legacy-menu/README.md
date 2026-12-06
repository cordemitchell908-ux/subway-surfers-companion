# STAZ: Make Los Santos Feel Alive

**STAZ is a GTA V Legacy Story Mode mod menu focused on more believable NPC behavior and a more immersive game world.** The goal is to make encounters feel less scripted through natural reactions, crowd behavior, and improved visual feedback.

> **Platform:** GTA V Legacy on Windows PC · **Mode:** Single-player Story Mode only · **Status:** Early source release

## The STAZ experience

### NPC realism
- More varied, natural NPC reactions to nearby events
- Panic, fleeing, and crowd reactions
- Planned: additional non-graphic reaction animations, voice reactions, and more convincing falls and recovery behavior

### Weapon presentation
- Planned: more noticeable, cosmetic weapon recoil
- Planned: improved muzzle-flash and firing visual effects
- Focused on presentation and game feel, not real-world weapon instruction

### Player, vehicles, and world
- Player invincibility, super jump, and sprint boost
- Spawn Comet, Sultan, Banshee, Buffalo, or Elegy
- Purple/black custom vehicle colors and STAZ plate
- Repair and clean current vehicle
- Current vehicle invincibility
- Cycle weather presets and set noon or midnight

## What's working in this source version

| Menu section | Current implementation |
| --- | --- |
| Player | Invincibility, super jump, sprint boost |
| Vehicles | Vehicle selection and spawning, custom colors, STAZ plate, repair/clean, vehicle invincibility |
| World | Weather presets, noon, midnight |
| NPCs | Basic nearby pedestrian flee reaction, up to 12 pedestrians per activation with a cooldown |

## Development roadmap

The following are **planned, not yet implemented or verified**: expanded NPC voice reactions, more varied non-graphic reaction and recovery animations, cosmetic weapon recoil, and enhanced muzzle-flash visuals. The current source does not include these features yet. STAZ does not advertise blood or graphic wound effects.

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

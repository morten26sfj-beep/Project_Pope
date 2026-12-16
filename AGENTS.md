# HolyPope - Project Instructions

## Project Overview

This is a Slay the Spire 2 character mod called HolyPope.

The project is written in C# using Godot 4.5.1 Mono, .NET 10 and BaseLib.

Development environment: Linux.

Project location:
`/home/tindeland/Documents/Project_Pope`

## Build Commands

Build:
`dotnet build`

Publish:
`dotnet publish`

The mod is published to the Slay the Spire 2 mods directory.

Always verify that the build succeeds after making changes.

## Important Development Rules

1. Never assume an API exists. Inspect the actual game assemblies or decompiled source first.
2. Prefer existing game implementations as references.
3. Do not rewrite working systems unnecessarily.
4. Make small, incremental changes.
5. Explain what a change does before implementing complicated systems.
6. Do not remove existing functionality when adding new features.
7. Always preserve working code unless a change is explicitly required.
8. Do not generate artwork. Existing artwork is already available.

## Current Project Status

### Character

- Holy Pope character implemented.
- Starting deck implemented.
- HolyPopeBible starting relic implemented.

### Powers

- HolyPower
- UnholyPower
- AltarBoyPersistencePower

### Altar Boy System

Altar Boys are summoned companions.

Verified working:

- Summoning Altar Boys.
- Maximum of three living Altar Boys.
- Resurrection of previously defeated Altar Boys.
- Health bars.
- Custom positioning and visuals.
- Persistence after death.
- Damage sharing between multiple Altar Boys.
- Pope's Block is consumed before damage is redirected.
- Remaining damage is split evenly.
- Uneven damage gives the extra point(s) to the most recently summoned Altar Boy(s); a revived boy keeps his original place.
- Overflow from any Altar Boy killed by his share goes to the Pope's HP.
- Dead Altar Boys are excluded from damage sharing.
- A surviving Altar Boy receives all redirected damage.

**IMPORTANT:**
The damage-sharing system has been tested in-game and works.
Do not rewrite or modify it unless explicitly requested.

Relevant files:

- AltarBoy.cs
- AltarBoyDamageSharingPatch.cs
- AltarBoyHealthBarPatch.cs
- AltarBoyPositionPatch.cs

## Current Development Priorities

1. Expand the card pool.
2. Prevent shop crashes caused by insufficient available cards.
3. Add new Holy and Unholy cards.
4. Update localization JSON files alongside new cards.
5. Test cards in-game.
6. Continue developing relics and character synergies.

## Localization

Localization files are located in:

`HolyPope/localization/eng/`

Relevant files:

- cards.json
- powers.json
- relics.json
- monsters.json
- characters.json

Always add the necessary localization entries when creating new content.

Check JSON syntax carefully, especially trailing commas.

## Working Style

Work collaboratively and incrementally.

When implementing new features:

1. Inspect the relevant existing code.
2. Explain the proposed implementation.
3. Make the changes.
4. Run dotnet build.
5. Report errors clearly.
6. Do not proceed to unrelated changes until the current feature builds successfully.

The developer is still learning the game's modding APIs.
Prefer complete, ready-to-use code and clear instructions over unexplained code fragments.

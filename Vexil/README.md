# Vexil

Vexil is a combat marker module for V Rising servers, built with `VAutomationCore`.

## Description
- Global combat marker plugin for tracking and displaying combat state to players.
- Provides visual indicators for combat status and events.

## Quick Commands
```powershell
# Build
dotnet build Vexil/Vexil.csproj -c Release --nologo

# Deploy (copies DLL to configured BepInEx plugins path)
dotnet build Vexil/Vexil.csproj -c Release --nologo --no-restore /p:DeployToServer=true
```

## Features
- Global combat state tracking
- Combat marker display system
- Integration with VAutomationCore lifecycle events

## Services
- `GlobalCombatMarkerService`

## User GUIDs
- Use player `platformId`/GUID values for user-specific marker operations.
- Core alias helper: `.jobs alias user <alias> [platformId]`.

## Community
- Join the V Rising Mods Community on Discord: [V Rising Mods Discord](https://discord.gg/68JZU5zaq7)
- Need ownership support? Visit: [Ownership Support Discord](https://discord.gg/Se4wU3s6md)

## Contributors
Special thanks to our contributors:
1. coyoteq1

# Bluelock

Bluelock is the zone/gameplay module built on top of `VAutomationCore` for V Rising servers.

## Description
- Zone runtime plugin for detection, transitions, templates, arena flows, and operator commands.
- Provides arena management with kits, boss spawning, glow borders, and player tagging.

## Quick Commands
```powershell
# Build
dotnet build Bluelock/VAutoZone.csproj -c Release --nologo

# Deploy (copies DLL to configured BepInEx plugins path)
dotnet build Bluelock/VAutoZone.csproj -c Release --nologo --no-restore /p:DeployToServer=true
```

## Commands

### Zone Commands (`zone`, `z`)
- `zone list` - List all configured zones
- `zone create <id> <x> <y> <radius>` - Create a new zone
- `zone remove <id>` - Remove a zone
- `zone center <id>` - Update zone center to your position
- `zone enable|disable <id>` - Toggle zone active state
- `zone reload` - Reload zone configuration

### Arena Commands (`arena`, `ar`)
- `arena list` - List all arenas
- `arena create <zoneId>` - Create arena in zone
- `arena remove <arenaId>` - Remove arena

### Match Commands (`match`, `m`)
- `match start <zoneId>` - Start match in zone
- `match stop <zoneId>` - Stop match in zone

### Spawn Commands (`spawn`, `sp`)
- `spawn boss <prefabName>` - Spawn a boss by prefab name
- `spawn vblood <vbloodName>` - Spawn a VBlood by name

### Template Commands (`template`, `tm`)
- `template list` - List available templates
- `template apply <templateId>` - Apply template to your position

### Tag Commands (`tag`)
- `tag set <tagName>` - Set player tag
- `tag clear` - Clear player tag

### VBlood Commands (`vblood`, `vb`)
- `vblood unlock <vbloodName>` - Unlock VBlood for player
- `vblood unlockall` - Unlock all VBlooods

### Glow Commands
- `glow list` - List available glow presets
- `glow apply <presetName>` - Apply glow preset
- `glow rotate` - Rotate glow colors

## Configuration Files

### VAuto.Zones.json
Zone definitions with positions, radii, kits, and templates.

### VAuto.Kits.json  
Player kit definitions with loadouts.

### VAuto.ZoneLifecycle.json
Zone lifecycle flows (enter/exit actions).

### bluelock.domain.json
Domain configuration with zone defaults and glow types.

## Services
- `ZoneConfigService` - Zone configuration management
- `ZoneTemplateService` - Template system for zone setup
- `ZoneBossSpawnerService` - Boss spawning in zones
- `StaggeredManifestationService` - Progressive spawning
- `ZonePlayerTagService` - Player tagging system
- `ProcessConfigService` - Config processing
- `GlowTypeManager` - Glow effect management
- `GlowAutoRotationService` - Automatic glow rotation

## Flow Actions

### Available Actions
- `spawnboss` - Spawn a boss entity
- `removeboss` - Remove spawned bosses
- `applybuff` - Apply buff to player
- `removebuff` - Remove buff from player
- `teleport` - Teleport player to location
- `unlockvblood` - Unlock VBlood for player
- `grantitem` - Grant items to player

### Example Flow
```json
{
  "FlowId": "zone.enter.1",
  "ZoneId": "1",
  "OnEnter": [
    { "Action": "spawnboss", "PrefabName": "AlphaWolf" },
    { "Action": "applybuff", "BuffName": "PvPZone" }
  ],
  "OnExit": [
    { "Action": "removeboss" },
    { "Action": "removebuff", "BuffName": "PvPZone" }
  ]
}
```

## User GUIDs
- Use player `platformId`/GUID values for user-scoped operations.
- Alias mapping helper from core: `.jobs alias user <alias> [platformId]`.

## Community
- Join the V Rising Mods Community on Discord: [V Rising Mods Discord](https://discord.gg/68JZU5zaq7)
- Need ownership support? Visit: [Ownership Support Discord](https://discord.gg/Se4wU3s6md)

## Contributors
Special thanks to our contributors:
1. coyoteq1

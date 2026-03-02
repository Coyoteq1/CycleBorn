# CycleBorn

Advanced lifecycle management plugin for V Rising dedicated servers, built on the VAutomationCore framework.

## Overview

CycleBorn provides comprehensive player lifecycle management including:

- **Arena Entry/Exit Orchestration** - Seamless transitions between game zones
- **State Persistence** - Save and restore player progression across sessions
- **Auto-Kit Application** - Automatic equipment loadouts on zone entry
- **Spellbook Integration** - Dynamic spellbook menu support
- **Snapshot System** - Advanced state capture and restore functionality
- **Flow Registry** - Data-driven lifecycle event automation

**1.2.0** - See [CHANGELOG](./CHANGELOG.md) for details.

## Dependencies

- `VampireCommandFramework` >= 0.10.4
- `VAutomationCore` >= 1.2.0

## Installation

1. Install `VAutomationCore` first
2. Place `Cycleborn.dll` in `BepInEx/plugins/`
3. Configure lifecycle flows in `BepInEx/config/VAuto.Lifecycle.json`

## Commands

| Command | Description |
|---------|-------------|
| `.lifecycle status` | Show current lifecycle status |
| `.lifecycle save <name>` | Save current state snapshot |
| `.lifecycle load <name>` | Load saved state snapshot |
| `.lifecycle list` | List saved snapshots |
| `.lifecycle reset` | Reset current cycle |

## Configuration

### Lifecycle Flows

Define automated actions on zone transitions:

```json
{
  "FlowId": "cycleborn.arena.enter",
  "OnEnter": [
    { "Action": "applybuff", "BuffName": "PvPEnabled" },
    { "Action": "unlockspellbook" }
  ],
  "OnExit": [
    { "Action": "removebuff", "BuffName": "PvPEnabled" }
  ]
}
```

### Kit System

Auto-apply equipment on zone entry:

```json
{
  "kits": {
    "PvP": {
      "items": ["Weapon_001", "Armor_Heavy_01"],
      "restoreOnExit": true
    }
  }
}
```

## Architecture

```
CycleBorn/
├── Commands/          # VCF command implementations
├── Configuration/   # Flow and policy configs
├── Services/         # Core lifecycle services
│   └── Lifecycle/    # Arena, snapshot, spellbook handlers
└── Data/            # Prefab and game data
```

## API Integration

CycleBorn exposes lifecycle events via VAutomationCore's event bus:

- `ZoneEnterEvent` - Player enters zone
- `ZoneExitEvent` - Player exits zone  
- `SnapshotSaveEvent` - State saved
- `SnapshotLoadEvent` - State restored

## Community & Support

- **Discord**: [V Rising Mods](https://discord.gg/68JZU5zaq7)
- **Issues**: Report bugs on GitHub

## License

Proprietary - All rights reserved. See [LICENSE](./LICENSE) for details.

## Changelog

### 1.2.0
- Enhanced flow registry system
- Added PostActions pattern support
- Improved snapshot persistence
- New spawnboss flow action

### 1.0.1
- Initial release
- Basic lifecycle management
- Arena integration

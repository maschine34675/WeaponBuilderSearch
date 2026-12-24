# Weapon Builder Search

Adds a live search field to the attachment dropdown in the **Weapon Builder** (Edit Build) and **Weapon Modding** screens.

When a slot has many compatible parts — especially with weapon/content mods — you can filter the list instantly instead of scrolling through dozens of entries.

## Features

- Real-time filtering as you type
- Matches **short name** and **full item name** (localized, case-insensitive)
- Search bar sits below the attachment list — or above it, if you prefer (configurable)
- Only shows when a slot has enough options (configurable minimum)
- Compatible with **[SPTScrollableAttachments](https://github.com/peinwastaken/SPTScrollableAttachments)** (search stays visible inside the scroll viewport)

## Configuration

`BepInEx/config/com.maschine.weaponbuildersearch.cfg`

| Setting | Default | Description |
|---------|---------|-------------|
| `Enabled` | `true` | Enable or disable the mod |
| `MinItemsForSearch` | `6` | Minimum number of attachments before the search field appears |
| `SearchBarPosition` | `BelowAttachments` | Where the search bar is placed relative to the attachment list (`BelowAttachments` or `AboveAttachments`) |

## Installation

1. Extract `maschine-WeaponBuilderSearch.zip` into your SPT folder
2. Start the game

**Client-side only** — no server install required.

## Requirements

- SPT 5.0

The game runs on IL2CPP in SPT 5.0, so this version does not load on SPT 4.x. 2.0.0 is the last version for SPT 4.1.

## Building

Needs the .NET 10 SDK and an SPT 5.0 install that has been started once, so that BepInEx has generated `BepInEx/interop`.

```
dotnet build -c Release -p:TarkovDir="<SPT folder with EscapeFromTarkov.exe>"
```

Every build packs `maschine-WeaponBuilderSearch.zip` next to the project file. Add `-p:DeployToGame=true` to also copy the mod into the SPT folder. Without `TarkovDir`, an `SPT 5` folder two levels up is used.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

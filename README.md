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

Press F12 in the game, or edit `BepInEx/config/com.maschine.WeaponBuilderSearch.cfg`.

| Setting | Key in the file | Default | Description |
|---------|-----------------|---------|-------------|
| Enable Attachment Search | `Enabled` | `true` | Enable or disable the mod. Takes effect after a game restart |
| Minimum Attachments For Search | `MinItemsForSearch` | `6` | Minimum number of attachments before the search field appears |
| Search Field Position | `SearchBarPosition` | `BelowAttachments` | Where the search field is placed relative to the attachment list (`BelowAttachments` or `AboveAttachments`) |

## Installation

1. Drop `maschine-WeaponBuilderSearch.dll` into `BepInEx/plugins/`
2. Start the game

**Client-side only** — no server install required.

## Requirements

- SPT with BepInEx

## SPT version

Version 3.0.0 is for SPT 5.0 and does not run on older versions. For SPT 4.1 use version 2.0.0,
for SPT 4.0 version 1.1.0. Settings and the config file are the same as in 2.0.0.

The source still builds for SPT 4.1 too; only the SPT 5.0 build is released.

## Changelog

See [CHANGELOG.md](CHANGELOG.md).

# Changelog

## [3.0.0]

### Added

- A build for SPT 5.0 (`Spt50/WeaponBuilderSearch50.csproj`). This release is for SPT 5.0 only; on SPT 4.1 use 2.0.0.

### Changed

- The F12 settings menu shows readable names in a fixed order. The keys in the config file are unchanged, so existing settings are kept.

## [2.0.0] - 2026-08-08

### Changed

- Ported to SPT 4.1, no functional changes.

## [1.1.0] - 2026-07-14

### Added

- `SearchBarPosition` config option: place the search bar below (default) or above the attachment list. Works with and without SPTScrollableAttachments.

### Fixed

- Text cursor not appearing in the search field until the dropdown was opened a second time.

## [1.0.0]

### Added

- Initial release: live search field in the attachment dropdown of Edit Build and Weapon Modding.
- Filters by localized short name and full item name (case-insensitive).
- `Enabled` and `MinItemsForSearch` config options.
- Compatibility with SPTScrollableAttachments (search field pinned inside the scroll viewport).

# Changelog

## [3.0.0] - 2026-12-24

### Changed

- Ported to SPT 5.0 (IL2CPP, BepInEx 6, .NET 10). This version does not load on SPT 4.x.
- The release is now a zip that extracts into the SPT folder. The mod sits in `BepInEx/plugins/maschine-WeaponBuilderSearch/`.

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

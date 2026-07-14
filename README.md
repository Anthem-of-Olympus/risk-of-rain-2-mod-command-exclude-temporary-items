# Command Exclude Temporary Items

A Risk of Rain 2 BepInEx plugin that adds an optional artifact:
**"Command: Exclude Temporary Items"**.

When both Artifact of Command and this optional artifact are enabled,
temporary item drops are spawned as normal pickups instead of command choices.

## Build

- Open `CommandExcludeTemporaryItems.csproj` in Visual Studio.
- Build in `Release` configuration.
- Output DLL: `bin\Release\netstandard2.1\CommandExcludeTemporaryItems.dll`

## Install

Copy `CommandExcludeTemporaryItems.dll` into:

`<RoR2 folder>\BepInEx\plugins\`

## Dependencies

Required runtime dependencies:

- `bbepis-BepInExPack`
- `RiskofThunder-R2API_Language`
- `RiskofThunder-R2API_ContentManagement`

If you share this mod manually, make sure your friends have these installed.

## Artifact Icon

The mod artifact icon is set to the same icon sprites used by Artifact of Command.

## Sharing a DLL Release

1. Build Release and locate `CommandExcludeTemporaryItems.dll`.
2. Create a new folder (for example `release/`) and put only the DLL inside.
3. Zip the DLL (optional but recommended).
4. Share the DLL/zip directly with friends, or upload it to a GitHub Release as an asset.

### GitHub Release (DLL-only)

- Push your repo changes to GitHub.
- Open **Releases** -> **Draft a new release**.
- Tag version (example: `v1.0.0`).
- Title (example: `CommandExcludeTemporaryItems v1.0.0`).
- Drag and drop `CommandExcludeTemporaryItems.dll` (or zip containing it).
- Publish release.

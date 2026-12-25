# Replace Asset

Replaces the **file** of an asset with a file from disk. The GUID and `.meta` (import settings, Avatar) stay, so nothing that references the asset has to be rebuilt. For a model this assumes the new file has the **same skeleton**: bone names and hierarchy.

## Steps

1. Checks: not in Play Mode, the asset is a file inside `Assets`, the new file exists and has the same extension.
2. Takes a snapshot of the old model and its takes, and finds the assets that reference it.
3. Backs up the file and `.meta` to `Library/AssetReplaceBackup`.
4. Overwrites the file and reimports it with the old `.meta`.
5. Synchronizes the clip list, takes a new snapshot and shows the report.

If copying or importing fails, the old file is restored.

## Clip list

Unity does not extend a custom clip list (`ModelImporter.clipAnimations`) on its own, so the tool does:

- every take of the file that is missing from the list is added with default settings (a take you removed on purpose comes back);
- a clip whose range matched the old take gets the new range; a trimmed clip is not touched;
- loop, bake and IDs of existing clips are kept;
- clips of takes that disappeared are not deleted;
- an empty list is left empty.

## Report

The report compares the **imported** model, only for model files.

| Difference                                         | Severity |
| -------------------------------------------------- | -------- |
| Hierarchy nodes are missing                        | Error    |
| Animation type changed, or invalid Humanoid Avatar | Error    |
| Clips are missing                                  | Warning  |
| Mesh or material slot count changed                | Warning  |
| Size of the largest mesh changed by more than 5%   | Warning  |
| New nodes or clips, vertex count, resized clips    | Info     |

For other file types there are no structure checks. The report always lists the assets that reference the file.

Differences do not block or undo the replacement; you decide.

## Revert

Only the **last** replacement has a backup; the next one overwrites it. **Revert last replacement** restores the file and `.meta`. For anything older use version control.

## Limits

- One file at a time.
- Only names, counts and size are compared: moved vertices, rotated nodes and edited animation curves are not detected.
- Apart from the clip list nothing is fixed automatically.

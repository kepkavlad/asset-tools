# Reserialize Assets

**Asset Tools > Reserialize Assets** calls `AssetDatabase.ForceReserializeAssets` for the project content. Use it after renaming classes or serialized fields, so that the files on disk match the code before you commit.

## What is rewritten

Files under the search root with the extensions `.prefab`, `.unity`, `.asset`, `.controller` and `.overrideController`.

Unity asks to save modified scenes first. The command does not run in Play Mode.

## Settings

**Edit > Project Settings > Asset Tools**, stored in `ProjectSettings/AssetToolsSettings.asset`. Commit it with your project.

| Setting     | Meaning                                                                         |
| ----------- | ------------------------------------------------------------------------------- |
| Search Root | Folder that is rewritten. Default `Assets`, which includes third-party content. |

## Limits

- Some scenes can stay unchanged.

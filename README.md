# Asset Tools

Editor tools for two chores that are easy to get wrong by hand.

- **Replace Asset** overwrites the file of an asset with a new file from disk. The GUID and `.meta` stay, so prefabs, rigs and controllers keep working, and a report shows what changed.
- **Reserialize Assets** rewrites the assets of your project, so renamed classes and fields are saved after refactoring.

## Requirements

Unity 6000.0 or newer. No other packages. Editor only.

## Installation

Open **Window > Package Manager**, press **+ > Install package from git URL** and enter:

```text
https://github.com/kepkavlad/asset-tools.git#v0.1.0
```

Or add it to `Packages/manifest.json`:

```json
"com.kepkavlad.asset-tools": "https://github.com/kepkavlad/asset-tools.git#v0.1.0"
```

## Quick start

**Replace a model**

1. Right-click the asset in the Project window and choose **Replace From Disk**.
2. Pick the new file with **Browse...** and press **Replace**.
3. Read the report. If something broke, press **Revert last replacement**.

**Reserialize after a refactoring**

1. Open **Edit > Project Settings > Asset Tools** and set **Search Root** to the folder of your own content (default `Assets`).
2. Run **Asset Tools > Reserialize Assets** and commit the changed files.

## Menu

| Command                              | What it does                                                         |
| ------------------------------------ | -------------------------------------------------------------------- |
| **Asset Tools > Replace Asset**      | Opens the replacement window.                                        |
| **Assets > Replace From Disk**       | Opens the window for the selected asset.                             |
| **Asset Tools > Reserialize Assets** | Rewrites prefabs, scenes, assets and controllers in the search root. |

## Documentation

- [Replace Asset](Documentation~/ReplaceAsset.md): how it works, what the report checks, limits.
- [Reserialize](Documentation~/Reserialize.md): settings, what is rewritten, limits.

## Tests

The EditMode tests live in `Tests/Editor`. Unity runs tests of a package installed from git only if it is listed in the `testables` array of your `Packages/manifest.json`:

```json
"testables": [ "com.kepkavlad.asset-tools" ]
```

## License

MIT, see [LICENSE](LICENSE).

# Editor Toolkit

![Unity](https://img.shields.io/badge/Unity-2021.3%2B-000000?logo=unity)
![C#](https://img.shields.io/badge/C%23-9.0-512BD4?logo=dotnet)
![Tests](https://img.shields.io/badge/tests-30%20passing-brightgreen)
![License](https://img.shields.io/badge/license-MIT-blue)

Three small editor tools that solve problems every Unity team hits during production. Everything lives under **Tools → Editor Toolkit**.

| Tool | Problem it solves |
|---|---|
| **Missing Reference Finder** | Deleted scripts and broken object references are silent in the editor and only show up as `NullReferenceException`s at runtime. |
| **Unused Asset Finder** | Build size grows with art, audio and prefabs that nothing uses anymore. |
| **Batch Rename** | Renaming dozens of sprites or scene objects by hand is slow and error-prone. |

## Installation

**Package Manager → + → Add package from git URL…**

```
https://github.com/anhtuanphan917/unity-editor-toolkit.git
```

The package is editor-only and adds nothing to player builds.

## Tools

### Missing Reference Finder

**Tools → Editor Toolkit → Missing Reference Finder**

- **Scan Open Scenes** or **Scan All Prefabs** (with a cancelable progress bar).
- Reports two kinds of issues:
  - **Missing Script**: a component whose script was deleted or renamed without its `.meta`.
  - **Broken Reference**: a serialized field that still points to an object that no longer exists.
- Each result shows the hierarchy path (`Canvas/Shop/BuyButton`), the component and the field, plus a **Select** button.

How it tells "broken" from "empty": a field the user left empty stores no id, while a field whose target was deleted still stores the old id. The scanner checks `objectReferenceValue == null && objectReferenceInstanceIDValue != 0`.

### Unused Asset Finder

**Tools → Editor Toolkit → Unused Asset Finder**

Builds the dependency graph from everything Unity can load at runtime, then lists assets outside it, **sorted by file size** so the biggest wins come first.

Roots that are always treated as used:
- Enabled scenes in Build Settings
- Every asset under a `Resources` folder
- Preloaded assets from Player Settings
- Render pipeline assets from Graphics and Quality settings
- **Keep folders** you add (for Addressables, AssetBundles or anything loaded by path)

Code, shaders, plugins and special folders (`Editor`, `Plugins`, `StreamingAssets`, `Gizmos`) are never reported.

> The tool is **read-only by design**. Static analysis cannot see every way an asset is loaded, so it selects assets for review instead of deleting them.

### Batch Rename

**Tools → Editor Toolkit → Batch Rename**

Works on the current selection, either assets in the Project window or GameObjects in a scene.

- Rules apply in a fixed order: **Find/Replace → Prefix/Suffix → Numbering** (`Enemy_001`, `Enemy_002`…).
- **Live preview** of every new name.
- The Rename button stays disabled while any name is **invalid or duplicated**.
- Scene renames support **Undo**. Asset renames use `AssetDatabase.RenameAsset`, so GUIDs and references are kept.

## Project structure

```
Editor/
├── Common/               Shared helpers (menu path, file size formatting)
├── MissingReferences/    Scanner (logic) + Window (UI)
├── UnusedAssets/         Filter (pure rules) + Finder (AssetDatabase) + Window (UI)
└── BatchRename/          RenameRule (pure logic) + Window (UI)
Tests/Editor/             NUnit edit-mode tests for the pure logic
```

**Logic is separated from UI.** Every tool has a scanner, finder or rule class that does the work and an `EditorWindow` that only draws results. The decision logic (`RenameRule`, `UnusedAssetFilter`, `FileSizeFormatter`) uses no Unity API at all. That makes it unit-testable, and the preview and the real rename run the exact same code.

## Running the tests

1. Add the package to `testables` in `Packages/manifest.json`:
   ```json
   "testables": ["com.anhtuanphan.editor-toolkit"]
   ```
2. **Window → General → Test Runner → EditMode → Run All**.

## Roadmap

- Fix-it actions for missing scripts (remove component with Undo).
- Export the unused asset report to CSV.
- Regex mode for Batch Rename.

## License

[MIT](LICENSE.md) © Phan Anh Tuấn

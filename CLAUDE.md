# Day2eEditor — notes for Claude

A C# .NET 11 WinForms editor for DayZ server files (economy, Expansion mod, file sync),
built from plugins. Repo: `github.com/Shawminator/Day2eEditor` (public), branch `master`.
Wiki: separate clone at `..\Day2eEditor.wiki` (push it on its own).

## Working rules

- **WinForms: always use the designer.** Controls go in `.Designer.cs` /
  `InitializeComponent` so the form opens in Visual Studio. Never build forms in code at runtime.
- **Message boxes: `DarkMessageBox.Show`, never `MessageBox.Show`.** Same arguments and results;
  Windows' own box is drawn light. Only Core (no CoreUI) and the Updater still use the Windows one.
- **Commit and push only when asked.** Every push to `master` can publish a release (below).
- Commit messages end with `Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>`.
  No model names elsewhere in commits or code.
- After a release, `git pull` before the next change: the workflow commits version bumps
  back to `master`.
- Check builds with `dotnet build Day2eEditor.sln -c Release`. Expect 0 errors and 0
  warnings; treat any new warning as worth reading. CS0659 (Equals without GetHashCode) is
  silenced in Core and Expansion, and CS8981 (lowercase XML class names) in Core; the reasons
  are in the csproj files.
- Editor controls write back in their change handlers. An empty `_TextChanged` /
  `_SelectedIndexChanged` handler on an editable box means edits are lost.
- `FixMissingOrInvalidFields` must cope with every setting missing from the file: check
  `X is null or < 0 or > 1` (not `is null and ...`), `X is null || !Enum.IsDefined(...)`, and
  create a missing list before filling it with defaults or looping over it.

## UI style

Every screen matches the types screen. The dark controls and `DarkTheme` colours are in
`CoreUI\Controls\DarkControls.cs`.

- Separate cards (`DarkTheme.Card`, 43,43,43) on the dark background (32,32,32). Never a box
  inside a box: a group that holds groups is only a heading (`DarkGroupBox` does this itself).
- Main-action buttons (Add, New, Create, OK, Continue, Save) are accent blue (76,194,255) with
  dark text. Other buttons are flat dark grey.
- Text and number boxes have no border (`DarkTextBox`; `DarkNumericUpDown` with
  `BorderStyle.None`). Numbers are right-aligned.
- Card titles are Segoe UI Semibold 10.5 with room under them (`DarkGroupBox.TitleSpace`).
- No light stock controls: use `DarkTimePicker`, `DarkTrackBar` and `DarkCheckedListBox` in
  place of `DateTimePicker`, `TrackBar` and `CheckedListBox`, and `DarkCheckBox` /
  `DarkComboBox` for check boxes and drop-downs.
- Don't use `VisualStylesMode.Net11` or app-wide dark mode: the first draws white boxes on its
  own, and the second breaks text on screens that use `SystemColors`.
- Labels have no `:-` and no trailing colon.
- No white tab strips: use two `Appearance.Button` radio buttons over a hidden tab control
  (`FlatButtons`, `ItemSize` 0,1, clipped in a host panel), as the types tiers do.
- Plugin main forms and handler screens stay borderless (they are child forms). Pop-up dialogs
  derive from `DarkDialog` and keep the standard Windows title bar in dark.
- The main window keeps the standard dark title bar and the slide-out plugin launcher (not a
  fixed sidebar, which would grow with every plugin).

## Layout

| Folder | What |
|---|---|
| `Core\` | Shared services and data classes (`AppServices`, `FileService`, config loaders, `EconomyClasses\`) |
| `CoreUI\` | Shared WinForms controls |
| `Day2eEditor\` | Main exe, plugin loader, auto-update |
| `Updater\` | Updater exe shipped in the main zip |
| `Plugins\` | CaparePlugin, DayZFileManagerPlugin, EconomyPlugin, ExpansionPlugin, ProjectsPlugin |
| `Templates\TemplatePlugin\` | Starting point for a new plugin |
| `Tools\ChecksumGenerator\` | Writes `sha256:` checksums for `Manifest.json` |
| `build\` | `release.ps1` and its README |
| `Manifest.json` | Versions and checksums the editor's updater reads. Written by the release, don't hand-edit (except map addons) |

## How the code fits together

- Services: `AppServices.Register(...)` / `AppServices.GetRequired<T>()`.
- Config files go through `IConfigLoader` (`Load`, `Save`, `NeedToSave`, `HasErrors`, `Errors`).
  - `SingleFileConfigLoaderBase<T>` keeps a clone (`ClonedData`) to detect edits. `Save()` is
    `public virtual`. A subclass **must** use `override`, not `new`/no modifier, or calls through
    the interface skip it (warning CS0114).
  - `MultiFileConfigLoaderBase<TItem>` keeps `_clonedItems` by Guid. Deleted or renamed files are
    returned as `"File Remove " + path`. Use `RemoveRenamedFile(old, new, saved)` for renames;
    a rename that only changes case removes nothing.
  - `FileService.LoadOrCreateJson` / `LoadOrCreateXml` catch a parse error, call `onError` and
    return a new default object. Loaders must set `HasErrors` so the broken file is not saved over.
  - Guards against saving a broken file:
    - A multi-file item class implements `IHasLoadErrors`. Both `MultiFileConfigLoaderBase.Save`
      and `TypesConfig.Save` skip an item whose `HasErrors` is set; the other files still save.
    - `EconomyManager.Save` / `SaveConfig` skip a single-file config that has `HasErrors`
      (`CanSave`). The 15 single-file `Save` overrides don't need their own checks.
    - The Economy and Expansion windows both refuse to open after a load with errors. The
      Economy window reloads the files on opening if the last load failed.
- Save results feed `UploadTrackerService.MarkForUpload`. A `"File Remove "` path becomes a
  delete on the server when the File Manager syncs.
- Remote paths come from `Path.GetRelativePath(ProjectRoot, localPath)`, which keeps case, so
  folder names in code must match the server exactly (e.g. `ExpansionMod`, not `Expansionmod`).

## Releases (`.github/workflows/release.yml` → `build/release.ps1`)

- Every push to `master` releases each part whose folder changed since the `last-release` tag.
  Pushes that touch only `.md` files or `Manifest.json` release nothing.
- A Core change releases everything. A CoreUI change releases the main program and all plugins.
- Versions go up by one in the last place. Files are uploaded to the fixed-tag releases
  `Day2eEditor` (Core.dll, CoreUI.dll, Day2eEditor.zip) and `plugins` (`<Name>.dll`).
  The workflow then commits `Release: ... [skip ci]`.
- To check a release: the run succeeds and the `sha256:` values in `Manifest.json` match the
  uploaded files.
- `Manifest.json`'s `mainApp.runtime` is the .NET major version the release needs. If it's
  newer than the running editor's and that Desktop Runtime isn't installed, the update check
  installs nothing that runs on .NET (main app, Core, CoreUI, plugins) and asks the user to
  install the runtime (`UpdateManager.MissingRuntimeFor`, prompt in `Program.cs`).
- Details: `build\README.md`.

## Settled decisions and history

- Expansion is its own plugin, separate from Economy.
- Plugins, templates and tools were moved into `Plugins\`, `Templates\`, `Tools\`, with solution folders.
- The attachment dump file is `UniversalAttachments.json` (the old `DumpAttatch.json` name is gone).
- All projects use `<Nullable>annotations</Nullable>`. This keeps the `?` syntax but drops
  thousands of null warnings. Don't switch back to `enable` unless there's a cleanup project.
- Expansion loaders: a file with a parse error sets `HasErrors`. If any file failed,
  `ExpansionManager.LoadFiles` saves nothing. `EconomyManager.LoadFiles` does the same.
- A bad `UniversalAttachments.json` is only a console warning, not a load error: the editor
  never saves it, and it shouldn't lock you out of the Economy Manager.
- Fixed Save overrides: `cfgignorelist`, `ExpansionNotificationConfig`, `ExpansionHardlineConfig`.
- Docs: `README.md` (Getting started: Set up Remote Root is a required step before the first
  download), `Plugins\README.md`, `build\README.md`, and the wiki (Getting Started, DayZ File
  Manager, Economy Manager, Expansion Manager pages).
- Install advice for users: not in a OneDrive-synced folder or Program Files.
- `MessageBoxAtCursor.Show(caption, text)` takes the caption first, the way every caller
  already passed it (it used to be text first, so every box showed "Warning" as its message).
- `TypeEntry.RemoveUsage` matches user usages on `User` (they have no `Name`).
- Economy load errors at start-up show the error list but the editor still starts (the
  Economy window refuses to open until fixed; File Manager / Projects are how it gets fixed).
- Download all and the change check skip `storage_*` folders (server persistence) as well as
  the logs/caches list in `FileTransferManager.ExcludedFolders`.
- Capare classes follow the mod scripts in `I:\Dayz P Drive 130\Capare`. Checked against the
  2026-12-18 scripts: KeyCard settings are `AdminToolsEnabled` / `LogDoorOpens` (the old
  `DebugModeEnabled` / `AdminLoggingEnabled` are gone), and DeadSignal is config version 23 with
  `QuestItems.Stage10CodebookDesk`. The mod only refills missing quest lists when it upgrades an
  older file, so the editor fills a missing list with the mod's defaults itself.

## Known loose ends (not fixed)

- The `AILootDrops(string name)` constructor assigns `name = name`. It's unused.
- Nothing above has been tested in the running app against a real server, only by builds and
  small test harnesses.

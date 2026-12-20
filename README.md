# Day2eEditor

A Windows editor for DayZ server configuration. Instead of hand-editing XML and JSON,
you open your server's mission and profile files in Day2eEditor, change them through
forms and trees, and send the changes to your server over FTP, FTPS or SFTP.

Day2eEditor is built from plugins: each part of the server is edited by its own plugin,
and new plugins can be added without changing the editor itself.

| Plugin | What it edits |
|---|---|
| **Project Manager** | Your projects (one per server or mission): folders, map, server connection. Also installs plugins and map addons. |
| **Economy Manager** | The Central Economy: `types.xml`, `events.xml`, `cfgspawnabletypes.xml`, `cfgrandompresets.xml`, `cfgeconomycore.xml`, `cfgeventspawns.xml`, `cfgeventgroups.xml`, `globals.xml`, `economy.xml`, `cfglimitsdefinition.xml`, `mapgroupproto.xml`, `cfgplayerspawnpoints.xml`, `cfgweather.xml`, `cfgenvironment.xml`, territories, `cfggameplay.json`, `cfgeffectarea.json`, `cfgundergroundtriggers.json` and more |
| **DayZ File Manager** | Syncing with the server: upload, download, change tracking, and a side-by-side compare when your copy and the server's copy both changed |
| **Expansion Manager** | DayZ Expansion mod settings: AI, market, quests, missions, territories, base building, garages, safe zones, chat, notifications, spawns, vehicles and more |

More detail on each is in the [wiki](https://github.com/Shawminator/Day2eEditor/wiki).

## Installing

1. Install the [.NET 11 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/11.0)
   if you don't have it.
2. Download `Day2eEditor.zip` from the
   [Day2eEditor release](https://github.com/Shawminator/Day2eEditor/releases/tag/Day2eEditor).
3. Extract it to a plain folder of its own, for example `C:\Day2eEditor`. The editor
   updates itself and keeps its data next to the exe, so avoid:
   - `Program Files`: Windows blocks writing there.
   - Folders synced by OneDrive, which often include `Documents` and `Desktop`. Syncing
     locks files while the editor replaces them, and can create duplicate copies of
     your data. Keep your project folders out of OneDrive too.
4. Run `Day2eEditor.exe`.

On first start the editor downloads the Project Manager, DayZ File Manager and Economy
Manager plugins. Other plugins, such as Expansion Manager, and the map images used by
the map views, are installed from the Project Manager.

## Getting started

1. Open **Project Manager** and create a project. A project points at a folder holding a
   copy of your server's files: the `mpmissions\<mission>` folder and the profile folder.
   The map is worked out from the mission name (e.g. `dayzOffline.chernarusplus`), and
   its map addon is downloaded if it isn't installed yet.
2. Enter your server's connection details (FTP, FTPS or SFTP) and save.
3. Set the project as active. The other plugins now work on that project's files.
4. In **DayZ File Manager**, use **Connection > Test Connection**, then
   **Connection > Set up Remote Root** to pick the folder on the server that holds
   `mpmissions` and the profile folder. This is required before your first download.
5. Use **Download > Download All** to copy the server's files into the project. Edit them
   in the other plugins, then upload your changes with **Sync To Server**.

The full walkthrough is in the wiki:
[Getting Started](https://github.com/Shawminator/Day2eEditor/wiki/Getting-Started).

The File Manager keeps track of which files you changed. If the server's copy changed too
since you last synced, it shows both versions side by side and lets you choose which
one to keep.

## Updates

The editor checks for updates each time it starts and installs them by itself:
- **Main program and Core:** the editor restarts to finish the update.
- **Plugins and map addons:** they update in the background.

Without an internet connection the editor starts as normal, with what it already has.

## Help and support

- Discord: https://discord.gg/5EHE49Kjsv
- Bugs and requests: [GitHub issues](https://github.com/Shawminator/Day2eEditor/issues)
- Support the project: https://www.paypal.me/ADecadeOfdecay

## For developers

Day2eEditor is a .NET 11 WinForms solution. Open `Day2eEditor.sln` in Visual Studio 2026
(Visual Studio 2022 can't build .NET 11 projects), or build with:

```powershell
dotnet build Day2eEditor.sln
```

| Folder | Contents |
|---|---|
| `Day2eEditor\` | The main program: window, plugin loading, updater, file transfers |
| `Core\` | Shared code used by everything: DayZ file classes, projects, services |
| `CoreUI\` | Shared WinForms controls and the standard form look |
| `Updater\` | Small helper that replaces the program's files during an update |
| `Plugins\` | One folder per plugin. See [Plugins/README.md](Plugins/README.md) |
| `Templates\TemplatePlugin\` | Starting point for a new plugin. See its [README](Templates/TemplatePlugin/README.md) |
| `Tools\ChecksumGenerator\` | Small tool that prints a file's SHA-256 checksum |
| `build\` | The release script. See [build/README.md](build/README.md) |

Building copies every plugin into `Day2eEditor\bin\<Configuration>\net11.0-windows7.0\Plugins`,
so running `Day2eEditor` from Visual Studio loads them all.

### Releases

Every push to `master` publishes a release automatically: the parts that changed get a
new version number and are uploaded for users. Work on another branch to push without
releasing. See [build/README.md](build/README.md) for the details.

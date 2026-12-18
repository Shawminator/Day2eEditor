# Plugins

Each folder here is one plugin, built as a DLL that the editor loads from its `Plugins`
folder at startup.

| Plugin | Name in the editor | Published | Installed |
|---|---|---|---|
| `ProjectsPlugin` | Project Manager | yes | automatically |
| `DayZFileManagerPlugin` | DayZ File Manager | yes | automatically |
| `EconomyPlugin` | Economy Manager | yes | automatically |
| `ExpansionPlugin` | Expansion Manager | yes | by the user, from the Project Manager |
| `CaparePlugin` | Capare Manager | no (excluded in `build\release.ps1`) | - |

"Automatically" means the editor downloads the plugin on startup if it's missing. The
list is `_compulsoryPlugins` in `Day2eEditor\Classes\UpdateManager.cs`.

## Rules for a plugin folder

- The folder, the project file and the plugin identifier share one name:
  `Plugins\MyNewPlugin\MyNewPlugin.csproj` with `[PluginInfo("...", "MyNewPlugin")]`.
- It references `..\..\Core\Core.csproj` and `..\..\CoreUI\CoreUI.csproj` with
  `<Private>false</Private>`, so Core isn't copied in with the plugin.
- It keeps the `copyToPluginsFolder` build step from the template.
- It is in `Day2eEditor.sln`, under the **Plugins** solution folder.
- Plugins don't reference each other. Shared code goes in Core or CoreUI.

Every project here that follows these rules is published by the release workflow,
unless it's listed in `$excludedPlugins` in `build\release.ps1`.

To start a new plugin, follow [Templates/TemplatePlugin/README.md](../Templates/TemplatePlugin/README.md).

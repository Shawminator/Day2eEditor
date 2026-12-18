# TemplatePlugin

Starting point for a new Day2eEditor plugin. The template is never published itself.
It lives in `Templates\`, and only projects in `Plugins\` are released.

In the steps below, `MyNewPlugin` stands for your plugin's name. Use the same name for
the folder, the `.csproj` and the plugin identifier: the release and the Projects
window both rely on them matching.

## Creating a plugin

### 1. Make the project in `Plugins\`

**Option A: copy the folder**

1. Copy `Templates\TemplatePlugin` to `Plugins\MyNewPlugin`. Don't copy its `bin`,
   `obj` and `.vs` folders.
2. Rename `TemplatePlugin.csproj` to `MyNewPlugin.csproj`.
3. Delete `TemplatePlugin.csproj.user`, `TemplatePlugin.slnx` and `MyTemplate.vstemplate`
   from the copy.

**Option B: Visual Studio project template** (if you imported `TemplatePlugin.zip` from the
solution root as a project template)

1. Right-click the **Plugins** solution folder, then **Add > New Project... > TemplatePlugin**.
2. Name it `MyNewPlugin`, set the location to the repo's `Plugins` folder and untick
   "Place solution and project in the same directory" if it's offered.

Either way the project must end up as `Plugins\MyNewPlugin\MyNewPlugin.csproj`. The
references to Core and CoreUI (`..\..\Core\Core.csproj`) only work from that depth.

### 2. Add it to the solution

With Option A: right-click the **Plugins** solution folder in Solution Explorer, then
**Add > Existing Project...** and pick `Plugins\MyNewPlugin\MyNewPlugin.csproj`.

Only projects in `Day2eEditor.sln` are built. A plugin that isn't in the solution is
skipped by the release, with a warning in the run log.

### 3. Rename the template parts

In `RenameMeForm.cs`:

| Change                                            | To                                    |
|---------------------------------------------------|---------------------------------------|
| `namespace AddonPlugin`                           | `namespace MyNewPlugin`               |
| `RenameMeForm` (class, constructor, `GetForm()`)  | e.g. `MyNewForm`                      |
| `PluginRenameMe`                                  | e.g. `PluginMyNew`                    |
| `[PluginInfo("RenameMe Manager", "RenameMePlugin")]` | `[PluginInfo("My New Manager", "MyNewPlugin")]` |
| `pluginIdentifier => "RenameMePlugin"`            | `pluginIdentifier => "MyNewPlugin"`   |
| `pluginName => "RenameMe Manager"`                | `pluginName => "My New Manager"`      |

Rename the `RenameMeForm.*` files to match the form class too.

The identifier (the second value in `[PluginInfo]`) must be exactly the project name.
The Projects window uses it to show the plugin as installed.

**Optional icon:** add a PNG to the project, set its Build Action to **Embedded resource**
and give its resource name as the third `[PluginInfo]` value, e.g.
`[PluginInfo("My New Manager", "MyNewPlugin", "MyNewPlugin.MyIcon.png")]`
(the namespace, then the file name).

### 4. Keep the copy step

Leave the `copyToPluginsFolder` target at the bottom of the `.csproj` as it is. It
copies the built DLL into the editor's `Plugins` folder, so the plugin shows up when you
run the editor from Visual Studio. The release also collects the DLL from there.

### 5. Build and try it

Build the solution, run Day2eEditor and check the plugin appears in the list.

## Publishing

Push to `master`. The release workflow then:

- builds the plugin,
- adds it to `Manifest.json` with the version in its `.csproj` (1.0.0 to start with),
- uploads `MyNewPlugin.dll` to the `plugins` release on GitHub.

After that, every push that changes something in `Plugins\MyNewPlugin\` releases it
again with the last version number raised by one (1.0.0, 1.0.1, ...). For a bigger
jump, such as 1.1.0, set it in `<AssemblyVersion>`, `<FileVersion>` and
`<ProductVersion>` in the `.csproj` before pushing.

Users install new plugins from the Projects window. Only ProjectsPlugin,
DayZFileManagerPlugin and EconomyPlugin are downloaded automatically.

### Holding a plugin back

To keep a plugin in `Plugins\` without publishing it, add its name to
`$excludedPlugins` near the top of `build\release.ps1` (CaparePlugin is there already).

To check what a push would release without publishing anything: on GitHub, open
**Actions > Release > Run workflow** and leave "Dry run" ticked.

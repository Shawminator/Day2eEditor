# Releases

Releases are made by the GitHub Actions workflow in `.github/workflows/release.yml`,
which runs `release.ps1` from this folder.

## When a release happens

- **Every push to `master`** starts the workflow. Pushes that only change `Manifest.json`
  or `.md` files are ignored.
- Pushes to other branches, pull requests and tags never release anything.
- **Manual run:** GitHub > Actions > Release > Run workflow. With "Dry run" ticked (the
  default) it only builds and shows what would be released. The built files are attached
  to the run as `release-files`. On a branch other than `master` it never publishes.

## What gets released

`release.ps1` compares the latest commit with the `last-release` tag (the commit built by
the previous release) and releases each part whose folder changed:

| Part | Folder(s) | Published as |
|---|---|---|
| Main program | `Day2eEditor\`, `Updater\` | `Day2eEditor.zip` in the `Day2eEditor` release |
| Core | `Core\` | `Core.dll` in the `Day2eEditor` release |
| CoreUI | `CoreUI\` | `CoreUI.dll` in the `Day2eEditor` release |
| Each plugin | `Plugins\<Name>\` | `<Name>.dll` in the `plugins` release |

- A Core change releases everything, since every part is built against Core.
- A CoreUI change releases the main program and all plugins.
- Version-number edits made by earlier releases don't count as changes.
- A plugin that isn't in `Manifest.json` yet is added and released, even unchanged.
- Map addons aren't built here. Upload a new map zip and update its version and
  checksum in `Manifest.json` by hand.

## Version numbers

Each released part gets the version in `Manifest.json` with the last number raised by
one (1.0.4 to 1.0.5). For a bigger jump, set `<AssemblyVersion>`, `<FileVersion>` and
`<ProductVersion>` in that part's `.csproj` higher than the manifest before you push; the
release uses that version instead. A new plugin starts at its `.csproj` version.

The script checks each built file reports the version the manifest will announce, so a
user's editor never keeps downloading the same file.

## Steps the workflow runs

1. Build the solution in Release and collect the files into `release-out\`.
2. Write the new versions and `sha256:` checksums into `Manifest.json`. A main app release
   also writes `"runtime"`: the .NET major version from `Day2eEditor.csproj`'s
   `<TargetFramework>` (e.g. `"11"`). The build folders come from the same setting.
3. Upload the files to the `Day2eEditor` and `plugins` releases, replacing the old ones.
   The download links stay the same.
4. Commit the new version numbers and `Manifest.json` to `master` as
   `Release: ... [skip ci]`, then move the `last-release` tag.

Files are uploaded before the manifest is pushed, so users only see a new version once
its files are there. After a release, run `git pull` before your next change.

## Running it locally

```powershell
powershell -ExecutionPolicy Bypass -File build\release.ps1
```

This builds and prepares everything in `release-out\` but uploads nothing. It changes
the `.csproj` files and `Manifest.json`: undo with `git checkout -- .` afterwards.

## Holding a plugin back

Add its folder name to `$excludedPlugins` near the top of `release.ps1`.

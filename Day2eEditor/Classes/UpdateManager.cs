using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;

namespace Day2eEditor
{
    /// <summary>What the startup update check found.</summary>
    public class UpdateCheckResult
    {
        /// <summary>The manifest could not be fetched (no internet, GitHub down). Not worth a pop-up.</summary>
        public bool Offline { get; set; }

        /// <summary>Things that went wrong and that the user should hear about.</summary>
        public List<string> Errors { get; } = new();

        /// <summary>
        /// Set when the latest release needs a .NET version this PC doesn't have. Nothing that
        /// runs on .NET was updated; the user is asked to install this runtime first.
        /// </summary>
        public int? MissingRuntime { get; set; }

        public static string RuntimeDownloadUrl(int major) => $"https://dotnet.microsoft.com/download/dotnet/{major}.0";
    }

    public class UpdateManager : IPluginInstaller
    {
        private readonly string _appDirectory;
        private readonly string _pluginsDirectory;
        private readonly string _mapAddonsDirectory;
        private readonly string _mapAddonsManifestPath;
        private readonly string _tempDirectory;
        private readonly string _manifestCachePath;
        private readonly string _updateStatePath;
        private readonly HttpClient _http;
        private static readonly TimeSpan ManifestTimeout = TimeSpan.FromSeconds(15);
        private static readonly JsonSerializerOptions JsonIndented = new() { WriteIndented = true };

        public string manifestUrl = "https://raw.githubusercontent.com/Shawminator/Day2eEditor/refs/heads/master/Manifest.json";
        private readonly HashSet<string> _compulsoryPlugins = new() { "ProjectsPlugin", "DayZFileManagerPlugin", "EconomyPlugin" };

        public UpdateManager(string appDirectory = "")
        {
            _appDirectory = string.IsNullOrEmpty(appDirectory) ? AppContext.BaseDirectory : appDirectory;
            _pluginsDirectory = Path.Combine(_appDirectory, "Plugins");
            _mapAddonsDirectory = Path.Combine(_appDirectory, "MapAddons");
            _mapAddonsManifestPath = Path.Combine(_mapAddonsDirectory, "mapaddons.json");
            _tempDirectory = Path.Combine(_appDirectory, "Temp");
            string dataDirectory = Path.Combine(_appDirectory, "Data");
            _manifestCachePath = Path.Combine(dataDirectory, "manifest-cache.json");
            _updateStatePath = Path.Combine(dataDirectory, "update-state.json");

            Directory.CreateDirectory(_pluginsDirectory);
            Directory.CreateDirectory(_mapAddonsDirectory);
            Directory.CreateDirectory(dataDirectory);
            Directory.CreateDirectory(_tempDirectory);

            // The timeout covers whole downloads, and map addons can be over 100 MB.
            _http = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("Day2eEditor-Updater");

            CleanupMarkedFiles();
            ApplyPendingUpdaterFiles();
        }

        // ---- Startup -------------------------------------------------------------------

        private void CleanupMarkedFiles()
        {
            Console.WriteLine("Clean up:");
            var marked = Directory.GetFiles(_pluginsDirectory, "*.dll.delete")
                .Concat(new[] { "Core.dll.delete", "CoreUI.dll.delete" }.Select(n => Path.Combine(_appDirectory, n)))
                .Where(File.Exists);
            foreach (var file in marked)
            {
                try
                {
                    File.Delete(file);
                    Console.WriteLine($"\t{Path.GetFileName(file)} Removed");
                }
                catch (Exception ex)
                {
                    // Still in use by a closing editor; it is tried again next start.
                    Console.WriteLine($"\t{Path.GetFileName(file)} not removed yet: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// The Updater can't replace its own files while it runs, so updates ship them as
        /// Updater.exe.new / Updater.dll.new and they are swapped in here, once it has closed.
        /// </summary>
        private void ApplyPendingUpdaterFiles()
        {
            string updaterDir = Path.Combine(_appDirectory, "Updater");
            if (!Directory.Exists(updaterDir))
                return;

            foreach (var pending in Directory.GetFiles(updaterDir, "*.new"))
            {
                string target = pending[..^".new".Length];
                // The Updater starts the editor just before it exits, so give it a moment.
                for (int attempt = 1; ; attempt++)
                {
                    try
                    {
                        File.Move(pending, target, overwrite: true);
                        Console.WriteLine($"\t{Path.GetFileName(target)} updated");
                        break;
                    }
                    catch (Exception ex) when (attempt < 10)
                    {
                        Console.WriteLine($"\t{Path.GetFileName(target)} busy, retrying ({ex.Message})");
                        Thread.Sleep(300);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"\t{Path.GetFileName(target)} not updated yet: {ex.Message}");
                        break;
                    }
                }
            }
        }

        public async Task<UpdateCheckResult> CheckAndUpdateAsync()
        {
            var result = new UpdateCheckResult();

            Manifest? manifest = await FetchManifestAsync();
            if (manifest == null)
            {
                result.Offline = true;
                // Use the last manifest seen, so the Projects window still lists plugins and maps.
                AppServices.Register(LoadCachedManifest() ?? new Manifest());
                return result;
            }
            AppServices.Register(manifest);
            SaveCachedManifest(manifest);

            // A release built for a newer .NET won't start (or load) without that runtime, so
            // nothing that runs on .NET is updated until it is installed. Map addons are data.
            int? missing = MissingRuntimeFor(manifest.MainApp);
            if (missing != null)
            {
                Console.WriteLine($"The latest release needs the .NET {missing} Desktop Runtime, which isn't installed. Skipping app and plugin updates.");
                result.MissingRuntime = missing;
                if (manifest.MapAddons != null)
                    await TryStep(result, "Map addons", async () => { await CheckAndUpdateMapAddonsAsync(manifest.MapAddons, result); return false; });
                return result;
            }

            var state = LoadUpdateState();
            try
            {
                // The main app, Core and CoreUI need a restart. The main app closes the editor
                // itself when it installs an update.
                if (manifest.MainApp != null)
                    await TryStep(result, "Day2eEditor", () => CheckAndUpdateMainAppAsync(manifest.MainApp, state, result));

                bool coreUpdated = manifest.Core != null &&
                    await TryStep(result, "Core", () => CheckAndUpdateCoreDllAsync("Core", manifest.Core.Url, manifest.Core.Version, manifest.Core.Checksum, state, result));
                bool coreUIUpdated = manifest.CoreUI != null &&
                    await TryStep(result, "CoreUI", () => CheckAndUpdateCoreDllAsync("CoreUI", manifest.CoreUI.Url, manifest.CoreUI.Version, manifest.CoreUI.Checksum, state, result));

                if (coreUpdated || coreUIUpdated)
                {
                    Console.WriteLine("Core DLL(s) updated, restarting application to apply updates...");
                    SaveUpdateState(state);
                    Restart(result);
                    return result;
                }

                foreach (var plugin in manifest.Plugins ?? new())
                    await TryStep(result, plugin.Name, async () => { await CheckAndUpdatePluginAsync(plugin); return false; });

                if (manifest.MapAddons != null)
                    await TryStep(result, "Map addons", async () => { await CheckAndUpdateMapAddonsAsync(manifest.MapAddons, result); return false; });
            }
            finally
            {
                SaveUpdateState(state);
            }

            Console.WriteLine("Update checks complete.");
            return result;
        }

        /// <summary>Runs one update step; a failure is recorded and the other steps still run.</summary>
        private static async Task<bool> TryStep(UpdateCheckResult result, string name, Func<Task<bool>> step)
        {
            try
            {
                return await step();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{name} update failed: {ex.Message}");
                result.Errors.Add($"{name}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// The .NET major version the release needs, if it's newer than the one running and no
        /// matching Desktop Runtime is installed; otherwise null.
        /// </summary>
        internal static int? MissingRuntimeFor(AppInfo? mainApp)
        {
            if (mainApp == null || !int.TryParse(mainApp.Runtime, out int needed))
                return null;            // older manifest: nothing to check
            if (needed <= Environment.Version.Major)
                return null;            // this editor already runs on it, or newer
            return IsDesktopRuntimeInstalled(needed) ? null : needed;
        }

        /// <summary>True when a Microsoft.WindowsDesktop.App runtime with this major version is installed.</summary>
        internal static bool IsDesktopRuntimeInstalled(int major)
        {
            // The running runtime's own install comes first (…\dotnet\shared\Microsoft.NETCore.App\9.0.x\),
            // then the usual install locations.
            var roots = new List<string>();
            try
            {
                var running = new DirectoryInfo(System.Runtime.InteropServices.RuntimeEnvironment.GetRuntimeDirectory());
                if (running.Parent?.Parent is DirectoryInfo shared)
                    roots.Add(shared.FullName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not find the running .NET folder: {ex.Message}");
            }
            foreach (var root in new[] { Environment.GetEnvironmentVariable("DOTNET_ROOT"),
                                         Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "dotnet") })
            {
                if (!string.IsNullOrEmpty(root))
                    roots.Add(Path.Combine(root, "shared"));
            }

            foreach (var shared in roots.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                string desktop = Path.Combine(shared, "Microsoft.WindowsDesktop.App");
                if (!Directory.Exists(desktop))
                    continue;
                foreach (var dir in Directory.GetDirectories(desktop))
                {
                    // Folder names are versions such as 11.0.1 or 11.0.0-rc.2.25502.107
                    string name = Path.GetFileName(dir).Split('-')[0];
                    if (Version.TryParse(name, out var v) && v.Major == major)
                        return true;
                }
            }
            return false;
        }

        private async Task<Manifest?> FetchManifestAsync()
        {
            Console.WriteLine($"Fetching manifest from {manifestUrl}...");
            try
            {
                using var cts = new CancellationTokenSource(ManifestTimeout);
                return await _http.GetFromJsonAsync<Manifest>(manifestUrl, cts.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not fetch the manifest: {ex.Message}");
                return null;
            }
        }

        private Manifest? LoadCachedManifest()
        {
            try
            {
                return File.Exists(_manifestCachePath)
                    ? JsonSerializer.Deserialize<Manifest>(File.ReadAllText(_manifestCachePath))
                    : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not read the cached manifest: {ex.Message}");
                return null;
            }
        }

        private void SaveCachedManifest(Manifest manifest)
        {
            try { WriteAllTextAtomic(_manifestCachePath, JsonSerializer.Serialize(manifest, JsonIndented)); }
            catch (Exception ex) { Console.WriteLine($"Could not cache the manifest: {ex.Message}"); }
        }

        // ---- Restart loop guard --------------------------------------------------------
        //
        // Records the version each restart-needing update installed. If the editor starts
        // again and still reports the old version (the files could not be replaced, or the
        // published file has the wrong version number), that version isn't tried again;
        // otherwise it would download and restart on every start.

        private Dictionary<string, string> LoadUpdateState()
        {
            try
            {
                if (File.Exists(_updateStatePath))
                    return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(_updateStatePath)) ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not read update state: {ex.Message}");
            }
            return new();
        }

        private void SaveUpdateState(Dictionary<string, string> state)
        {
            try { WriteAllTextAtomic(_updateStatePath, JsonSerializer.Serialize(state, JsonIndented)); }
            catch (Exception ex) { Console.WriteLine($"Could not save update state: {ex.Message}"); }
        }

        /// <summary>False when this exact version was installed before and didn't take.</summary>
        private static bool ShouldAttempt(Dictionary<string, string> state, string name, Version? local, Version remote, UpdateCheckResult result)
        {
            if (state.TryGetValue(name, out var tried) && tried == remote.ToString())
            {
                result.Errors.Add($"{name} v{remote} was installed but the editor still has v{local}. " +
                                  "It won't be tried again until a newer version is released. " +
                                  "Download it from the GitHub releases page if this keeps happening.");
                return false;
            }
            state[name] = remote.ToString();
            return true;
        }

        // ---- Main app and Core ---------------------------------------------------------

        private async Task<bool> CheckAndUpdateMainAppAsync(AppInfo mainApp, Dictionary<string, string> state, UpdateCheckResult result)
        {
            Version? currentVersion = Assembly.GetEntryAssembly()?.GetName().Version;
            Version manifestVersion = Version.Parse(mainApp.Version);

            if (currentVersion != null && currentVersion >= manifestVersion)
            {
                Console.WriteLine($"Day2eEditor is up-to-date (v{currentVersion}).");
                state.Remove("Day2eEditor");
                return false;
            }
            Console.WriteLine($"Day2eEditor update available: v{currentVersion} -> v{manifestVersion}");

            if (!File.Exists(UpdaterPath))
            {
                result.Errors.Add($"Day2eEditor v{manifestVersion} is available, but {UpdaterPath} is missing, so it can't be installed. Download it from the GitHub releases page.");
                return false;
            }
            if (!ShouldAttempt(state, "Day2eEditor", currentVersion, manifestVersion, result))
                return false;

            string zipPath = Path.Combine(_tempDirectory, "Day2eEditor.zip");
            try
            {
                await DownloadVerifiedAsync(mainApp.Url, mainApp.Checksum, zipPath, "Day2eEditor");
            }
            catch
            {
                state.Remove("Day2eEditor");    // nothing was installed, so try again next start
                throw;
            }
            Console.WriteLine("Main app ZIP downloaded and verified. Shutting down to apply the update...");

            SaveUpdateState(state);
            if (!StartUpdater($"\"{zipPath}\" \"{Environment.ProcessId}\""))
            {
                state.Remove("Day2eEditor");
                result.Errors.Add("The updater could not be started, so the Day2eEditor update was not installed.");
                return false;
            }
            Environment.Exit(0);
            return true;
        }

        private async Task<bool> CheckAndUpdateCoreDllAsync(string name, string dllUrl, string version, string dllChecksum,
                                                           Dictionary<string, string> state, UpdateCheckResult result)
        {
            string dllPath = Path.Combine(_appDirectory, $"{name}.dll");
            var remoteVersion = Version.Parse(version);
            Version? localVersion = File.Exists(dllPath) ? AssemblyName.GetAssemblyName(dllPath).Version : null;

            if (localVersion != null && localVersion >= remoteVersion)
            {
                Console.WriteLine($"{name} is up-to-date (v{localVersion})");
                state.Remove(name);
                return false;
            }
            Console.WriteLine($"{name} update available: v{localVersion} -> v{remoteVersion}");
            if (!ShouldAttempt(state, name, localVersion, remoteVersion, result))
                return false;

            string tmpDll = dllPath + ".update";
            try
            {
                await DownloadVerifiedAsync(dllUrl, dllChecksum, tmpDll, name);

                // The running DLL can be renamed but not overwritten. File.Replace swaps both in
                // one step, so there is never a moment with no DLL at all; the old one is deleted
                // on the next start.
                if (File.Exists(dllPath))
                    File.Replace(tmpDll, dllPath, dllPath + ".delete", ignoreMetadataErrors: true);
                else
                    File.Move(tmpDll, dllPath);
            }
            catch
            {
                state.Remove(name);    // nothing was installed, so try again next start
                TryDelete(tmpDll);
                throw;
            }

            Console.WriteLine($"{name} updated successfully.");
            return true;
        }

        private string UpdaterPath => Path.Combine(_appDirectory, "Updater", "Updater.exe");

        private bool StartUpdater(string args)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = UpdaterPath,
                    Arguments = args,
                    WorkingDirectory = _appDirectory,
                    UseShellExecute = true
                });
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to start Updater.exe: " + ex.Message);
                return false;
            }
        }

        /// <summary>Restarts the editor so updated Core DLLs are loaded.</summary>
        private void Restart(UpdateCheckResult result)
        {
            // The Updater waits for this process to close before starting the editor again.
            if (File.Exists(UpdaterPath) && StartUpdater($"--restart-only \"{Environment.ProcessId}\""))
                Environment.Exit(0);

            // No Updater: start a new copy directly.
            try
            {
                Process.Start(new ProcessStartInfo { FileName = Environment.ProcessPath!, UseShellExecute = true });
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Core was updated but the editor could not restart itself ({ex.Message}). Please restart it.");
            }
        }

        // ---- Plugins -------------------------------------------------------------------

        public async Task CheckAndUpdatePluginAsync(PluginInfo plugin)
        {
            string pluginPath = Path.Combine(_pluginsDirectory, $"{plugin.Name}.dll");
            bool isCompulsory = _compulsoryPlugins.Contains(plugin.Name);
            bool pluginExists = File.Exists(pluginPath);

            if (!isCompulsory && !pluginExists)
            {
                Console.WriteLine($"{plugin.Name} is optional and not present. Skipping.");
                return;
            }

            if (pluginExists)
            {
                try
                {
                    var localVersion = AssemblyName.GetAssemblyName(pluginPath).Version;
                    var remoteVersion = Version.Parse(plugin.Version);
                    if (localVersion >= remoteVersion)
                    {
                        Console.WriteLine($"{plugin.Name} is up-to-date (v{localVersion}).");
                        return;
                    }
                    Console.WriteLine($"{plugin.Name} v{localVersion} -> v{remoteVersion} available.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Warning: Could not read version of {plugin.Name}.dll. Will re-download. ({ex.Message})");
                }
            }

            await InstallPluginAsync(plugin, pluginPath);
            Console.WriteLine($"{plugin.Name} updated successfully.");
        }

        public async Task DownloadNewPluginAsync(PluginInfo plugin)
        {
            await InstallPluginAsync(plugin, Path.Combine(_pluginsDirectory, $"{plugin.Name}.dll"));
            Console.WriteLine($"{plugin.Name} Downloaded successfully.");
        }

        private async Task InstallPluginAsync(PluginInfo plugin, string pluginPath)
        {
            // Download next to it first, so a failed download never leaves a broken plugin.
            string tmp = pluginPath + ".update";
            try
            {
                await DownloadVerifiedAsync(plugin.Url, plugin.Checksum, tmp, plugin.Name);
                File.Move(tmp, pluginPath, overwrite: true);
            }
            finally
            {
                TryDelete(tmp);
            }
        }

        // ---- Map addons ----------------------------------------------------------------

        private async Task CheckAndUpdateMapAddonsAsync(List<MapAddonInfo> remoteAddons, UpdateCheckResult result)
        {
            Console.WriteLine("[MapAddons] Checking for updates......");
            List<MapAddonInfo> localAddons = LoadInstalledAddons(out bool firstRun);

            foreach (var remoteAddon in remoteAddons)
            {
                if (remoteAddon?.MapInfo == null)
                    continue;

                string localPngPath = Path.Combine(_mapAddonsDirectory, remoteAddon.MapInfo.MapPng);
                string localXyzPath = Path.Combine(_mapAddonsDirectory, remoteAddon.MapInfo.MapXYZ);

                // Not installed (neither file present): nothing to update.
                if (!File.Exists(localPngPath) && !File.Exists(localXyzPath))
                    continue;

                var localAddon = localAddons.FirstOrDefault(a => a.Name == remoteAddon.Name);

                // With no record of what's installed yet, assume complete installed maps match
                // the manifest rather than downloading every map again.
                if (localAddon == null && firstRun && File.Exists(localPngPath) && File.Exists(localXyzPath))
                {
                    localAddons.Add(remoteAddon);
                    continue;
                }

                bool needsUpdate =
                    localAddon == null ||
                    localAddon.Version != remoteAddon.Version ||
                    localAddon.Checksum != remoteAddon.Checksum ||
                    !File.Exists(localPngPath) || !File.Exists(localXyzPath);
                if (!needsUpdate)
                    continue;

                Console.WriteLine($"{remoteAddon.Name} needs update (local: {localAddon?.Version ?? "none"}, remote: {remoteAddon.Version})");
                try
                {
                    await InstallMapAddonAsync(remoteAddon);
                    localAddons.RemoveAll(a => a.Name == remoteAddon.Name);
                    localAddons.Add(remoteAddon);
                    Console.WriteLine($"{remoteAddon.Name} updated successfully.");
                }
                catch (Exception ex)
                {
                    // Keep the old record, so it is tried again next start.
                    Console.WriteLine($"{remoteAddon.Name} update failed: {ex.Message}");
                    result.Errors.Add($"{remoteAddon.Name}: {ex.Message}");
                }
            }

            SaveInstalledAddons(localAddons);
        }

        public async Task DownloadMapAddonAsync(MapAddonInfo addon)
        {
            await InstallMapAddonAsync(addon);

            var installed = LoadInstalledAddons(out _);
            installed.RemoveAll(a => a.Name == addon.Name);
            installed.Add(addon);
            SaveInstalledAddons(installed);
            Console.WriteLine($"{addon.Name} Downloaded successfully.");
        }

        private async Task InstallMapAddonAsync(MapAddonInfo addon)
        {
            string zipPath = Path.Combine(_tempDirectory, $"{addon.Name}.zip");
            try
            {
                await DownloadVerifiedAsync(addon.Url, addon.Checksum, zipPath, addon.Name);
                Console.WriteLine("Extracting MapAddon...");
                using (var zip = ZipFile.OpenRead(zipPath))
                    ExtractToDirectory(zip, _mapAddonsDirectory, true);
            }
            finally
            {
                TryDelete(zipPath);
            }
        }

        /// <summary>Addons recorded as installed. firstRun is true when there was no record file yet.</summary>
        private List<MapAddonInfo> LoadInstalledAddons(out bool firstRun)
        {
            firstRun = !File.Exists(_mapAddonsManifestPath);
            if (firstRun)
                return new();
            try
            {
                return JsonSerializer.Deserialize<List<MapAddonInfo>>(File.ReadAllText(_mapAddonsManifestPath)) ?? new();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not read local mapaddons.json: {ex.Message}");
                return new();
            }
        }

        private void SaveInstalledAddons(List<MapAddonInfo> addons)
        {
            WriteAllTextAtomic(_mapAddonsManifestPath, JsonSerializer.Serialize(addons, JsonIndented));
        }

        // ---- Helpers -------------------------------------------------------------------

        /// <summary>Downloads a file, checks it against the manifest checksum, then writes it.</summary>
        private async Task DownloadVerifiedAsync(string url, string checksum, string destination, string name)
        {
            Console.WriteLine($"Downloading {name}...");
            byte[] data = await _http.GetByteArrayAsync(url);
            if (!ChecksumUtils.VerifyChecksum(data, checksum))
                throw new InvalidOperationException($"Checksum verification failed for {name}. The download may be incomplete, or the release is being updated; it will be tried again next start.");
            await File.WriteAllBytesAsync(destination, data);
        }

        private static void WriteAllTextAtomic(string path, string text)
        {
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, text);
            File.Move(tmp, path, overwrite: true);
        }

        private static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (Exception ex) { Console.WriteLine($"Could not delete {path}: {ex.Message}"); }
        }

        public static void ExtractToDirectory(ZipArchive archive, string destinationDirectoryName, bool overwrite)
        {
            if (!overwrite)
            {
                archive.ExtractToDirectory(destinationDirectoryName);
                return;
            }

            // The trailing separator stops "C:\App\MapAddons" also matching "C:\App\MapAddonsX".
            string destination = Path.TrimEndingDirectorySeparator(Directory.CreateDirectory(destinationDirectoryName).FullName) + Path.DirectorySeparatorChar;

            foreach (ZipArchiveEntry file in archive.Entries)
            {
                if (file.Name == "Updater.exe" || file.Name == "Updater.dll") continue;
                string completeFileName = Path.GetFullPath(Path.Combine(destination, file.FullName));
                if (!completeFileName.StartsWith(destination, StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Trying to extract file outside of destination directory");

                Console.WriteLine("Extracting : " + completeFileName);
                Directory.CreateDirectory(Path.GetDirectoryName(completeFileName)!);
                if (file.Name == "")
                    continue;
                file.ExtractToFile(completeFileName, true);
            }
        }
    }
}

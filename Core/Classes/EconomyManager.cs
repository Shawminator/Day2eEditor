
using Core;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace Day2eEditor
{
    public class EconomyManager
    {
        public readonly Dictionary<string, string> _paths = new();
        public string basePath { get; set; }
        public string profilePath { get; set; }
        public bool HasErrors { get; set; }
        public List<string> Errors = new List<string>();
        public BindingList<EconomyWarning> WarningList { get; } = new();

        public UniversalAttachmentDump? AttachmentDatabase { get; private set; }
        private readonly Dictionary<string, DumpItem> _attachmentLookup = new(StringComparer.OrdinalIgnoreCase);
        public bool UniversalAttchmentDatabaseLoaded => AttachmentDatabase?.Items?.Count > 0;

        public economyCoreConfig eonomyCoreConfig { get; set; }
        public cfglimitsdefinitionConfig cfglimitsdefinitionConfig { get; set; }
        public cfglimitsdefinitionuserConfig cfglimitsdefinitionuserConfig { get; set; }
        public CfgenvironmentConfig cfgenvironmentConfig { get; set; }
        public cfgeventspawnsConfig cfgeventspawnsConfig { get; set; }
        public cfgeventgroupsConfig cfgeventgroupsConfig { get; set; }

        public EconomyConfig economyConfig { get; set; }
        public GlobalsConfig globalsConfig { get; set; }
        public TypesConfig TypesConfig { get; set; }
        public EventsConfig eventsConfig { get; set; }
        public CfgSpawnableTypesConfig cfgspawnabletypesConfig { get; set; }
        public CfgrandompresetsConfig cfgrandompresetsConfig { get; set; }

        public CFGGameplayConfig CFGGameplayConfig { get; set; }
        public CfgeffectareaConfig cfgeffectareaConfig { get; set; }
        public cfgundergroundtriggersConfig cfgundergroundtriggersConfig { get; set; }
        public cfgbunkerbroadcastConfig cfgbunkerbroadcastConfig { get; set; }
        public cfgplayerspawnpointsConfig cfgplayerspawnpointsConfig { get; set; }
        public cfgweatherConfig cfgweatherConfig { get; set; }
        public cfgignorelistConfig cfgignorelistConfig { get; set; }
        public mapgroupposConfig mapgroupposConfig { get; set; }
        public TerritoriesConfig territoriesConfig { get; set; }
        public mapgroupprotoConfig mapgroupprotoConfig { get; set; }
        public scriptfilesConfig scriptfilesConfig { get; set;  }

        public EconomyManager() 
        {
        }
        bool IsDirectoryEmpty(string path)
        {
            return !Directory.EnumerateFileSystemEntries(path).Any();
        }
        public void SetProject(Project project)
        {
            // Drop everything from the previous project so nothing can be saved into the wrong one
            ResetState();

            basePath = Path.Combine(project.ProjectRoot, "mpmissions", project.MpMissionPath);
            profilePath = Path.Combine(project.ProjectRoot, project.ProfileName);

            if (!Directory.Exists(basePath) || IsDirectoryEmpty(basePath))
            {
                Console.WriteLine($"[Economy Manager] Mission folder is missing or empty: {basePath}");
                return;
            }


            _paths["cfgeconomycore"] = Path.Combine(basePath, "cfgeconomycore.xml");
            _paths["cfglimitsdefinition"] = Path.Combine(basePath, "cfglimitsdefinition.xml");
            _paths["cfglimitsdefinitionuser"] = Path.Combine(basePath, "cfglimitsdefinitionuser.xml");
            _paths["cfgenvironment"] = Path.Combine(basePath, "cfgenvironment.xml");
            _paths["territoriesConfig"] = Path.Combine(basePath, "");
            _paths["cfgeventspawns"] = Path.Combine(basePath, "cfgeventspawns.xml");
            _paths["cfgeventgroups"] = Path.Combine(basePath, "cfgeventgroups.xml");
            _paths["CFGGameplay"] = Path.Combine(basePath, "cfggameplay.json");
            _paths["cfgeffectarea"] = Path.Combine(basePath, "cfgeffectarea.json");
            _paths["cfgundergroundtriggers"] = Path.Combine(basePath, "cfgundergroundtriggers.json");
            _paths["cfgbunkerbroadcast"] = Path.Combine(basePath, "cfgbunkerbroadcast.json");
            _paths["cfgplayerspawnpoints"] = Path.Combine(basePath, "cfgplayerspawnpoints.xml");
            _paths["cfgweather"] = Path.Combine(basePath, "cfgweather.xml");
            _paths["cfgignorelist"] = Path.Combine(basePath, "cfgignorelist.xml"); 
            _paths["mapgrouppos"] = Path.Combine(basePath, "mapgrouppos.xml");
            _paths["mapgroupproto"] = Path.Combine(basePath, "mapgroupproto.xml");

            _paths["VanillaTypes"] = Path.Combine(basePath, "db", "types.xml");
            _paths["VanillaEvents"] = Path.Combine(basePath, "db", "events.xml");
            _paths["VanillaEconomy"] = Path.Combine(basePath, "db", "economy.xml");
            _paths["VanillaGlobals"] = Path.Combine(basePath, "db", "globals.xml");
            _paths["VanillaSpawnableTypes"] = Path.Combine(basePath, "cfgspawnabletypes.xml");
            _paths["VanillaRandomPresets"] = Path.Combine(basePath, "cfgrandompresets.xml");

            _paths["ScriptFilesConfig"] = Path.Combine(basePath, "");
            _paths["UniversalAttachmentDatabase"] = Path.Combine(profilePath, "UniversalAttachments.json");

            LoadFiles();
        }
        private void ResetState()
        {
            HasErrors = false;
            Errors.Clear();
            _paths.Clear();
            ClearWarnings();
            AttachmentDatabase = null;
            _attachmentLookup.Clear();

            eonomyCoreConfig = null;
            cfglimitsdefinitionConfig = null;
            cfglimitsdefinitionuserConfig = null;
            cfgenvironmentConfig = null;
            cfgeventspawnsConfig = null;
            cfgeventgroupsConfig = null;
            economyConfig = null;
            globalsConfig = null;
            TypesConfig = null;
            eventsConfig = null;
            cfgspawnabletypesConfig = null;
            cfgrandompresetsConfig = null;
            CFGGameplayConfig = null;
            cfgeffectareaConfig = null;
            cfgundergroundtriggersConfig = null;
            cfgbunkerbroadcastConfig = null;
            cfgplayerspawnpointsConfig = null;
            cfgweatherConfig = null;
            cfgignorelistConfig = null;
            mapgroupposConfig = null;
            territoriesConfig = null;
            mapgroupprotoConfig = null;
            scriptfilesConfig = null;
        }
        private void LoadConfigWithErrorReport(string name, IConfigLoader config)
        {
            if (config is IParameterizedConfigLoader parameterized)
            {
                string vanillaPath = null;
                List<string> modPaths = new();

                var configMap = new Dictionary<string, (string VanillaKey, string ModKey, string ModdedPathKey)>
                    {
                        { "Types", ("VanillaTypes", "types", "types") },
                        { "Events", ("VanillaEvents", "events", "events") },
                        { "Economy", ("VanillaEconomy", "economy", "economy") },
                        { "Globals", ("VanillaGlobals", "globals", "globals") },
                        { "SpawnableTypes", ("VanillaSpawnableTypes", "spawnabletypes", "spawnabletypes") },
                        { "Messages", ("VanillaMessages", "messages", "messages") },
                        { "RandomPresets", ("VanillaRandomPresets", "randompresets", "randompresets") },
                    };

                if (configMap.TryGetValue(name, out var configEntry) &&
                    _paths.TryGetValue(configEntry.VanillaKey, out vanillaPath))
                {
                    modPaths = eonomyCoreConfig?.GetModdedPaths(configEntry.ModdedPathKey) ?? new List<string>();
                }
                else
                {
                    throw new InvalidOperationException($"Unknown advanced config type '{name}' or missing path.");
                }

                parameterized.Load(basePath, vanillaPath, modPaths);
            }
            else
            {
                config.Load();
            }

            if (config.HasErrors)
            {
                HasErrors = true;
                Errors.AddRange(config.Errors.Select(e => $"[{name}] {e}"));
            }
        }

        private void LoadFiles()
        {
            Console.WriteLine($"\n[Economy Manager] Loading all base economy files associated with the current Project.");

            eonomyCoreConfig = new economyCoreConfig(_paths["cfgeconomycore"]);
            LoadConfigWithErrorReport("cfgeconomycore", eonomyCoreConfig);

            cfglimitsdefinitionConfig = new cfglimitsdefinitionConfig(_paths["cfglimitsdefinition"]);
            LoadConfigWithErrorReport("cfglimitsdefinition", cfglimitsdefinitionConfig);

            cfglimitsdefinitionuserConfig = new cfglimitsdefinitionuserConfig(_paths["cfglimitsdefinitionuser"]);
            LoadConfigWithErrorReport("cfglimitsdefinitionuser", cfglimitsdefinitionuserConfig);

            // Types and map group prototypes may only use flags declared in the two definition files
            var definedFlags = DefinedFlags.From(cfglimitsdefinitionConfig, cfglimitsdefinitionuserConfig);
            if (definedFlags == null)
                Console.WriteLine("[Economy Manager] Limits definitions didn't load cleanly, so undefined flags won't be removed from types or map group prototypes.");

            cfgenvironmentConfig = new CfgenvironmentConfig(_paths["cfgenvironment"]);
            LoadConfigWithErrorReport("cfgenvironment", cfgenvironmentConfig);

            territoriesConfig = new TerritoriesConfig(_paths["territoriesConfig"]);
            LoadConfigWithErrorReport("territoriesConfig", territoriesConfig);

            cfgeventspawnsConfig = new cfgeventspawnsConfig(_paths["cfgeventspawns"]);
            LoadConfigWithErrorReport("cfgeventspawns", cfgeventspawnsConfig);

            cfgeventgroupsConfig = new cfgeventgroupsConfig(_paths["cfgeventgroups"]);
            LoadConfigWithErrorReport("cfgeventgroups", cfgeventgroupsConfig);

            CFGGameplayConfig = new CFGGameplayConfig(_paths["CFGGameplay"]);
            LoadConfigWithErrorReport("CFGGameplay", CFGGameplayConfig);

            cfgeffectareaConfig = new CfgeffectareaConfig(_paths["cfgeffectarea"]);
            LoadConfigWithErrorReport("cfgeffectarea", cfgeffectareaConfig);

            cfgundergroundtriggersConfig = new cfgundergroundtriggersConfig(_paths["cfgundergroundtriggers"]);
            LoadConfigWithErrorReport("cfgundergroundtriggers", cfgundergroundtriggersConfig);

            // Optional (Nasdara onwards): without it the game uses the copy inside the world's PBO,
            // so only load it when the mission has one rather than creating it
            LoadBunkerBroadcastIfPresent();

            cfgplayerspawnpointsConfig = new cfgplayerspawnpointsConfig(_paths["cfgplayerspawnpoints"]);
            LoadConfigWithErrorReport("cfgplayerspawnpoints", cfgplayerspawnpointsConfig);

            cfgweatherConfig = new cfgweatherConfig(_paths["cfgweather"]);
            LoadConfigWithErrorReport("cfgweather", cfgweatherConfig);

            cfgignorelistConfig = new cfgignorelistConfig(_paths["cfgignorelist"]);
            LoadConfigWithErrorReport("cfgignorelist", cfgignorelistConfig);

            mapgroupposConfig = new mapgroupposConfig(_paths["mapgrouppos"]);
            LoadConfigWithErrorReport("mapgrouppos", mapgroupposConfig);

            mapgroupprotoConfig = new mapgroupprotoConfig(_paths["mapgroupproto"]) { DefinedFlags = definedFlags };
            LoadConfigWithErrorReport("mapgroupproto", mapgroupprotoConfig);

            scriptfilesConfig = new scriptfilesConfig(_paths["ScriptFilesConfig"]);
            LoadConfigWithErrorReport("ScriptFilesConfig", scriptfilesConfig);

            Console.WriteLine($"\n**** Starting load of EconomyCore Files Including Vanilla ****");

            economyConfig = new EconomyConfig(basePath);
            LoadConfigWithErrorReport("Economy", economyConfig);

            globalsConfig = new GlobalsConfig(basePath);
            LoadConfigWithErrorReport("Globals", globalsConfig);

            TypesConfig = new TypesConfig(basePath) { DefinedFlags = definedFlags };
            LoadConfigWithErrorReport("Types", TypesConfig);

            eventsConfig = new EventsConfig(basePath);
            LoadConfigWithErrorReport("Events", eventsConfig);

            cfgspawnabletypesConfig = new CfgSpawnableTypesConfig(basePath);
            LoadConfigWithErrorReport("SpawnableTypes", cfgspawnabletypesConfig);

            cfgrandompresetsConfig = new CfgrandompresetsConfig(basePath);
            LoadConfigWithErrorReport("RandomPresets", cfgrandompresetsConfig);

            Console.WriteLine($"\n**** Starting load of Universal Attachment Database If Available ****");
            LoadUniversalAttachmentDatabase();

            // Only write load-time fixes when everything loaded cleanly, so a file that failed
            // to parse is never overwritten with defaults
            if (!HasErrors)
            {
                try
                {
                    Save();
                }
                catch (Exception ex)
                {
                    // The unsaved fixes stay dirty, so the user is prompted to save them later
                    Console.WriteLine($"[Economy Manager] Could not write load-time fixes: {ex.Message}");
                }
            }

            RebuildWarnings();
        }

        private void LoadBunkerBroadcastIfPresent()
        {
            cfgbunkerbroadcastConfig = null;
            if (File.Exists(_paths["cfgbunkerbroadcast"]))
            {
                cfgbunkerbroadcastConfig = new cfgbunkerbroadcastConfig(_paths["cfgbunkerbroadcast"]);
                LoadConfigWithErrorReport("cfgbunkerbroadcast", cfgbunkerbroadcastConfig);
            }
        }
        // Creates cfgbunkerbroadcast.json with the game's defaults for a mission that doesn't have one yet
        public cfgbunkerbroadcastConfig CreateBunkerBroadcastConfig()
        {
            if (cfgbunkerbroadcastConfig != null)
                return cfgbunkerbroadcastConfig;

            cfgbunkerbroadcastConfig = new cfgbunkerbroadcastConfig(_paths["cfgbunkerbroadcast"]);
            LoadConfigWithErrorReport("cfgbunkerbroadcast", cfgbunkerbroadcastConfig);
            return cfgbunkerbroadcastConfig;
        }

        private void LoadUniversalAttachmentDatabase()
        {
            _attachmentLookup.Clear();
            AttachmentDatabase = null;

            if (!_paths.TryGetValue("UniversalAttachmentDatabase", out string filePath))
                return;

            if (!File.Exists(filePath))
            {
                Console.WriteLine(
                $"[Economy Manager] Universal Attachment Database not found: {filePath}");
                return;
            }

            try
            {
                AttachmentDatabase = JsonSerializer.Deserialize<UniversalAttachmentDump>(File.ReadAllText(filePath));

                if (AttachmentDatabase?.Items == null)
                    return;

                foreach (DumpItem item in AttachmentDatabase.Items)
                {
                    if (!string.IsNullOrWhiteSpace(item.name))
                        _attachmentLookup[item.name] = item;
                }

                Console.WriteLine( $"[Economy Manager] Loaded {AttachmentDatabase.Items.Count} attachment definitions.");
            }
            catch (Exception ex)
            {
                // Only a warning: the editor never saves this file, so it can't be overwritten,
                // and the economy files can still be edited without it
                Console.WriteLine($"[Economy Manager] Failed to load attachment database: {ex.Message}");
                AttachmentDatabase = null;
                _attachmentLookup.Clear();
            }
        }

        public IEnumerable<string> Save()
        {
            var configs = new object[]
            {
                eonomyCoreConfig,
                cfglimitsdefinitionConfig,
                cfglimitsdefinitionuserConfig,
                cfgenvironmentConfig,
                cfgeventspawnsConfig,
                cfgeventgroupsConfig,
                CFGGameplayConfig,
                cfgeffectareaConfig,
                cfgundergroundtriggersConfig,
                cfgbunkerbroadcastConfig,
                economyConfig,
                globalsConfig,
                TypesConfig,
                eventsConfig,
                cfgspawnabletypesConfig,
                cfgrandompresetsConfig,
                cfgplayerspawnpointsConfig,
                cfgweatherConfig,
                cfgignorelistConfig,
                mapgroupposConfig,
                territoriesConfig,
                mapgroupprotoConfig,
                scriptfilesConfig
            };

            var savedFiles = new List<string>();
            var projectManager = AppServices.GetRequired<ProjectManager>();
            var uploadTracker = AppServices.GetRequired<UploadTrackerService>();
            foreach (var obj in configs)
            {
                if (obj is IConfigLoader config)
                {
                    if (!CanSave(config))
                        continue;

                    IEnumerable<string> savedfiles = config.Save();
                    if (savedfiles.Count() > 0)
                    {
                        savedFiles.AddRange(savedfiles);
                        uploadTracker.MarkForUpload(projectManager.CurrentProject.ProjectName, savedfiles);
                    }
                }
            }
            savedFiles.AddRange(DeleteEmptyDirectoriesFromPath(basePath));
            RebuildWarnings();
            return savedFiles;
        }
        // Saves one config straight away (used by edits that must be written immediately)
        // and queues the written files for upload, as Save() does for everything
        public IEnumerable<string> SaveConfig(IConfigLoader config)
        {
            if (config == null || !CanSave(config))
                return Array.Empty<string>();

            var savedFiles = config.Save().ToList();
            if (savedFiles.Count > 0)
            {
                AppServices.GetRequired<UploadTrackerService>().MarkForUpload(
                    AppServices.GetRequired<ProjectManager>().CurrentProject.ProjectName, savedFiles);
            }
            return savedFiles;
        }
        // A single file that failed to load holds defaults in place of its real contents,
        // so saving it would overwrite the real file. Multi-file configs skip just the files
        // that failed (see IHasLoadErrors), so the rest of them can still be saved.
        private static bool CanSave(IConfigLoader config)
        {
            if (!config.HasErrors)
                return true;

            bool isMultiFile = config.GetType().GetInterfaces().Any(i =>
                i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IMultiFileConfigLoader<>));
            if (isMultiFile)
                return true;

            Console.WriteLine($"[Save] Skipped {config.FileName}: it didn't load cleanly, so saving would overwrite the real file.");
            return false;
        }
        public bool needToSave()
        {
            bool needtosave = false;
            var configs = new object[]
            {
                eonomyCoreConfig,
                cfglimitsdefinitionConfig,
                cfglimitsdefinitionuserConfig,
                cfgenvironmentConfig,
                cfgeventspawnsConfig,
                cfgeventgroupsConfig,
                CFGGameplayConfig,
                cfgeffectareaConfig,
                cfgundergroundtriggersConfig,
                cfgbunkerbroadcastConfig,
                economyConfig,
                globalsConfig,
                TypesConfig,
                eventsConfig,
                cfgspawnabletypesConfig,
                cfgrandompresetsConfig,
                cfgplayerspawnpointsConfig,
                cfgweatherConfig,
                cfgignorelistConfig,
                mapgroupposConfig,
                territoriesConfig,
                mapgroupprotoConfig,
                scriptfilesConfig
            };
            foreach (var obj in configs)
            {
                if (obj is not IConfigLoader config)
                    continue;
                if (config.NeedToSave())
                    needtosave = true;
            }
            return needtosave;
        }
        private List<string> DeleteEmptyDirectoriesFromPath(string rootPath)
        {
            var removedFolders = new List<string>();

            if (!Directory.Exists(rootPath))
                return removedFolders;

            var directories = Directory
                .GetDirectories(rootPath, "*", SearchOption.AllDirectories)
                .OrderByDescending(d => d.Count(c =>
                    c == Path.DirectorySeparatorChar || c == Path.AltDirectorySeparatorChar))
                .ToList();

            foreach (var dir in directories)
            {
                if (!Directory.EnumerateFileSystemEntries(dir).Any())
                {
                    Directory.Delete(dir);
                    var relativePath = Path.GetRelativePath(rootPath, dir);
                    removedFolders.Add("Empty Folder Removed " + relativePath);
                }
            }

            return removedFolders;
        }
        // ---------------------------------------------------------------------------------------------
        // Definition flags: renaming or deleting one in cfglimitsdefinition.xml / cfglimitsdefinitionuser.xml
        // has to be applied everywhere the flag is used. Otherwise the next load's clean-up would strip the
        // old name from every type and prototype. Each method returns how many references it changed.
        // ---------------------------------------------------------------------------------------------
        public int RenameDefinitionFlag(DefinitionFlagKind kind, string oldName, string newName)
        {
            return UpdateFlagReferences(kind, oldName, newName, out _);
        }
        public int RemoveDefinitionFlag(DefinitionFlagKind kind, string name)
        {
            return UpdateFlagReferences(kind, name, null, out _);
        }
        // emptiedUserFlags lists the user usage/value flags that only contained this flag and are now empty,
        // so the caller can tell the user to delete them
        public int RemoveDefinitionFlag(DefinitionFlagKind kind, string name, out List<string> emptiedUserFlags)
        {
            return UpdateFlagReferences(kind, name, null, out emptiedUserFlags);
        }
        // True when the definition list for this kind already has the name, so a rename or add would duplicate it
        public bool DefinitionFlagExists(DefinitionFlagKind kind, string name)
        {
            var defs = cfglimitsdefinitionConfig?.Data;
            var userDefs = cfglimitsdefinitionuserConfig?.Data;
            return kind switch
            {
                DefinitionFlagKind.Category => defs?.categories.Any(x => x.name == name) == true,
                DefinitionFlagKind.Tag => defs?.tags.Any(x => x.name == name) == true,
                DefinitionFlagKind.Usage => defs?.usageflags.Any(x => x.name == name) == true,
                DefinitionFlagKind.Value => defs?.valueflags.Any(x => x.name == name) == true,
                DefinitionFlagKind.UserUsage => userDefs?.usageflags.Any(x => x.name == name) == true,
                DefinitionFlagKind.UserValue => userDefs?.valueflags.Any(x => x.name == name) == true,
                _ => false
            };
        }
        // Returns baseName, or baseName 2, 3... so a newly added definition never duplicates an existing one
        public string GetUniqueDefinitionFlagName(DefinitionFlagKind kind, string baseName)
        {
            string name = baseName;
            for (int n = 2; DefinitionFlagExists(kind, name); n++)
                name = $"{baseName} {n}";
            return name;
        }
        // newName null = remove the flag
        private int UpdateFlagReferences(DefinitionFlagKind kind, string oldName, string? newName, out List<string> emptiedUserFlags)
        {
            emptiedUserFlags = new List<string>();
            if (string.IsNullOrEmpty(oldName))
                return 0;

            int changed = 0;

            // Types (vanilla and modded)
            if (TypesConfig != null)
            {
                foreach (TypesFile file in TypesConfig.MutableItems)
                {
                    int before = changed;
                    foreach (TypeEntry type in file.Data.TypeList)
                    {
                        switch (kind)
                        {
                            case DefinitionFlagKind.Category:
                                if (type.Category?.Name == oldName)
                                {
                                    if (newName == null) type.Category = null;
                                    else type.Category.Name = newName;
                                    changed++;
                                }
                                break;
                            case DefinitionFlagKind.Tag:
                                type.Tags = UpdateList(type.Tags, x => x.Name, (x, n) => x.Name = n, oldName, newName, ref changed);
                                break;
                            case DefinitionFlagKind.Usage:
                                type.Usages = UpdateList(type.Usages, x => x.Name, (x, n) => x.Name = n, oldName, newName, ref changed);
                                break;
                            case DefinitionFlagKind.UserUsage:
                                type.Usages = UpdateList(type.Usages, x => x.User, (x, n) => x.User = n, oldName, newName, ref changed);
                                break;
                            case DefinitionFlagKind.Value:
                                type.Values = UpdateList(type.Values, x => x.Name, (x, n) => x.Name = n, oldName, newName, ref changed);
                                break;
                            case DefinitionFlagKind.UserValue:
                                type.Values = UpdateList(type.Values, x => x.User, (x, n) => x.User = n, oldName, newName, ref changed);
                                break;
                        }
                    }
                    if (changed != before)
                        file.IsDirty = true;
                }
            }

            // Map group prototypes. These lists are never null; an empty one writes no elements.
            if (mapgroupprotoConfig?.Data != null)
            {
                foreach (var group in mapgroupprotoConfig.Data.group)
                {
                    switch (kind)
                    {
                        case DefinitionFlagKind.Value:
                            UpdateList(group.value, x => x.name, (x, n) => x.name = n, oldName, newName, ref changed);
                            break;
                        case DefinitionFlagKind.UserValue:
                            UpdateList(group.value, x => x.user, (x, n) => x.user = n, oldName, newName, ref changed);
                            break;
                        case DefinitionFlagKind.Usage:
                            UpdateList(group.usage, x => x.name, (x, n) => x.name = n, oldName, newName, ref changed);
                            break;
                        case DefinitionFlagKind.Category:
                            foreach (var container in group.container)
                                UpdateList(container.category, x => x.name, (x, n) => x.name = n, oldName, newName, ref changed);
                            break;
                        case DefinitionFlagKind.Tag:
                            foreach (var container in group.container)
                                UpdateList(container.tag, x => x.name, (x, n) => x.name = n, oldName, newName, ref changed);
                            break;
                    }
                }
            }

            // User definitions are built from the standard usage and value flags
            if (cfglimitsdefinitionuserConfig?.Data != null)
            {
                if (kind == DefinitionFlagKind.Usage)
                {
                    foreach (var user in cfglimitsdefinitionuserConfig.Data.usageflags)
                    {
                        bool hadEntries = user.usage.Count > 0;
                        UpdateList(user.usage, x => x.name, (x, n) => x.name = n, oldName, newName, ref changed);
                        if (hadEntries && user.usage.Count == 0 && user.name != null)
                            emptiedUserFlags.Add(user.name);
                    }
                }
                else if (kind == DefinitionFlagKind.Value)
                {
                    foreach (var user in cfglimitsdefinitionuserConfig.Data.valueflags)
                    {
                        bool hadEntries = user.value.Count > 0;
                        UpdateList(user.value, x => x.name, (x, n) => x.name = n, oldName, newName, ref changed);
                        if (hadEntries && user.value.Count == 0 && user.name != null)
                            emptiedUserFlags.Add(user.name);
                    }
                }
            }

            Console.WriteLine(newName == null
                ? $"[Economy Manager] Removed {kind} '{oldName}' from {changed} place(s)."
                : $"[Economy Manager] Renamed {kind} '{oldName}' to '{newName}' in {changed} place(s).");

            return changed;
        }
        // Renames or removes matching entries. Returns null once removal empties the list, the same as the
        // types editor does when the last tier is unticked, so no empty element group is kept around.
        private static BindingList<T>? UpdateList<T>(BindingList<T>? list, Func<T, string?> getName, Action<T, string> setName,
            string oldName, string? newName, ref int changed)
        {
            if (list == null)
                return null;

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (getName(list[i]) != oldName)
                    continue;

                if (newName == null)
                    list.RemoveAt(i);
                else
                    setName(list[i], newName);
                changed++;
            }

            return list.Count == 0 ? null : list;
        }
        public void SetExternalFiles()
        {
            Console.WriteLine("[Economy Manager] Checking External Data Files");
            checkVanillaSlotNames();
            checkVanillaCharacterClassnames();
        }



        #region Warning
        public void ClearWarnings()
        {
            WarningList.Clear();
        }
        public void AddWarning(EconomyWarning warning)
        {
            if (warning == null)
                return;

            if (string.IsNullOrWhiteSpace(warning.Group))
                warning.Group = EconomyWarning.GetWarningGroup(warning.Code);

            if (string.IsNullOrWhiteSpace(warning.Key))
                warning.Key = $"{warning.Code}|{warning.SourceFile}|{warning.Message}";

            bool exists = WarningList.Any(w => string.Equals(w.Key, warning.Key, StringComparison.OrdinalIgnoreCase));
            if (!exists)
                WarningList.Add(warning);
        }
        public void RebuildWarnings()
        {
            ClearWarnings();

            CheckDuplicateTypes();
            CheckDuplicateEvents();
            //CheckDuplicateSpawnables();
            //CheckDuplicateRandomPresets();

            CheckEmptyFiles();

            CheckTypeEntryWarnings();
            //CheckMissingEventSpawns();
            //CheckMissingEventGroups();
            CheckMissingTerritoryLinks();
            //CheckMissingObjectSpawnerFiles();

            CheckUnusedEventGroups();
            //CheckUnusedRandomPresets();
            //CheckUnusedSpawnableTypes();
            //CheckUnusedTerritoryFiles();

            CheckCeRegistrations();
        }

        private void CheckDuplicateTypes()
        {
            foreach (var file in TypesConfig.MutableItems)
            {
                if (file.Data?.TypeList == null || file.Data.TypeList.Count == 0)
                    continue;

                var duplicates = file.Data.TypeList
                    .GroupBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1);

                foreach (var group in duplicates)
                {
                    foreach (var item in group)
                    {
                        AddWarning(new EconomyWarning
                        {
                            Code = WarningCode.DuplicateTypeName,
                            Title = $"Duplicate type in {file.FileName}: {group.Key}",
                            Message = $"Type '{group.Key}' appears multiple times in '{file.FileName}'.",
                            SourceObject = item,
                            RelatedObject = file,
                            SourceFile = file.FilePath,
                            Key = $"DuplicateTypeName|{file.FilePath}|{group.Key}"
                        });
                    }
                }
            }
        }
        private void CheckDuplicateEvents()
        {
            foreach (var file in eventsConfig.MutableItems)
            {
                if (file.Data?.@event == null || file.Data.@event.Count == 0)
                    continue;

                var duplicates = file.Data.@event
                    .GroupBy(e => e.name, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1);

                foreach (var group in duplicates)
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.DuplicateEventName,
                        Title = $"Duplicate event in {file.FileName}: {group.Key}",
                        Message = $"Event '{group.Key}' appears {group.Count()} times in '{file.FileName}'.",
                        SourceObject = file, // cleaner than per-item spam
                        SourceFile = file.FilePath,
                        Key = $"DuplicateEventName|{file.FilePath}|{group.Key}"
                    });
                }
            }
        }
        private void CheckEmptyFiles()
        {
            foreach (var file in TypesConfig.MutableItems)
            {
                if (file.Data?.TypeList == null || file.Data.TypeList.Count == 0)
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.EmptyTypesFile,
                        Title = $"Empty types file: {file.FileName}",
                        Message = $"'{file.FileName}' contains no types.",
                        SourceObject = file,
                        SourceFile = file.FilePath,
                        Key = $"EmptyTypesFile|{file.FilePath}"
                    });
                }
            }

            foreach (var file in eventsConfig.MutableItems)
            {
                if (file.Data?.@event == null || file.Data.@event.Count == 0)
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.EmptyEventsFile,
                        Title = $"Empty events file: {file.FileName}",
                        Message = $"'{file.FileName}' contains no events.",
                        SourceObject = file,
                        SourceFile = file.FilePath,
                        Key = $"EmptyEventsFile|{file.FilePath}"
                    });
                }
            }
        }
        private void CheckTypeEntryWarnings()
        {
            HashSet<string> validCategories = GetValidCategoryNames();
            HashSet<string> validUsageFlags = GetValidUsageFlagNames();
            HashSet<string> validValueFlags = GetValidValueFlagNames();
            HashSet<string> validTagNames = GetValidTagNames();

            foreach (var file in TypesConfig.MutableItems)
            {
                if (file.Data?.TypeList == null)
                    continue;

                foreach (var type in file.Data.TypeList)
                {
                    CheckSingleTypeEntry(file, type, validCategories, validUsageFlags, validValueFlags, validTagNames);
                }
            }
        }
        private void CheckSingleTypeEntry(
            TypesFile file,
            TypeEntry type,
            HashSet<string> validCategories,
            HashSet<string> validUsageFlags,
            HashSet<string> validValueFlags,
            HashSet<string> validTagNames)
        {
            if (type == null)
                return;

            string typeName = string.IsNullOrWhiteSpace(type.Name) ? "<unnamed>" : type.Name;

            // min > nominal
            if (type.Min > type.Nominal)
            {
                AddWarning(new EconomyWarning
                {
                    Code = WarningCode.InvalidTypeEntry,
                    Title = $"Invalid nominal/min in {file.FileName}: {typeName}",
                    Message = $"Type '{typeName}' has min ({type.Min}) greater than nominal ({type.Nominal}).",
                    SourceObject = type,
                    RelatedObject = file,
                    SourceFile = file.FilePath,
                    Key = $"InvalidTypeEntry|MinGreaterThanNominal|{file.FilePath}|{typeName}"
                });
            }

            // quant min/max
            if (type.QuantMin > type.QuantMax)
            {
                AddWarning(new EconomyWarning
                {
                    Code = WarningCode.InvalidTypeEntry,
                    Title = $"Invalid quantity range in {file.FileName}: {typeName}",
                    Message = $"Type '{typeName}' has quantmin ({type.QuantMin}) greater than quantmax ({type.QuantMax}).",
                    SourceObject = type,
                    RelatedObject = file,
                    SourceFile = file.FilePath,
                    Key = $"InvalidTypeEntry|QuantRange|{file.FilePath}|{typeName}"
                });
            }

            // category
            if (type.Category != null && !string.IsNullOrWhiteSpace(type.Category.Name))
            {
                if (!validCategories.Contains(type.Category.Name))
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.UnknownCategory,
                        Title = $"Unknown category in {file.FileName}: {typeName}",
                        Message = $"Type '{typeName}' uses category '{type.Category.Name}' which is not defined in limits definitions.",
                        SourceObject = type,
                        RelatedObject = file,
                        SourceFile = file.FilePath,
                        Key = $"UnknownCategory|{file.FilePath}|{typeName}|{type.Category.Name}"
                    });
                }
            }

            // usage flags
            if (type.Usages != null)
            {
                foreach (var usage in type.Usages)
                {
                    if (string.IsNullOrWhiteSpace(usage.Name))
                        continue;

                    if (!validUsageFlags.Contains(usage.Name))
                    {
                        AddWarning(new EconomyWarning
                        {
                            Code = WarningCode.UnknownUsageFlag,
                            Title = $"Unknown usage flag in {file.FileName}: {typeName}",
                            Message = $"Type '{typeName}' references usage '{usage.Name}' which is not defined in limits definitions.",
                            SourceObject = type,
                            RelatedObject = usage,
                            SourceFile = file.FilePath,
                            Key = $"UnknownUsageFlag|{file.FilePath}|{typeName}|{usage.Name}"
                        });
                    }
                }
            }

            // value flags
            if (type.Values != null)
            {
                foreach (var value in type.Values)
                {
                    if (string.IsNullOrWhiteSpace(value.Name))
                        continue;

                    if (!validValueFlags.Contains(value.Name))
                    {
                        AddWarning(new EconomyWarning
                        {
                            Code = WarningCode.UnknownValueFlag,
                            Title = $"Unknown value flag in {file.FileName}: {typeName}",
                            Message = $"Type '{typeName}' references value '{value.Name}' which is not defined in limits definitions.",
                            SourceObject = type,
                            RelatedObject = value,
                            SourceFile = file.FilePath,
                            Key = $"UnknownValueFlag|{file.FilePath}|{typeName}|{value.Name}"
                        });
                    }
                }
            }

            // tags
            if (type.Tags != null)
            {
                foreach (var tag in type.Tags)
                {
                    if (string.IsNullOrWhiteSpace(tag.Name))
                        continue;

                    if (!validTagNames.Contains(tag.Name))
                    {
                        AddWarning(new EconomyWarning
                        {
                            Code = WarningCode.UnknownTag,
                            Title = $"Unknown tag in {file.FileName}: {typeName}",
                            Message = $"Type '{typeName}' references tag '{tag.Name}' which is not defined in limits definitions.",
                            SourceObject = type,
                            RelatedObject = tag,
                            SourceFile = file.FilePath,
                            Key = $"UnknownTag|{file.FilePath}|{typeName}|{tag.Name}"
                        });
                    }
                }
            }
        }
        private HashSet<string> GetValidCategoryNames()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (cfglimitsdefinitionConfig?.Data?.categories != null)
            {
                foreach (var item in cfglimitsdefinitionConfig.Data.categories)
                    result.Add(item.name);
            }

            return result;
        }
        private HashSet<string> GetValidUsageFlagNames()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (cfglimitsdefinitionConfig?.Data?.usageflags != null)
            {
                foreach (var item in cfglimitsdefinitionConfig.Data.usageflags)
                    result.Add(item.name);
            }

            if (cfglimitsdefinitionuserConfig?.Data?.usageflags != null)
            {
                foreach (var item in cfglimitsdefinitionuserConfig.Data.usageflags)
                    result.Add(item.name);
            }

            return result;
        }
        private HashSet<string> GetValidValueFlagNames()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (cfglimitsdefinitionConfig?.Data?.valueflags != null)
            {
                foreach (var item in cfglimitsdefinitionConfig.Data.valueflags)
                    result.Add(item.name);
            }

            if (cfglimitsdefinitionuserConfig?.Data?.valueflags != null)
            {
                foreach (var item in cfglimitsdefinitionuserConfig.Data.valueflags)
                    result.Add(item.name);
            }

            return result;
        }
        private HashSet<string> GetValidTagNames()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (cfglimitsdefinitionConfig?.Data?.tags != null)
            {
                foreach (var item in cfglimitsdefinitionConfig.Data.tags)
                    result.Add(item.name);
            }

            return result;
        }
        private void CheckUnusedEventGroups()
        {
            var usedGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var evtSpawn in cfgeventspawnsConfig.Data.@event)
            {
                if (evtSpawn.pos == null)
                    continue;

                foreach (var pos in evtSpawn.pos)
                {
                    if (!string.IsNullOrWhiteSpace(pos.group))
                        usedGroups.Add(pos.group);
                }
            }

            foreach (var group in cfgeventgroupsConfig.Data.group)
            {
                if (!usedGroups.Contains(group.name))
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.UnusedEventGroup,
                        Title = $"Unused event group: {group.name}",
                        Message = $"Event group '{group.name}' is not referenced by any event spawn position.",
                        SourceObject = group,
                        SourceFile = cfgeventgroupsConfig.FilePath,
                        Key = $"UnusedEventGroup|{group.name}"
                    });
                }
            }
        }
        private void CheckMissingTerritoryLinks()
        {
            if (cfgenvironmentConfig?.Data?.territories?.territory == null)
                return;

            foreach (var territoryRef in cfgenvironmentConfig.Data.territories.territory)
            {
                var usable = cfgenvironmentConfig.Data.territories.GetUsableFile(territoryRef.file.usable);

                if (usable == null)
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.MissingTerritoryFile,
                        Title = $"Missing usable territory file for {territoryRef.name}",
                        Message = $"Territory '{territoryRef.name}' does not resolve to a usable file in cfgenvironment.xml.",
                        SourceObject = territoryRef,
                        SourceFile = cfgenvironmentConfig.FilePath,
                        Key = $"MissingTerritoryFile|{territoryRef.name}|unresolved"
                    });
                    continue;
                }

                bool exists = territoriesConfig.MutableItems.Any(t =>
                    string.Equals(Path.GetFileName(t.FilePath), Path.GetFileName(usable.path), StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(t.FileName, Path.GetFileName(usable.path), StringComparison.OrdinalIgnoreCase));

                if (!exists)
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.MissingTerritoryFile,
                        Title = $"Missing territory file: {usable.path}",
                        Message = $"Territory '{territoryRef.name}' points to '{usable.path}', but no loaded territory file matches it.",
                        SourceObject = territoryRef,
                        RelatedFile = usable.path,
                        SourceFile = cfgenvironmentConfig.FilePath,
                        Key = $"MissingTerritoryFile|{territoryRef.name}|{usable.path}"
                    });
                }
            }
        }
        private void CheckCeRegistrations()
        {
            var registered = new HashSet<string>(
                eonomyCoreConfig.Data.ce
                    .SelectMany(ce => ce.file.Select(f => NormalizeCeKey(ce.folder, f.name))),
                StringComparer.OrdinalIgnoreCase);

            foreach (var file in TypesConfig.MutableItems)
            {
                if (!file.IsModded)
                    continue;

                var key = NormalizeCeKey(file.ModFolder, file.FileName);
                if (!registered.Contains(key))
                {
                    AddWarning(new EconomyWarning
                    {
                        Code = WarningCode.FileExistsButNotRegistered,
                        Title = $"Unregistered CE file: {file.FileName}",
                        Message = $"Custom file '{file.FileName}' exists but is not registered in cfgeconomycore.xml.",
                        SourceObject = file,
                        SourceFile = file.FilePath,
                        Key = $"FileExistsButNotRegistered|{key}"
                    });
                }
            }
        }
        private string NormalizeCeKey(string folder, string name)
        {
            folder ??= string.Empty;
            name ??= string.Empty;

            string combined = Path.Combine(folder, name)
                .Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)
                .Trim();

            return combined;
        }
        public DumpItem? GetAttachmentItem(string className)
        {
            return _attachmentLookup.GetValueOrDefault(className);
        }
        #endregion

        private void checkVanillaCharacterClassnames()
        {
            string filePath = "Data\\VanillaCharacterClassnames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> fileCharacterClassnames = new List<string>();

            if (File.Exists(filePath))
            {
                fileCharacterClassnames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string slot in VanillaCharacterClassnames)
            {
                if (!fileCharacterClassnames.Contains(slot))
                {
                    fileCharacterClassnames.Add(slot);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, fileCharacterClassnames);
            }
        }
        private void checkVanillaSlotNames()
        {
            string filePath = "Data\\VanillaSlotNames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> fileSlotNames = new List<string>();

            if (File.Exists(filePath))
            {
                fileSlotNames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string slot in VanillaSlotNames)
            {
                if (!fileSlotNames.Contains(slot))
                {
                    fileSlotNames.Add(slot);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, fileSlotNames);
            }

        }
        static List<string> VanillaSlotNames = new List<string>()
        {
            "Armband",
            "Back",
            "Body",
            "Cargo",
            "Eyewear",
            "Feet",
            "Gloves",
            "Hands",
            "Headgear",
            "Hips",
            "LeftHand",
            "Legs",
            "Mask",
            "shoulderL",
            "shoulderR",
            "Vest",
        };
        static List<string> VanillaCharacterClassnames = new List<string>()
        {
            "SurvivorF_Baty",
            "SurvivorF_Eva",
            "SurvivorF_Frida",
            "SurvivorF_Gabi",
            "SurvivorF_Helga",
            "SurvivorF_Irena",
            "SurvivorF_Judy",
            "SurvivorF_Keiko",
            "SurvivorF_Linda",
            "SurvivorF_Maria",
            "SurvivorF_Naomi",
            "SurvivorM_Denis",
            "SurvivorM_Boris",
            "SurvivorM_Cyril",
            "SurvivorM_Elias",
            "SurvivorM_Francis",
            "SurvivorM_Guo",
            "SurvivorM_Hassan",
            "SurvivorM_Indar",
            "SurvivorM_Jose",
            "SurvivorM_Kaito",
            "SurvivorM_Lewis",
            "SurvivorM_Manua",
            "SurvivorM_Mirek",
            "SurvivorM_Niki",
            "SurvivorM_Oliver",
            "SurvivorM_Peter",
            "SurvivorM_Quinn",
            "SurvivorM_Rolf",
            "SurvivorM_Seth",
            "SurvivorM_Taiki"
        };
        public const string GetXYZScript = @"
void GetXYZMap()
{
    const float MAP_X = <MAP_X>;
    const float MAP_Z = <MAP_Z>;
    const float RESOLUTION = <RESOLUTION>;

    DeleteFile(""$profile:map_output.txt"");
    FileHandle fh = OpenFile(""$profile:map_output.txt"", FileMode.WRITE);

    float x, z;
    while (x < MAP_X) {
        while (z < MAP_Z) {
            vector point = Vector(x, GetGame().SurfaceY(x, z), z);
            FPrintln(fh, point.ToString(false));
            z += RESOLUTION;
        }

        z = 0;
        x += RESOLUTION;
    }

    CloseFile(fh);
}
";
        public const string DumpAttchScript = @"

class DumpItemOutputs
{
	ref array<ref DumpItem> Items = {};
}

class DumpItem
{
	string name;
	string configRoot;

	string displayName;
	string description;
	string parentClass;

	ref TStringArray bullets = {};
	ref TStringArray magazines = {};

	ref array<ref DumpSlot> attachmentSlots = {};
}

class DumpSlot
{
	string slotName;
	ref TStringArray compatibleItems = {};
}

//Helper classes
bool EndsWith(string str, string suffix)
{
	if (str.Length() < suffix.Length())
		return false;

	return str.Substring(str.Length() - suffix.Length(), suffix.Length()) == suffix;
}
bool StartsWith(string str, string suffix)
{
  if (str.Length() < suffix.Length())
    return false;
   
  return str.Substring(0,suffix.Length()) == suffix;
}
// Slot names are case-insensitive in config (e.g. ""WeaponOptics"" vs ""weaponOptics"")
string SlotKey(string slot)
{
	string key = slot;
	key.ToLower();
	return key;
}
bool SkipClass(string className)
{
	if (className == string.Empty) return true;

	string exactMatches[] = { ""Magnum_Ejector"", ""Magnum_Cylinder"", ""Mode_Single"", ""DamageSystem"", ""access"", ""DefaultWeapon"", ""PistolCore"", ""RifleCore"", ""LauncherCore"" };
	foreach (string m : exactMatches)
	{
		if (className == m) return true;
	}

	string prefixes[] = { ""SurvivorM"", ""SurvivorF"", ""ZmbM"", ""ZmbF"", ""Groza"", ""RevolverCylinder"", ""RevolverEjector"" };
	foreach (string p : prefixes)
	{
		if (StartsWith(className, p)) return true;
	}

	string suffixes[] = { ""Base"", ""ColorBase"", ""Debug"", ""TESTBED"" };
	foreach (string s : suffixes)
	{
		if (EndsWith(className, s)) return true;
	}

	return false;
}
void DumpUniversalAttachments()
{
	Print(""Building Universal Attachment Dump..."");
	DumpItemOutputs output = new DumpItemOutputs();
	map<string, ref TStringArray> attachmentMap = new map<string, ref TStringArray>();
	BuildAttachmentMap(attachmentMap);
	DumpConfigRoot(""CfgWeapons"", attachmentMap, output);
	DumpConfigRoot(""CfgVehicles"", attachmentMap, output);
	JsonFileLoader<DumpItemOutputs>.JsonSaveFile(""$profile:\\UniversalAttachments.json"", output);
	Print(""Universal Attachment Dump Complete. Items: ""+ output.Items.Count());
}
void BuildAttachmentMap(map<string, ref TStringArray> attachmentMap)
{
	BuildAttachmentMapRoot(""CfgVehicles"", attachmentMap);
	BuildAttachmentMapRoot(""CfgWeapons"", attachmentMap);
}
void BuildAttachmentMapRoot(string root,map<string, ref TStringArray> attachmentMap)
{
	for (int i = 0; i < GetGame().ConfigGetChildrenCount(root); i++)
	{
		string className;
		GetGame().ConfigGetChildName(root, i, className);

		if (className == string.Empty || SkipClass(className))
			continue;

		TStringArray slots = {};

		switch (GetGame().ConfigGetType(root + "" "" + className + "" inventorySlot""))
		{
			case CT_ARRAY:
			{
				GetGame().ConfigGetTextArray(root + "" "" + className + "" inventorySlot"", slots);

				foreach (string slot1 : slots)
				{
					if (slot1 == string.Empty)
						continue;

					string key1 = SlotKey(slot1);
					if (!attachmentMap[key1])
						attachmentMap[key1] = new TStringArray();

					if (attachmentMap[key1].Find(className) == -1)
						attachmentMap[key1].Insert(className);
				}
				break;
			}

			case CT_STRING:
			{
				string slot;

				GetGame().ConfigGetText(root + "" "" + className + "" inventorySlot"", slot);

				if (slot == string.Empty)
					continue;

				string key = SlotKey(slot);
				if (!attachmentMap[key])
					attachmentMap[key] = new TStringArray();

				if (attachmentMap[key].Find(className) == -1)
					attachmentMap[key].Insert(className);

				break;
			}
		}
	}
}
void DumpConfigRoot(string root,map<string, ref TStringArray> attachmentMap, DumpItemOutputs output)
{
	for (int i = 0; i < GetGame().ConfigGetChildrenCount(root); i++)
	{
		string className;
		GetGame().ConfigGetChildName(root, i, className);

		if (className == string.Empty || SkipClass(className))
			continue;

		DumpItem item = new DumpItem();

		item.name = className;
		item.configRoot = root;

		item.displayName = className;
		GetGame().ConfigGetText(root + "" "" + className + "" displayName"",item.displayName);
		item.description = """";
		GetGame().ConfigGetText(root + "" "" + className + "" descriptionShort"",item.description);
		GetGame().ConfigGetBaseName(root + "" "" + className,item.parentClass);
		GetGame().ConfigGetTextArray(root + "" "" + className + "" chamberableFrom"",item.bullets);
		GetGame().ConfigGetTextArray(root + "" "" + className + "" magazines"",item.magazines);
		TStringArray slots = {};
		GetGame().ConfigGetTextArray(root + "" "" + className + "" attachments"",slots);

		foreach (string slot : slots)
		{
			if (slot == string.Empty)
				continue;

			DumpSlot slotDump = new DumpSlot();
			slotDump.slotName = slot;

			string slotKey = SlotKey(slot);
			if (attachmentMap[slotKey])
			{
				foreach (string attachment : attachmentMap[slotKey])
				{
					if (SkipClass(attachment))
						continue;

					if (slotDump.compatibleItems.Find(attachment) == -1)
						slotDump.compatibleItems.Insert(attachment);
				}
			}

			slotDump.compatibleItems.Sort();
			item.attachmentSlots.Insert(slotDump);
		}

		if (item.attachmentSlots.Count() == 0 &&item.bullets.Count() == 0 &&item.magazines.Count() == 0)
		{
			continue;
		}
		output.Items.Insert(item);
	}
}
";
    }
}

using Day2eEditor;
using System.Diagnostics;
using System.Reflection;


namespace ExpansionPlugin
{
    public class ExpansionManager
    {
        public readonly Dictionary<string, string> _paths = new();
        public string basePath { get; set; }
        public string profilePath { get; set; }
        public bool HasErrors { get; set; }
        public List<string> Errors = new List<string>();

        public ExpansionLoadoutConfig ExpansionLoadoutConfig { get; set; }
        public ExpansionLootDropConfig ExpansionLootDropConfig { get; set; }
        public ExpansionMissionsConfig ExpansionMissionsConfig { get; set; }
        public ExpansionP2pMarketTradersConfig ExpansionP2pMarketTradersConfig { get; set; }  
        public ExpansionPersonalStorageContainersConfig ExpansionPersonalStorageContainersConfig { get; set; }
        public ExpansionAirdropConfig ExpansionAirdropConfig { get; set; }
        public ExpansionAIConfig ExpansionAIConfig { get; set; }
        public ExpansionAILocationConfig ExpansionAILocationConfig { get; set; }
        public ExpansionAIPatrolConfig ExpansionAIPatrolConfig { get; set; }
        public ExpansionBaseBuildingConfig ExpansionBaseBuildingConfig { get; set; }
        public ExpansionBookConfig ExpansionBookConfig { get; set; }
        public ExpansionChatConfig ExpansionChatConfig { get; set; }
        public ExpansionCoreConfig ExpansionCoreConfig { get; set; }
        public ExpansionDamageSystemConfig ExpansionDamageSystemConfig { get; set; }
        public ExpansionGarageConfig ExpansionGarageConfig { get; set; }
        public ExpansionGeneralConfig ExpansionGeneralConfig { get; set; }
        public ExpansionHardlineConfig ExpansionHardlineConfig { get; set; }
        public ExpansionHardlinePlayerDataConfig ExpansionHardlinePlayerDataConfig { get; set;  }
        public ExpansionLogsConfig ExpansionLogsConfig { get; set; }
        public ExpansionMapConfig ExpansionMapConfig { get; set; }
        public ExpansionMarketSettingsConfig ExpansionMarketSettingsConfig { get; set; }
        public ExpansionMarketTraderZoneConfig ExpansionMarketTraderZoneConfig { get; set; }    
        public ExpansionMarketCategoryConfig ExpansionMarketCategoryConfig { get; set; }
        public ExpansionMarketTraderConfig ExpansionMarketTraderConfig { get; set; }
        public ExpansionMarketTraderMapsConfig ExpansionMarketTraderMapsConfig { get; set; }
        public ExpansionMissionSettingsConfig ExpansionMissionConfig { get; set; }
        public ExpansionMonitoringConfig ExpansionMonitoringConfig { get; set; }
        public ExpansionNameTagsConfig ExpansionNameTagsConfig { get; set; }
        public ExpansionNotificationSchedulerConfig ExpansionNotificationSchedulerConfig { get; set; }
        public ExpansionNotificationConfig ExpansionNotificationConfig { get; set; }
        public ExpansionPartyConfig ExpansionPartyConfig { get; set; }
        public ExpansionP2PMarketConfig ExpansionP2PMarketConfig { get; set; }
        public ExpansionPersonalStorageNewSettingsConfig ExpansionPersonalStorageNewConfig { get; set; }
        public ExpansionPersonalStorageSettingsConfig ExpansionPersonalStorageConfig { get; set; }
        public ExpansionPlayerListConfig ExpansionPlayerListConfig { get; set; }
        public ExpansionQuestConfig ExpansionQuestConfig { get; set; }
        public ExpansionQuestPersistentServerDataConfig ExpansionQuestPersistentServerDataConfig { get; set; }
        public ExpansionQuestNPCDataConfig ExpansionQuestNPCDataConfig { get;set; }
        public ExpansionQuestQuestConfig ExpansionQuestQuestConfig { get; set; }
        public ExpansionQuestObjectiveConfigConfig ExpansionQuestObjectiveConfigConfig { get; set; }
        public ExpansionRaidConfig ExpansionRaidConfig { get; set; }
        public ExpansionSafeZoneConfig ExpansionSafeZoneConfig { get; set; }
        public ExpansionSocialMediaConfig ExpansionSocialMediaConfig { get; set; }
        public ExpansionSpawnConfig ExpansionSpawnConfig { get; set; }
        public ExpansionTerritoryConfig ExpansionTerritoryConfig { get; set; }
        public ExpansionVehiclesConfig ExpansionVehiclesConfig { get; set; }

        public ExpansionManager() { }
        public void SetExpansionStuff()
        {
            basePath = Path.Combine(AppServices.GetRequired<ProjectManager>().CurrentProject.ProjectRoot, "mpmissions", AppServices.GetRequired<ProjectManager>().CurrentProject.MpMissionPath);
            profilePath = Path.Combine(AppServices.GetRequired<ProjectManager>().CurrentProject.ProjectRoot, AppServices.GetRequired<ProjectManager>().CurrentProject.ProfileName);


            //Multiple files. not settings files,
            _paths["ExpansionLoadouts"] = Path.Combine(profilePath, "ExpansionMod", "Loadouts");
            _paths["ExpansionLootDrops"] = Path.Combine(profilePath, "ExpansionMod", "AI", "LootDrops");
            _paths["ExpansionMissions"] = Path.Combine(basePath, "expansion", "missions");
            _paths["ExpansionP2PTraders"] = Path.Combine(basePath, "expansion", "p2pmarket");
            _paths["ExpansionPSContainers"] = Path.Combine(basePath, "expansion", "personalstorage");
            _paths["ExpansionHardline"] = Path.Combine(profilePath, "ExpansionMod", "Hardline", "PlayerData");


            //Settings files in profiles
            _paths["AirdropSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "AirdropSettings.json");
            _paths["AISettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "AISettings.json");
            _paths["BookSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "BookSettings.json");
            _paths["ChatSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "ChatSettings.json");
            _paths["CoreSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "CoreSettings.json");
            _paths["DamageSystemSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "DamageSystemSettings.json");
            _paths["GarageSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "GarageSettings.json");
            _paths["GeneralSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "GeneralSettings.json");
            _paths["LogsSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "LogsSettings.json");
            _paths["MissionSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "MissionSettings.json");
            _paths["MonitoringSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "MonitoringSettings.json");
            _paths["NameTagsSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "NameTagsSettings.json");
            _paths["NotificationSchedulerSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "NotificationSchedulerSettings.json");
            _paths["NotificationSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "NotificationSettings.json");
            _paths["PartySettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "PartySettings.json");
            _paths["PersonalStorageNewSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "PersonalStorageNewSettings.json"); 
            _paths["PlayerListSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "PlayerListSettings.json");
            _paths["QuestSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "QuestSettings.json");
            _paths["RaidSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "RaidSettings.json"); 
            _paths["SocialMediaSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "SocialMediaSettings.json");
            _paths["TerritorySettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "TerritorySettings.json");
            _paths["VehicleSettings"] = Path.Combine(profilePath, "ExpansionMod", "settings", "VehicleSettings.json");

            // settings files in missions files
            _paths["AILocationSettings"] = Path.Combine(basePath, "expansion", "settings", "AILocationSettings.json");
            _paths["AIPatrolSettings"] = Path.Combine(basePath, "expansion", "settings", "AIPatrolSettings.json");
            _paths["BaseBuildingSettings"] = Path.Combine(basePath, "expansion", "settings", "BaseBuildingSettings.json");
            _paths["HardlineSettings"] = Path.Combine(basePath, "expansion", "settings", "HardlineSettings.json");
            _paths["MapSettings"] = Path.Combine(basePath, "expansion", "settings", "MapSettings.json");
            _paths["P2PMarketSettings"] = Path.Combine(basePath, "expansion", "settings", "P2PMarketSettings.json"); 
            _paths["PersonalStorageSettings"] = Path.Combine(basePath, "expansion", "settings", "PersonalStorageSettings.json"); 
            _paths["SafeZoneSettings"] = Path.Combine(basePath, "expansion", "settings", "SafeZoneSettings.json");
            _paths["SpawnSettings"] = Path.Combine(basePath, "expansion", "settings", "SpawnSettings.json");

            //Market Files
            _paths["MarketSettings"] = Path.Combine(basePath, "expansion", "settings", "MarketSettings.json");
            _paths["MarketCategories"] = Path.Combine(profilePath, "ExpansionMod", "Market");
            _paths["MarketTraders"] = Path.Combine(profilePath, "ExpansionMod", "Traders");
            _paths["MarketTraderZones"] = Path.Combine(basePath, "expansion", "traderzones");
            _paths["MarketTraderNPCs"] = Path.Combine(basePath, "expansion", "traders");

            //Quest Files
            _paths["QuestPersistentServerData"] = Path.Combine(profilePath, "ExpansionMod", "Quests", "PersistentServerData.json");
            _paths["ExpansionQuestNPCData"] = Path.Combine(profilePath, "ExpansionMod", "Quests", "NPCs");
            _paths["ExpansionQuestQuests"] = Path.Combine(profilePath, "ExpansionMod", "Quests", "Quests");
            _paths["ExpansionQuestObjectives"] = Path.Combine(profilePath, "ExpansionMod", "Quests", "Objectives");

            CreateFolders();
            CheckDefaultLoadoutFiles();
            LoadFiles();
        }
        private void CheckDefaultLoadoutFiles()
        {
            Console.WriteLine($"\n[Expansion Manager] Checking and Creating all default Loadouts if they do not Exist.");

            string loadoutsPath = _paths["ExpansionLoadouts"];
            string loodropsPath = _paths["ExpansionLootDrops"];

            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "BanditLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "EastLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "FireFighterLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "FreshSpawnLoadout.json");

            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "GorkaLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "HumanLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "NBCLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "PlayerFemaleSuitLoadout.json");

            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "PlayerMaleSuitLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "PlayerSurvivorLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "PoliceLoadout.json");

            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "TTSKOLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "WestLoadout.json");
            EnsureLoadoutExists(loadoutsPath, "ExpansionPlugin.Loadouts.Default", "YeetBrigadeLoadout.json");

            EnsureLoadoutExists(loodropsPath, "ExpansionPlugin.Loadouts.Default", "Example.json");
        }
        public bool EnsureLoadoutExists(string folder, string ResourcePath, string fileName)
        {
           
            string path = Path.Combine(folder, fileName);

            if (File.Exists(path))
                return true;

            string resourceName =
                $"{ResourcePath}.{fileName}";

            File.WriteAllText(path, ResourceHelper.ReadText(resourceName));
            Console.WriteLine($"[INFO] {ResourcePath.Split('.').Last()} Loadout Created - {fileName}.");
            return false;
        }
        private void CreateFolders()
        {
            Console.WriteLine("\n[Expansion Manager] Checking and creating folders associated with the Expansion Mod.");

            foreach (var path in _paths.Values)
            {
                var directory = Path.HasExtension(path)
                    ? Path.GetDirectoryName(path)
                    : path;

                if (string.IsNullOrWhiteSpace(directory))
                    continue;

                bool existed = Directory.Exists(directory);

                Directory.CreateDirectory(directory);

                if (!existed)
                    Console.WriteLine($"[INFO] Folder Created - {directory}");
            }
        }
        private void LoadFiles()
        {
            Console.WriteLine($"\n[Expansion Manager] Loading all files associated with the Expansion Mod.");

            ExpansionLoadoutConfig = new ExpansionLoadoutConfig(_paths["ExpansionLoadouts"]);
            LoadConfigWithErrorReport("ExpansionLoadouts", ExpansionLoadoutConfig);

            ExpansionLootDropConfig = new ExpansionLootDropConfig(_paths["ExpansionLootDrops"]);
            LoadConfigWithErrorReport("ExpansionLootDrops", ExpansionLootDropConfig);

            ExpansionMissionsConfig = new ExpansionMissionsConfig(_paths["ExpansionMissions"]);
            LoadConfigWithErrorReport("ExpansionMissions", ExpansionMissionsConfig);

            ExpansionP2pMarketTradersConfig = new ExpansionP2pMarketTradersConfig(_paths["ExpansionP2PTraders"]);
            LoadConfigWithErrorReport("ExpansionP2PTraders", ExpansionP2pMarketTradersConfig);

            ExpansionPersonalStorageContainersConfig = new ExpansionPersonalStorageContainersConfig(_paths["ExpansionPSContainers"]);
            LoadConfigWithErrorReport("ExpansionPSContainers", ExpansionPersonalStorageContainersConfig);

            ExpansionAirdropConfig = new ExpansionAirdropConfig(_paths["AirdropSettings"]);
            LoadConfigWithErrorReport("AirdropSettings", ExpansionAirdropConfig);

            ExpansionAILocationConfig = new ExpansionAILocationConfig(_paths["AILocationSettings"]);
            LoadConfigWithErrorReport("AILocationSettings", ExpansionAILocationConfig);

            ExpansionAIConfig = new ExpansionAIConfig(_paths["AISettings"]);
            LoadConfigWithErrorReport("AISettings", ExpansionAIConfig);

            ExpansionAIPatrolConfig = new ExpansionAIPatrolConfig(_paths["AIPatrolSettings"]);
            LoadConfigWithErrorReport("AIPatrolSettings", ExpansionAIPatrolConfig);

            ExpansionBaseBuildingConfig = new ExpansionBaseBuildingConfig(_paths["BaseBuildingSettings"]);
            LoadConfigWithErrorReport("BaseBuildingSettings", ExpansionBaseBuildingConfig);

            ExpansionBookConfig = new ExpansionBookConfig(_paths["BookSettings"]);
            LoadConfigWithErrorReport("BookSettings", ExpansionBookConfig);

            ExpansionChatConfig = new ExpansionChatConfig(_paths["ChatSettings"]);
            LoadConfigWithErrorReport("ChatSettings", ExpansionChatConfig);

            ExpansionCoreConfig = new ExpansionCoreConfig(_paths["CoreSettings"]);
            LoadConfigWithErrorReport("CoreSettings", ExpansionCoreConfig);

            ExpansionDamageSystemConfig = new ExpansionDamageSystemConfig(_paths["DamageSystemSettings"]);
            LoadConfigWithErrorReport("DamageSystemSettings", ExpansionDamageSystemConfig);

            ExpansionGarageConfig = new ExpansionGarageConfig(_paths["GarageSettings"]);
            LoadConfigWithErrorReport("GarageSettings", ExpansionGarageConfig);

            ExpansionGeneralConfig = new ExpansionGeneralConfig(_paths["GeneralSettings"]);
            LoadConfigWithErrorReport("GeneralSettings", ExpansionGeneralConfig);

            ExpansionHardlineConfig = new ExpansionHardlineConfig(_paths["HardlineSettings"]);
            LoadConfigWithErrorReport("HardlineSettings", ExpansionHardlineConfig);

            ExpansionHardlinePlayerDataConfig = new ExpansionHardlinePlayerDataConfig(_paths["ExpansionHardline"]);
            LoadConfigWithErrorReport("ExpansionHardline", ExpansionHardlinePlayerDataConfig);

            ExpansionLogsConfig = new ExpansionLogsConfig(_paths["LogsSettings"]);
            LoadConfigWithErrorReport("LogsSettings", ExpansionLogsConfig);

            ExpansionMapConfig = new ExpansionMapConfig(_paths["MapSettings"]);
            LoadConfigWithErrorReport("MapSettings", ExpansionMapConfig);

            ExpansionMissionConfig = new ExpansionMissionSettingsConfig(_paths["MissionSettings"]);
            LoadConfigWithErrorReport("MissionSettings", ExpansionMissionConfig);

            ExpansionMonitoringConfig = new ExpansionMonitoringConfig(_paths["MonitoringSettings"]);
            LoadConfigWithErrorReport("MonitoringSettings", ExpansionMonitoringConfig);

            ExpansionNameTagsConfig = new ExpansionNameTagsConfig(_paths["NameTagsSettings"]);
            LoadConfigWithErrorReport("NameTagsSettings", ExpansionNameTagsConfig);

            ExpansionNotificationSchedulerConfig = new ExpansionNotificationSchedulerConfig(_paths["NotificationSchedulerSettings"]);
            LoadConfigWithErrorReport("NotificationSchedulerSettings", ExpansionNotificationSchedulerConfig);

            ExpansionNotificationConfig = new ExpansionNotificationConfig(_paths["NotificationSettings"]);
            LoadConfigWithErrorReport("NotificationSettings", ExpansionNotificationConfig);

            ExpansionPartyConfig = new ExpansionPartyConfig(_paths["PartySettings"]);
            LoadConfigWithErrorReport("PartySettings", ExpansionPartyConfig);

            ExpansionP2PMarketConfig = new ExpansionP2PMarketConfig(_paths["P2PMarketSettings"]);
            LoadConfigWithErrorReport("P2PMarketSettings", ExpansionP2PMarketConfig);

            ExpansionPersonalStorageNewConfig = new ExpansionPersonalStorageNewSettingsConfig(_paths["PersonalStorageNewSettings"]);
            LoadConfigWithErrorReport("PersonalStorageNewSettings", ExpansionPersonalStorageNewConfig);
            
            ExpansionPersonalStorageConfig = new ExpansionPersonalStorageSettingsConfig(_paths["PersonalStorageSettings"]);
            LoadConfigWithErrorReport("PersonalStorageSettings", ExpansionPersonalStorageConfig);

            ExpansionPlayerListConfig = new ExpansionPlayerListConfig(_paths["PlayerListSettings"]);
            LoadConfigWithErrorReport("PlayerListSettings", ExpansionPlayerListConfig);

            ExpansionQuestConfig = new ExpansionQuestConfig(_paths["QuestSettings"]);
            LoadConfigWithErrorReport("QuestSettings", ExpansionQuestConfig);

            ExpansionQuestPersistentServerDataConfig = new ExpansionQuestPersistentServerDataConfig(_paths["QuestPersistentServerData"]);
            LoadConfigWithErrorReport("QuestPersistentServerData", ExpansionQuestPersistentServerDataConfig);

            ExpansionQuestNPCDataConfig = new ExpansionQuestNPCDataConfig(_paths["ExpansionQuestNPCData"]);
            LoadConfigWithErrorReport("ExpansionQuestNPCData", ExpansionQuestNPCDataConfig);

            ExpansionQuestObjectiveConfigConfig = new ExpansionQuestObjectiveConfigConfig(_paths["ExpansionQuestObjectives"]);
            LoadConfigWithErrorReport("ExpansionQuestObjectives", ExpansionQuestObjectiveConfigConfig);

            ExpansionQuestQuestConfig = new ExpansionQuestQuestConfig(_paths["ExpansionQuestQuests"]);
            LoadConfigWithErrorReport("ExpansionQuestQuests", ExpansionQuestQuestConfig);

            ExpansionRaidConfig = new ExpansionRaidConfig(_paths["RaidSettings"]);
            LoadConfigWithErrorReport("RaidSettings", ExpansionRaidConfig);

            ExpansionSafeZoneConfig = new ExpansionSafeZoneConfig(_paths["SafeZoneSettings"]);
            LoadConfigWithErrorReport("SafeZoneSettings", ExpansionSafeZoneConfig);

            ExpansionSocialMediaConfig = new ExpansionSocialMediaConfig(_paths["SocialMediaSettings"]);
            LoadConfigWithErrorReport("SocialMediaSettings", ExpansionSocialMediaConfig);

            ExpansionSpawnConfig = new ExpansionSpawnConfig(_paths["SpawnSettings"]);
            LoadConfigWithErrorReport("SpawnSettings", ExpansionSpawnConfig);

            ExpansionTerritoryConfig = new ExpansionTerritoryConfig(_paths["TerritorySettings"]);
            LoadConfigWithErrorReport("TerritorySettings", ExpansionTerritoryConfig);

            ExpansionVehiclesConfig = new ExpansionVehiclesConfig(_paths["VehicleSettings"]);
            LoadConfigWithErrorReport("VehicleSettings", ExpansionVehiclesConfig);

            ExpansionMarketSettingsConfig = new ExpansionMarketSettingsConfig(_paths["MarketSettings"]);
            LoadConfigWithErrorReport("MarketSettings", ExpansionMarketSettingsConfig);

            ExpansionMarketCategoryConfig = new ExpansionMarketCategoryConfig(_paths["MarketCategories"]);
            LoadConfigWithErrorReport("MarketCategories", ExpansionMarketCategoryConfig);

            ExpansionMarketTraderConfig = new ExpansionMarketTraderConfig(_paths["MarketTraders"]);
            LoadConfigWithErrorReport("MarketTraders", ExpansionMarketTraderConfig);

            ExpansionMarketTraderZoneConfig = new ExpansionMarketTraderZoneConfig(_paths["MarketTraderZones"]);
            LoadConfigWithErrorReport("MarketTraderZones", ExpansionMarketTraderZoneConfig);

            ExpansionMarketTraderMapsConfig = new ExpansionMarketTraderMapsConfig(_paths["MarketTraderNPCs"]);
            LoadConfigWithErrorReport("MarketTraderNPCs", ExpansionMarketTraderMapsConfig);

            // Saves the fixes made while loading (version updates and so on). Skipped when a file failed
            // to load: that file's entry holds blank defaults, and saving it would overwrite the real file.
            if (HasErrors)
                Console.WriteLine("\n[Expansion Manager] Files failed to load, so nothing was saved. Fix the errors above and reopen the Expansion Manager.");
            else
                Save();
        }
        private void LoadConfigWithErrorReport(string name, IConfigLoader config)
        {
            config.Load();

            // Check the error list as well as the flag: some load errors are recorded without setting it
            if (config.HasErrors || config.Errors.Count > 0)
            {
                HasErrors = true;
                Errors.AddRange(config.Errors.Select(e => $"[{name}] {e}"));
            }
        }
        public IEnumerable<string> Save()
        {
            var configs = new object[]
            {
                ExpansionLoadoutConfig,
                ExpansionLootDropConfig,
                ExpansionMissionsConfig,
                ExpansionP2pMarketTradersConfig,
                ExpansionPersonalStorageContainersConfig,
                ExpansionAirdropConfig,
                ExpansionAILocationConfig,
                ExpansionAIConfig,
                ExpansionAIPatrolConfig,
                ExpansionBookConfig,
                ExpansionBaseBuildingConfig,
                ExpansionChatConfig,
                ExpansionCoreConfig,
                ExpansionDamageSystemConfig,
                ExpansionGarageConfig,
                ExpansionGeneralConfig,
                ExpansionHardlineConfig,
                ExpansionHardlinePlayerDataConfig,
                ExpansionLogsConfig,
                ExpansionMapConfig,
                ExpansionMarketSettingsConfig,
                ExpansionMarketTraderZoneConfig,
                ExpansionMarketCategoryConfig,
                ExpansionMarketTraderConfig,
                ExpansionMarketTraderMapsConfig,
                ExpansionMissionConfig,
                ExpansionMonitoringConfig,
                ExpansionNameTagsConfig,
                ExpansionNotificationSchedulerConfig,
                ExpansionNotificationConfig,
                ExpansionPartyConfig,
                ExpansionP2PMarketConfig,
                ExpansionPersonalStorageNewConfig,
                ExpansionPersonalStorageConfig,
                ExpansionPlayerListConfig,
                ExpansionQuestConfig,
                ExpansionQuestPersistentServerDataConfig,
                ExpansionQuestNPCDataConfig,
                ExpansionQuestQuestConfig,
                ExpansionQuestObjectiveConfigConfig,
                ExpansionRaidConfig,
                ExpansionSafeZoneConfig,
                ExpansionSocialMediaConfig,
                ExpansionSpawnConfig,
                ExpansionTerritoryConfig,
                ExpansionVehiclesConfig

            };

            var savedFiles = new List<string>();
            var projectManager = AppServices.GetRequired<ProjectManager>();
            var uploadTracker = AppServices.GetRequired<UploadTrackerService>();
            foreach (var obj in configs)
            {
                if (obj is IConfigLoader config)
                {
                    IEnumerable<string> savedfiles = config.Save();
                    if (savedfiles.Count() > 0)
                    {
                        savedFiles.AddRange(savedfiles);
                        uploadTracker.MarkForUpload(projectManager.CurrentProject.ProjectName, savedfiles);
                    }
                }
            }

            

            return savedFiles;
        }
        public bool needToSave()
        {
            bool needtosave = false;
            var configs = new object[]
            {
                ExpansionLoadoutConfig,
                ExpansionLootDropConfig,
                ExpansionMissionsConfig,
                ExpansionP2pMarketTradersConfig,
                ExpansionPersonalStorageContainersConfig,
                ExpansionAirdropConfig,
                ExpansionAILocationConfig,
                ExpansionAIConfig,
                ExpansionAIPatrolConfig,
                ExpansionBookConfig,
                ExpansionBaseBuildingConfig,
                ExpansionChatConfig,
                ExpansionCoreConfig,
                ExpansionDamageSystemConfig,
                ExpansionGarageConfig,
                ExpansionGeneralConfig,
                ExpansionHardlineConfig,
                ExpansionHardlinePlayerDataConfig,
                ExpansionLogsConfig,
                ExpansionMapConfig,
                ExpansionMarketSettingsConfig,
                ExpansionMarketTraderZoneConfig,
                ExpansionMarketCategoryConfig,
                ExpansionMarketTraderConfig,
                ExpansionMarketTraderMapsConfig,
                ExpansionMissionConfig,
                ExpansionMonitoringConfig,
                ExpansionNameTagsConfig,
                ExpansionNotificationSchedulerConfig,
                ExpansionNotificationConfig,
                ExpansionPartyConfig,
                ExpansionP2PMarketConfig,
                ExpansionPersonalStorageNewConfig,
                ExpansionPersonalStorageConfig,
                ExpansionPlayerListConfig,
                ExpansionQuestConfig,
                ExpansionQuestPersistentServerDataConfig,
                ExpansionQuestNPCDataConfig,
                ExpansionQuestQuestConfig,
                ExpansionQuestObjectiveConfigConfig,
                ExpansionRaidConfig,
                ExpansionSafeZoneConfig,
                ExpansionSocialMediaConfig,
                ExpansionSpawnConfig,
                ExpansionTerritoryConfig,
                ExpansionVehiclesConfig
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
        internal void SetExternalFiles()
        {
            checkExpansionSlotNames();
            CheckExpansionFactions();
            checkExpansionIcons();
            checkExpansionTraderNPCS();
            checkExpansionP2PTraderNPCS();
            checkExpansionQuestNPCS();
            checkExpansionQuestActionNames();
        }
        private void CheckExpansionFactions()
        {
            string filePath = "Data\\ExpansionFactions.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> fileExpansionFactions = new List<string>();

            if (File.Exists(filePath))
            {
                fileExpansionFactions = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string slot in ExpansionFactions)
            {
                if (!fileExpansionFactions.Contains(slot))
                {
                    fileExpansionFactions.Add(slot);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, fileExpansionFactions);
            }
        }
        private void checkExpansionSlotNames()
        {
            string filePath = "Data\\ExpansionSlotnames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> fileSlotNames = new List<string>();

            if (File.Exists(filePath))
            {
                fileSlotNames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string slot in ExpansionSlotnames)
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
        private void checkExpansionIcons()
        {
            string filePath = "Data\\ExpansionIconnames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> fileIconNames = new List<string>();

            if (File.Exists(filePath))
            {
                fileIconNames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string slot in ExpansionIcons)
            {
                if (!fileIconNames.Contains(slot))
                {
                    fileIconNames.Add(slot);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, fileIconNames);
            }
        }
        private void checkExpansionTraderNPCS()
        {
            string filePath = "Data\\ExpansionTradernames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> TraderNames = new List<string>();

            if (File.Exists(filePath))
            {
                TraderNames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string trader in ExpansionTraderNPCS)
            {
                if (!TraderNames.Contains(trader))
                {
                    TraderNames.Add(trader);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, TraderNames);
            }
        }
        private void checkExpansionP2PTraderNPCS()
        {
            string filePath = "Data\\ExpansionP2PTradernames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> TraderNames = new List<string>();

            if (File.Exists(filePath))
            {
                TraderNames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string trader in ExpansionP2PMarketTrader)
            {
                if (!TraderNames.Contains(trader))
                {
                    TraderNames.Add(trader);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, TraderNames);
            }
        }
        private void checkExpansionQuestNPCS()
        {
            string filePath = "Data\\ExpansionQuestNPCnames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> NPCNames = new List<string>();

            if (File.Exists(filePath))
            {
                NPCNames = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string trader in ExpansionQuestNPCS)
            {
                if (!NPCNames.Contains(trader))
                {
                    NPCNames.Add(trader);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, NPCNames);
            }
        }
        private void checkExpansionQuestActionNames()
        {
            string filePath = "Data\\ExpansionQuestActionsNames.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> Actions = new List<string>();

            if (File.Exists(filePath))
            {
                Actions = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string trader in ActionNames)
            {
                if (!Actions.Contains(trader))
                {
                    Actions.Add(trader);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, Actions);
            }
        }
        static List<string> ExpansionFactions = new List<string>()
        {
            "Brawlers",
            "Civilian",
            "East",
            "Guards",
            "InvincibleGuards",
            "InvincibleObservers",
            "InvincibleYeetBrigade",
            "Mercenaries",
            "Observers",
            "Passive",
            "Raiders",
            "RANDOM",
            "Shamans",
            "West",
            "YeetBrigade"
        };
        static List<string> ExpansionSlotnames = new List<string>()
        {
            "Default Slot",
            "Back",
            "Body",
            "Dogtag",
            "Eyes",
            "Feet",
            "Gloves",
            "Hands",
            "Headgear",
            "Hips",
            "Legs",
            "Mask",
            "Melee",
            "Shoulder",
            "Vest"
        };
        public static List<string> ExpansionIcons = new List<string>()
        {
            "Ambush",
            "Animal Skull",
            "Apple",
            "Apple Core",
            "Arrows",
            "Axe",
            "Arrow",
            "Airdrop",
            "Anomaly",
            "Backpack",
            "Bandage",
            "Bandit",
            "Batteries",
            "Berries",
            "Binoculars",
            "Bolt",
            "Bonfire",
            "Bottle",
            "Bow",
            "Base",
            "Boat",
            "Book 1",
            "Book 2",
            "Broken Lighter",
            "Bear",
            "Car",
            "Car 2",
            "Craft",
            "Can Of Beans Big",
            "Can Of Beans Small",
            "Car Keys",
            "Carrot",
            "Chain Saw",
            "Chicken",
            "Chocolate",
            "Cigarets",
            "Circuit Board",
            "Cloth",
            "Compass",
            "Corn",
            "Crowbar",
            "Cow",
            "Claw",
            "Coins",
            "Coins 2",
            "Codelock",
            "Deliver",
            "Dinosaur Skull",
            "Dry Wood",
            "Drip",
            "Ear",
            "Eye",
            "Error",
            "Exclamationmark",
            "Ellipse",
            "Eatable Flowers",
            "Electrical Tape",
            "Empty Can",
            "Fishing",
            "Fireplace",
            "Fish",
            "Flare",
            "Flare Gun",
            "Flare Gun Ammo",
            "Flashlight",
            "Fox",
            "Frying Pan",
            "Grab",
            "Group",
            "Gas",
            "Gas Mask",
            "Golf Club",
            "Goose",
            "Grenade",
            "Guitar",
            "Gun",
            "Gun Bullets",
            "Heart",
            "Hook",
            "Helicopter",
            "Hammer",
            "Herbal Medicine",
            "Home Made Grenade",
            "Human Skull",
            "Info",
            "Infected 1",
            "Infected 2",
            "Insect",
            "Knife",
            "Kitchen Knife",
            "Kitchen Knife Big",
            "Ladder",
            "Lantern",
            "Lighter",
            "Menu",
            "Marker",
            "Map",
            "Map Marker",
            "Moon",
            "Machette",
            "Matches",
            "Medic Box",
            "Mushrooms",
            "Note",
            "Nails",
            "Open Hand",
            "Orientation",
            "Options",
            "Pen",
            "Persona",
            "Pill",
            "Paper Map",
            "Paper",
            "Pills",
            "Pipe Wrench",
            "Powder",
            "Pumpkin",
            "Questionmark",
            "Questionmark 2",
            "Radiation",
            "Radio",
            "Rabbit",
            "Racoon",
            "Rat",
            "Rock 1",
            "Rock 2",
            "Rope",
            "Skull 1",
            "Skull 2",
            "Skull 3",
            "Star",
            "Sun",
            "Snow",
            "Square",
            "Shield",
            "Saw",
            "Scrap Metal",
            "Screwdriver",
            "Shotgun",
            "Shotgun Bullets",
            "Shovel",
            "Soda",
            "Soldier",
            "Status",
            "Territory",
            "Trader",
            "Tent",
            "Thermometer",
            "Vehicle Crash",
            "Water 1",
            "Water 2",
            "Walkie Talkie",
            "Water Jug",
            "Wild Pork",
            "Worms",
            "Three Stick",
            "Sleeping Bag",
            "Slingshot",
            "Molotov",
            "Lizard",
            "Cooked Meat 1",
            "Cooked Meat 2",
            "Cooked Meat 3",
            "Collection Of Bolts",
            "Collection Of Sticks 1",
            "Collection Of Sticks 2",
            "Collection Of Sticks 3",
            "Collection Of Sticks 4",
            "Discord",
            "Reddit",
            "Steam",
            "GitHub",
            "Homepage",
            "Forums",
            "Twitter",
            "YouTube",
            "Patreon",
            "Guilded",
            "PayPal",
            "Cross",
            "Battery Full",
            "Battery Med",
            "Battery Low",
            "Battery Empty",
            "Clock",
            "Blank",
            "Expansion",
            "Expansion B/W"
        };
        public static List<string> ExpansionTraderNPCS = new List<string>()
        {
            "ExpansionTraderPumpkin",
            "ExpansionTraderZucchini",
            "ExpansionExchangeMachine",
            "ExpansionTraderLockerClosedBlueV1",
            "ExpansionTraderLockerClosedBlueV2",
            "ExpansionTraderLockerClosedBlueV3",
            "ExpansionTraderLockerClosedV1",
            "ExpansionTraderLockerClosedV2",
            "ExpansionTraderLockerClosedV3",
            "ExpansionTraderMirek",
            "ExpansionTraderDenis",
            "ExpansionTraderBoris",
            "ExpansionTraderCyril",
            "ExpansionTraderElias",
            "ExpansionTraderFrancis",
            "ExpansionTraderGuo",
            "ExpansionTraderHassan",
            "ExpansionTraderIndar",
            "ExpansionTraderJose",
            "ExpansionTraderKaito",
            "ExpansionTraderLewis",
            "ExpansionTraderManua",
            "ExpansionTraderNiki",
            "ExpansionTraderOliver",
            "ExpansionTraderPeter",
            "ExpansionTraderQuinn",
            "ExpansionTraderRolf",
            "ExpansionTraderSeth",
            "ExpansionTraderTaiki",
            "ExpansionTraderLinda",
            "ExpansionTraderMaria",
            "ExpansionTraderFrida",
            "ExpansionTraderGabi",
            "ExpansionTraderHelga",
            "ExpansionTraderIrena",
            "ExpansionTraderJudy",
            "ExpansionTraderKeiko",
            "ExpansionTraderEva",
            "ExpansionTraderNaomi",
            "ExpansionTraderBaty",
            "ExpansionTraderAIMirek",
            "ExpansionTraderAIDenis",
            "ExpansionTraderAIBoris",
            "ExpansionTraderAICyril",
            "ExpansionTraderAIElias",
            "ExpansionTraderAIFrancis",
            "ExpansionTraderAIGuo",
            "ExpansionTraderAIHassan",
            "ExpansionTraderAIIndar",
            "ExpansionTraderAIJose",
            "ExpansionTraderAIKaito",
            "ExpansionTraderAILewis",
            "ExpansionTraderAIManua",
            "ExpansionTraderAINiki",
            "ExpansionTraderAIOliver",
            "ExpansionTraderAIPeter",
            "ExpansionTraderAIQuinn",
            "ExpansionTraderAIRolf",
            "ExpansionTraderAISeth",
            "ExpansionTraderAITaiki",
            "ExpansionTraderAILinda",
            "ExpansionTraderAIMaria",
            "ExpansionTraderAIFrida",
            "ExpansionTraderAIGabi",
            "ExpansionTraderAIHelga",
            "ExpansionTraderAIIrena",
            "ExpansionTraderAIJudy",
            "ExpansionTraderAIKeiko",
            "ExpansionTraderAIEva",
            "ExpansionTraderAINaomi",
            "ExpansionTraderAIBaty"
        };
        public static List<string> ExpansionP2PMarketTrader = new List<string>()
        {
            "ExpansionP2PMarketTraderLockerClosedBlueV1",
            "ExpansionP2PTraderMirek",
            "ExpansionP2PTraderDenis",
            "ExpansionP2PTraderBoris",
            "ExpansionP2PTraderCyril",
            "ExpansionP2PTraderElias",
            "ExpansionP2PTraderFrancis",
            "ExpansionP2PTraderGuo",
            "ExpansionP2PTraderHassan",
            "ExpansionP2PTraderIndar",
            "ExpansionP2PTraderJose",
            "ExpansionP2PTraderKaito",
            "ExpansionP2PTraderLewis",
            "ExpansionP2PTraderManua",
            "ExpansionP2PTraderNiki",
            "ExpansionP2PTraderOliver",
            "ExpansionP2PTraderPeter",
            "ExpansionP2PTraderQuinn",
            "ExpansionP2PTraderRolf",
            "ExpansionP2PTraderSeth",
            "ExpansionP2PTraderTaiki",
            "ExpansionP2PTraderLinda",
            "ExpansionP2PTraderMaria",
            "ExpansionP2PTraderFrida",
            "ExpansionP2PTraderGabi",
            "ExpansionP2PTraderHelga",
            "ExpansionP2PTraderIrena",
            "ExpansionP2PTraderJudy",
            "ExpansionP2PTraderKeiko",
            "ExpansionP2PTraderEva",
            "ExpansionP2PTraderNaomi",
            "ExpansionP2PTraderAIMirek",
            "ExpansionP2PTraderAIDenis",
            "ExpansionP2PTraderAIBoris",
            "ExpansionP2PTraderAICyril",
            "ExpansionP2PTraderAIElias",
            "ExpansionP2PTraderAIFrancis",
            "ExpansionP2PTraderAIGuo",
            "ExpansionP2PTraderAIHassan",
            "ExpansionP2PTraderAIIndar",
            "ExpansionP2PTraderAIJose",
            "ExpansionP2PTraderAIKaito",
            "ExpansionP2PTraderAILewis",
            "ExpansionP2PTraderAIManua",
            "ExpansionP2PTraderAINiki",
            "ExpansionP2PTraderAIOliver",
            "ExpansionP2PTraderAIPeter",
            "ExpansionP2PTraderAIQuinn",
            "ExpansionP2PTraderAIRolf",
            "ExpansionP2PTraderAISeth",
            "ExpansionP2PTraderAITaiki",
            "ExpansionP2PTraderAILinda",
            "ExpansionP2PTraderAIMaria",
            "ExpansionP2PTraderAIFrida",
            "ExpansionP2PTraderAIGabi",
            "ExpansionP2PTraderAIHelga",
            "ExpansionP2PTraderAIIrena",
            "ExpansionP2PTraderAIJudy",
            "ExpansionP2PTraderAIKeiko",
            "ExpansionP2PTraderAIEva",
            "ExpansionP2PTraderAINaomi"
        };
        public static List<string> ExpansionQuestNPCS = new List<string>()
        {
            "ExpansionQuestObjectBoard",
            "ExpansionQuestBoardSmall",
            "ExpansionQuestBoardLarge",
            "ExpansionQuestObjectLocker",
            "ExpansionQuestNPCMirek",
            "ExpansionQuestNPCDenis",
            "ExpansionQuestNPCBoris",
            "ExpansionQuestNPCCyril",
            "ExpansionQuestNPCElias",
            "ExpansionQuestNPCFrancis",
            "ExpansionQuestNPCGuo",
            "ExpansionQuestNPCHassan",
            "ExpansionQuestNPCIndar",
            "ExpansionQuestNPCJose",
            "ExpansionQuestNPCKaito",
            "ExpansionQuestNPCLewis",
            "ExpansionQuestNPCManua",
            "ExpansionQuestNPCNiki",
            "ExpansionQuestNPCOliver",
            "ExpansionQuestNPCPeter",
            "ExpansionQuestNPCQuinn",
            "ExpansionQuestNPCRolf",
            "ExpansionQuestNPCSeth",
            "ExpansionQuestNPCTaiki",
            "ExpansionQuestNPCLinda",
            "ExpansionQuestNPCMaria",
            "ExpansionQuestNPCFrida",
            "ExpansionQuestNPCGabi",
            "ExpansionQuestNPCHelga",
            "ExpansionQuestNPCIrena",
            "ExpansionQuestNPCJudy",
            "ExpansionQuestNPCKeiko",
            "ExpansionQuestNPCEva",
            "ExpansionQuestNPCNaomi",
            "ExpansionQuestNPCBaty",
            "ExpansionQuestNPCAIMirek",
            "ExpansionQuestNPCAIDenis",
            "ExpansionQuestNPCAIBoris",
            "ExpansionQuestNPCAICyril",
            "ExpansionQuestNPCAIElias",
            "ExpansionQuestNPCAIFrancis",
            "ExpansionQuestNPCAIGuo",
            "ExpansionQuestNPCAIHassan",
            "ExpansionQuestNPCAIIndar",
            "ExpansionQuestNPCAIJose",
            "ExpansionQuestNPCAIKaito",
            "ExpansionQuestNPCAILewis",
            "ExpansionQuestNPCAIManua",
            "ExpansionQuestNPCAINiki",
            "ExpansionQuestNPCAIOliver",
            "ExpansionQuestNPCAIPeter",
            "ExpansionQuestNPCAIQuinn",
            "ExpansionQuestNPCAIRolf",
            "ExpansionQuestNPCAISeth",
            "ExpansionQuestNPCAITaiki",
            "ExpansionQuestNPCAILinda",
            "ExpansionQuestNPCAIMaria",
            "ExpansionQuestNPCAIFrida",
            "ExpansionQuestNPCAIGabi",
            "ExpansionQuestNPCAIHelga",
            "ExpansionQuestNPCAIIrena",
            "ExpansionQuestNPCAIJudy",
            "ExpansionQuestNPCAIKeiko",
            "ExpansionQuestNPCAIEva",
            "ExpansionQuestNPCAINaomi",
            "ExpansionQuestNPCAIBaty"
        };
        public List<string> ActionNames = new List<string>
        {
            "ActionAttach",
            "ActionBandageSelf",
            "ActionBandageTarget",
            "ActionBuildPart",
            "ActionBuildPartSwitch",
            "ActionBuryAshes",
            "ActionCheckPulseTarget",
            "ActionClose",
            "ActionCloseBarrel",
            "ActionCloseBarrelHoles",
            "ActionCloseDoors",
            "ActionCollectBloodSelf",
            "ActionCollectBloodTarget",
            "ActionConsumeSingle",
            "ActionCookOnStick",
            "ActionCraftArmband",
            "ActionCraftBolts",
            "ActionCraftBoneKnife",
            "ActionCraftImprovisedBag",
            "ActionCraftImprovisedFaceCover",
            "ActionCreateIndoorFireplace",
            "ActionCreateIndoorOven",
            "ActionDetach",
            "ActionDetachFromTarget",
            "ActionDigGardenPlot",
            "ActionDigInStash",
            "ActionDisinfectPlantBit",
            "ActionDisinfectSelf",
            "ActionDisinfectTarget",
            "ActionDrink",
            "ActionDrinkCan",
            "ActionDrinkCookingPot",
            "ActionDrinkPondContinuous",
            "ActionDrinkThroughContinuous",
            "ActionDrinkWellContinuous",
            "ActionDropItem",
            "ActionEat",
            "ActionEatCan",
            "ActionEatCereal",
            "ActionEatFruit",
            "ActionEatMeat",
            "ActionEatSnowContinuous",
            "ActionEmptyBottleBase",
            "ActionEmptyCookingPot",
            "ActionEnterLadder",
            "ActionExitLadder",
            "ActionExtinguishFireplace",
            "ActionFillBottleBase",
            "ActionFillCoolant",
            "ActionFillFuel",
            "ActionFillGeneratorTank",
            "ActionFishingNew",
            "ActionFoldObject",
            "ActionForceConsumeSingle",
            "ActionForceFeed",
            "ActionGetInTransport",
            "ActionGetOutTransport",
            "ActionGiveBlood",
            "ActionGiveSalineSelf",
            "ActionGiveSalineTarget",
            "ActionHandcuffTarget",
            "ActionIgniteFireplace",
            "ActionInjectSelf",
            "ActionInjectTarget",
            "ActionInstallSparkplug",
            "ActionLightItemOnFire",
            "ActionLightTorch",
            "ActionLoadMagazine",
            "ActionLoadMagazineQuick",
            "ActionLockAttachment",
            "ActionLockDoors",
            "ActionMeasureBattery",
            "ActionMeasureTemperatureSelf",
            "ActionMeasureTemperatureTarget",
            "ActionMineRock",
            "ActionMineTreeBark",
            "ActionOpen",
            "ActionOpenBarrel",
            "ActionOpenBarrelHoles",
            "ActionOpenDoors",
            "ActionPackTent",
            "ActionPin",
            "ActionPlaceFireplaceIntoBarrel",
            "ActionPlantSeed",
            "ActionPlugIn",
            "ActionPlugIntoFence",
            "ActionReadPaper",
            "ActionReloadWeapon",
            "ActionRepairCarPart",
            "ActionRepairPart",
            "ActionRepairTent",
            "ActionRepairVehiclePart",
            "ActionRestrainSelf",
            "ActionRestrainTarget",
            "ActionSewSelf",
            "ActionSewTarget",
            "ActionSkinning",
            "ActionStartEngine",
            "ActionStartEngineBoat",
            "ActionSuicide",
            "ActionSwapItemToHands",
            "ActionTakeABite",
            "ActionTakeFireplaceFromBarrel",
            "ActionTakeItem",
            "ActionTakeItemToHands",
            "ActionTogglePlaceObject",
            "ActionTurnOffAlarmClock",
            "ActionTurnOffTransmitter",
            "ActionTurnOffWhileInHands",
            "ActionTurnOnAlarmClock",
            "ActionTurnOnTransmitter",
            "ActionTurnOnWhileInHands",
            "ActionUnlockAttachment",
            "ActionUnlockDoors",
            "ActionUnfoldObject",
            "ActionUnpackTent",
            "ActionUnpin",
            "ActionUnloadMagazine",
            "ActionWashHandsItem",
            "ActionWashHandsSnow",
            "ActionWashHandsWater",
            "ActionWashHandsWell",

            // Expansion Actions
            "ExpansionActionPickVehicleLock",
            "ExpansionActionPickVehicleLockBase",
            "ExpansionVehicleActionPickLock",
            "ExpansionActionOpenGarage",
            "ExpansionActionCloseGarage",
            "ExpansionActionOpenCodeLock",
            "ExpansionActionLockVehicle",
            "ExpansionActionUnlockVehicle"
        };
        public readonly Dictionary<Type, ExpansionQuestObjectiveType> typeMap = new Dictionary<Type, ExpansionQuestObjectiveType>
        {
            { typeof(ExpansionQuestObjectiveActionConfig), ExpansionQuestObjectiveType.ACTION },
            { typeof(ExpansionQuestObjectiveAICampConfig), ExpansionQuestObjectiveType.AICAMP },
            { typeof(ExpansionQuestObjectiveAIPatrolConfig), ExpansionQuestObjectiveType.AIPATROL },
            { typeof(ExpansionQuestObjectiveAIEscortConfig), ExpansionQuestObjectiveType.AIESCORT },
            { typeof(ExpansionQuestObjectiveCollectionConfig), ExpansionQuestObjectiveType.COLLECT },
            { typeof(ExpansionQuestObjectiveCraftingConfig), ExpansionQuestObjectiveType.CRAFTING },
            { typeof(ExpansionQuestObjectiveDeliveryConfig), ExpansionQuestObjectiveType.DELIVERY },
            { typeof(ExpansionQuestObjectiveTargetConfig), ExpansionQuestObjectiveType.TARGET },
            { typeof(ExpansionQuestObjectiveTravelConfig), ExpansionQuestObjectiveType.TRAVEL },
            { typeof(ExpansionQuestObjectiveTreasureHuntConfig), ExpansionQuestObjectiveType.TREASUREHUNT }
        };
    }
    public static class ResourceHelper
    {
        public static string ReadText(string resourceName)
        {
            var assembly = typeof(ResourceHelper).Assembly;

            foreach (var resource in assembly.GetManifestResourceNames())
            {
            Debug.WriteLine(resource);
            }

            using Stream stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new FileNotFoundException($"Embedded resource '{resourceName}' not found.");

            using StreamReader reader = new StreamReader(stream);

            return reader.ReadToEnd();
        }
        public static Stream? OpenEmbeddedStream(string resourceName)
        {
            // Typically: "{DefaultNamespace}.{Folder}.{FileName}"
            var asm = Assembly.GetExecutingAssembly();
            return asm.GetManifestResourceStream(resourceName);
        }
        public static string[] ListAllEmbeddedResourceNames()
        {
            var asm = Assembly.GetExecutingAssembly();
            return asm.GetManifestResourceNames();
        }
        public static Bitmap MultiplyColorToBitmap(Bitmap sourceBitmap, Color color, int divisor, bool preserveAlfa)
        {
            if (sourceBitmap == null) return (null);
            int nPixels = sourceBitmap.Width * sourceBitmap.Height;
            Rectangle rect = new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height);

            int[] m_RawData = new int[nPixels];


            System.Drawing.Imaging.BitmapData bmpData = sourceBitmap.LockBits(rect,
                System.Drawing.Imaging.ImageLockMode.ReadWrite,
                sourceBitmap.PixelFormat);
            IntPtr ptrData = bmpData.Scan0;
            System.Runtime.InteropServices.Marshal.Copy(ptrData, m_RawData, 0, nPixels);
            sourceBitmap.UnlockBits(bmpData);

            //int maxr = 0;
            //int maxg = 0;
            //int maxb = 0;
            for (int k = 0; k < nPixels; k++)
            {

                Color mult = Color.FromArgb(m_RawData[k]);
                int a = mult.A;
                int r = (color.R * mult.R) / divisor;
                int g = (color.G * mult.G) / divisor;
                int b = (color.B * mult.B) / divisor;
                if (r > 255)
                    r = 255;
                if (g > 255)
                    g = 255;
                if (b > 255)
                    b = 255;
                // int a = (color.A * alfa) / 255;
                if (!preserveAlfa)
                {
                    a = 255;
                }
                m_RawData[k] = (int)((((((a << 8) | r) << 8) | g) << 8) | b);
            }

            Bitmap resultBitmap = new Bitmap(sourceBitmap.Width, sourceBitmap.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            rect = new Rectangle(0, 0, sourceBitmap.Width, sourceBitmap.Height);
            System.Drawing.Imaging.BitmapData bmpDest = resultBitmap.LockBits(rect,
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                resultBitmap.PixelFormat);
            // Get the address of the first line.
            IntPtr ptrDest = bmpDest.Scan0;

            // This code is specific to a bitmap with 32 bits per pixels.
            System.Runtime.InteropServices.Marshal.Copy(m_RawData, 0, ptrDest, nPixels);
            resultBitmap.UnlockBits(bmpDest);
            return (resultBitmap);
        }
    }
}

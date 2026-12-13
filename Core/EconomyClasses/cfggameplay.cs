using Microsoft.VisualBasic;
using System.ComponentModel;
using System.IO;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace Day2eEditor
{
    public enum EWeaponObstructionMode
    {
        [Description("Obstruction disallowed. Weapon doesn't obstruct, but still lifts.")]
        DISABLED = 0,

        [Description("Obstruction allowed. Weapon first obstructs and then lifts.")]
        ENABLED = 1,

        [Description("Obstruction always. Weapon obstructs and never lifts.")]
        ALWAYS = 2
    }
    public class CFGGameplayConfig : SingleFileConfigLoaderBase<cfggameplay>
    {
        public SpawnGearPresetsConfig SpawnGearPresetconfigs { get; private set; }
        public PlayerRestrictedFilesConfig PlayerRestrictedFilesConfig { get; private set; }
        public ObjectSpawnerArrConfig ObjectSpawnerArrConfig { get; private set; }

        private string BaseDirectory => Path.GetDirectoryName(_path) ?? "";

        public CFGGameplayConfig(string path) : base(path)
        {
            SpawnGearPresetconfigs = new SpawnGearPresetsConfig(BaseDirectory);
            PlayerRestrictedFilesConfig = new PlayerRestrictedFilesConfig(BaseDirectory);
            ObjectSpawnerArrConfig = new ObjectSpawnerArrConfig(BaseDirectory);
        }

        public override void Load()
        {
            HasErrors = false;
            _errors.Clear();

            try
            {
                Data = AppServices.GetRequired<FileService>().LoadOrCreateJson<cfggameplay>(
                    _path,
                    createNew: () => CreateDefaultData(),
                    onError: ex => HandleLoadError(ex),
                    configName: "CFGGameplay",
                    useBoolConvertor: false
                );

                // Validate first so missing sections exist before the sub-configs read them
                var issues = ValidateData();
                if (issues?.Any() == true)
                {
                    Console.WriteLine("Validation issues in " + FileName + ":");
                    foreach (var msg in issues)
                        Console.WriteLine("- " + msg);

                    MarkDirty();
                }

                SpawnGearPresetconfigs = new SpawnGearPresetsConfig(BaseDirectory);
                SpawnGearPresetconfigs.Load(BaseDirectory, Data.PlayerData.spawnGearPresetFiles);

                PlayerRestrictedFilesConfig = new PlayerRestrictedFilesConfig(BaseDirectory);
                PlayerRestrictedFilesConfig.Load(BaseDirectory, Data.WorldsData.playerRestrictedAreaFiles);

                ObjectSpawnerArrConfig = new ObjectSpawnerArrConfig(BaseDirectory);
                ObjectSpawnerArrConfig.Load(BaseDirectory, Data.WorldsData.objectSpawnersArr);

                OnAfterLoad(Data);
                ClonedData = CloneData(Data);
            }
            catch (Exception ex)
            {
                HandleLoadError(ex);
            }
        }

        protected override cfggameplay CreateDefaultData()
        {
            cfggameplay newcfggameplay = new cfggameplay();
            newcfggameplay.createDefualts();
            return newcfggameplay;
        }
        protected override IEnumerable<string> ValidateData()
        {
            return Data.FixMissingOrInvalidFields();
        }
        public override IEnumerable<string> Save()
        {
            var fileNames = new List<string>();

            if (Data is null)
                return Array.Empty<string>();

            if (!AreEqual(Data, ClonedData) || IsDirty)
            {
                UpdateSpawnGearFileList();
                UpdateRestrictedFileList();
                UpdateObjectSpawnerArrList();

                AppServices.GetRequired<FileService>().SaveJson(_path, Data);
                ClonedData = CloneData(Data);
                ClearDirty();
                fileNames.Add(_path);
            }

            fileNames.AddRange(SpawnGearPresetconfigs.Save());
            fileNames.AddRange(PlayerRestrictedFilesConfig.Save());
            fileNames.AddRange(ObjectSpawnerArrConfig.Save());

            return fileNames;
        }

        public override bool NeedToSave()
        {
            if (base.NeedToSave())
                return true;

            return SpawnGearPresetconfigs.NeedToSave()
                || PlayerRestrictedFilesConfig.NeedToSave()
                || ObjectSpawnerArrConfig.NeedToSave();
        }

        private void UpdateSpawnGearFileList()
        {
            Data.PlayerData.spawnGearPresetFiles = new BindingList<string>();

            foreach (var preset in SpawnGearPresetconfigs.Items)
            {
                if (preset.ToDelete)
                    continue;

                var relativePath = Path.Combine(preset.ModFolder, preset.FileName)
                    .Replace("\\", "/")
                    .Replace("//", "/");

                Data.PlayerData.spawnGearPresetFiles.Add(relativePath);
            }
        }

        private void UpdateRestrictedFileList()
        {
            Data.WorldsData.playerRestrictedAreaFiles = new BindingList<string>();

            foreach (var restricted in PlayerRestrictedFilesConfig.Items)
            {
                if (restricted.ToDelete)
                    continue;

                var relativePath = Path.Combine(restricted.ModFolder, restricted.FileName)
                    .Replace("\\", "/")
                    .Replace("//", "/");

                Data.WorldsData.playerRestrictedAreaFiles.Add(relativePath);
            }
        }

        private void UpdateObjectSpawnerArrList()
        {
            Data.WorldsData.objectSpawnersArr = new BindingList<string>();

            foreach (var obj in ObjectSpawnerArrConfig.Items)
            {
                if (obj.ToDelete)
                    continue;

                var relativePath = Path.Combine(obj.ModFolder, obj.FileName)
                    .Replace("\\", "/")
                    .Replace("//", "/");

                Data.WorldsData.objectSpawnersArr.Add(relativePath);
            }
        }

        public SpawnGearPresetFile? GetSpawnGearPreset(string spawnFile)
        {
            var filename = Path.GetFileName(spawnFile);
            var modpath = Path.GetDirectoryName(spawnFile) ?? string.Empty;

            return SpawnGearPresetconfigs.Items.FirstOrDefault(x =>
                x.FileName == filename && x.ModFolder == modpath);
        }

        public bool AddNewSpawnGear(SpawnGearPresetFile newFile)
        {
            var relativePath = Path.Combine(newFile.ModFolder, newFile.FileName).Replace("\\", "/");

            if (Data.PlayerData.spawnGearPresetFiles.Contains(relativePath))
                return false;

            Data.PlayerData.spawnGearPresetFiles.Add(relativePath);
            SpawnGearPresetconfigs.MutableItems.Add(newFile);
            MarkDirty();
            return true;
        }

        public void RemoveSpawnGearPreset(SpawnGearPresetFile spawnGearPreset)
        {
            var relativePath = Path.Combine(spawnGearPreset.ModFolder, spawnGearPreset.FileName).Replace("\\", "/");
            Data.PlayerData.spawnGearPresetFiles.Remove(relativePath);
            spawnGearPreset.ToDelete = true;
            MarkDirty();
        }

        public PlayerRestrictedFile? GetRestrictedFiles(string restrictedFile)
        {
            var filename = Path.GetFileName(restrictedFile);
            var modpath = Path.GetDirectoryName(restrictedFile) ?? string.Empty;

            return PlayerRestrictedFilesConfig.Items.FirstOrDefault(x =>
                x.FileName == filename && x.ModFolder == modpath);
        }

        public bool AddNewPlayerRestrictedAreaFile(PlayerRestrictedFile newFile)
        {
            var relativePath = Path.Combine(newFile.ModFolder, newFile.FileName).Replace("\\", "/");

            if (Data.WorldsData.playerRestrictedAreaFiles.Contains(relativePath))
                return false;

            Data.WorldsData.playerRestrictedAreaFiles.Add(relativePath);
            PlayerRestrictedFilesConfig.MutableItems.Add(newFile);
            MarkDirty();
            return true;
        }

        public void RemovePlayerRestrictedAreaFile(PlayerRestrictedFile restrictedFile)
        {
            var relativePath = Path.Combine(restrictedFile.ModFolder, restrictedFile.FileName).Replace("\\", "/");
            Data.WorldsData.playerRestrictedAreaFiles.Remove(relativePath);
            restrictedFile.ToDelete = true;
            MarkDirty();
        }

        public ObjectSpawnerArrFile? GetObjectSpawnerFiles(string objectSpawnerArrFile)
        {
            var filename = Path.GetFileName(objectSpawnerArrFile);
            var modpath = Path.GetDirectoryName(objectSpawnerArrFile) ?? string.Empty;

            return ObjectSpawnerArrConfig.Items.FirstOrDefault(x =>
                x.FileName == filename && x.ModFolder == modpath);
        }

        public bool AddNewObjectSpawnerArrFile(ObjectSpawnerArrFile newFile)
        {
            var relativePath = Path.Combine(newFile.ModFolder, newFile.FileName).Replace("\\", "/");

            if (Data.WorldsData.objectSpawnersArr.Contains(relativePath))
                return false;

            Data.WorldsData.objectSpawnersArr.Add(relativePath);
            ObjectSpawnerArrConfig.MutableItems.Add(newFile);
            MarkDirty();
            return true;
        }

        public void RemoveObjectSpawnerArrFile(ObjectSpawnerArrFile objectSpawnerArr)
        {
            var relativePath = Path.Combine(objectSpawnerArr.ModFolder, objectSpawnerArr.FileName).Replace("\\", "/");
            Data.WorldsData.objectSpawnersArr.Remove(relativePath);
            objectSpawnerArr.ToDelete = true;
            MarkDirty();
        }
    }


    public class cfggameplay : IDeepCloneable<cfggameplay>, IEquatable<cfggameplay>
    {
        public int version { get; set; }
        public ITEM_GeneralData GeneralData { get; set; }
        public ITEM_PlayerData PlayerData { get; set; }
        public ITEM_WorldData WorldsData { get; set; }
        public ITEM_BaseBuildingData BaseBuildingData { get; set; }
        public ITEM_UIData UIData { get; set; }
        public ITEM_MapData MapData { get; set; }
        public ITEM_VehicleData VehicleData { get; set; }
        public ITEM_ExternalLockData ExternalLockData { get; set; }
        public ITEM_SandstormData SandstormData { get; set; }

        [JsonIgnore]
        private const int currentversion = 130;

        public void createDefualts()
        {
            version = currentversion;
            GeneralData = ITEM_GeneralData.createDefaultData();
            PlayerData = ITEM_PlayerData.createDefaultData();
            WorldsData = ITEM_WorldData.createDefaultData();
            BaseBuildingData = ITEM_BaseBuildingData.createDefaultData();
            UIData = ITEM_UIData.createDefaultData();
            MapData = ITEM_MapData.createDefaultData();
            VehicleData = ITEM_VehicleData.createDefaultData();
            ExternalLockData = ITEM_ExternalLockData.createDefaultData();
            SandstormData = ITEM_SandstormData.createDefaultData();
        }

        internal bool checkver()
        {
            if (version != currentversion)
            {
                version = currentversion;
                return true;
            }
            return false;
        }

        public cfggameplay Clone()
        {
            return new cfggameplay
            {
                version = version,
                GeneralData = GeneralData?.Clone() ?? new ITEM_GeneralData(),
                PlayerData = PlayerData?.Clone() ?? new ITEM_PlayerData(),
                WorldsData = WorldsData?.Clone() ?? new ITEM_WorldData(),
                BaseBuildingData = BaseBuildingData?.Clone() ?? new ITEM_BaseBuildingData(),
                UIData = UIData?.Clone() ?? new ITEM_UIData(),
                MapData = MapData?.Clone() ?? new ITEM_MapData(),
                VehicleData = VehicleData?.Clone() ?? new ITEM_VehicleData(),
                ExternalLockData = ExternalLockData?.Clone() ?? new ITEM_ExternalLockData(),
                SandstormData = SandstormData?.Clone() ?? new ITEM_SandstormData()
            };
        }

        public bool Equals(cfggameplay? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return version == other.version &&
                   Equals(GeneralData, other.GeneralData) &&
                   Equals(PlayerData, other.PlayerData) &&
                   Equals(WorldsData, other.WorldsData) &&
                   Equals(BaseBuildingData, other.BaseBuildingData) &&
                   Equals(UIData, other.UIData) &&
                   Equals(MapData, other.MapData) &&
                   Equals(VehicleData, other.VehicleData) &&
                   Equals(ExternalLockData, other.ExternalLockData) &&
                   Equals(SandstormData, other.SandstormData);
        }

        public override bool Equals(object? obj) => Equals(obj as cfggameplay);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();

            if (version != currentversion)
            {
                fixes.Add($"Updated version from {version} to {currentversion}");
                version = currentversion;
            }
            // Top level sections
            if (GeneralData == null) { GeneralData = ITEM_GeneralData.createDefaultData(); fixes.Add("GeneralData was missing and has been set to defaults."); }
            else { fixes.AddRange(GeneralData.FixMissingOrInvalidFields()); }
            if (PlayerData == null) { PlayerData = ITEM_PlayerData.createDefaultData(); fixes.Add("PlayerData was missing and has been set to defaults."); }
            else { fixes.AddRange(PlayerData.FixMissingOrInvalidFields()); }
            if (WorldsData == null) { WorldsData = ITEM_WorldData.createDefaultData(); fixes.Add("WorldsData was missing and has been set to defaults."); }
            else { fixes.AddRange(WorldsData.FixMissingOrInvalidFields()); }
            if (BaseBuildingData == null) { BaseBuildingData = ITEM_BaseBuildingData.createDefaultData(); fixes.Add("BaseBuildingData was missing and has been set to defaults."); }
            else { fixes.AddRange(BaseBuildingData.FixMissingOrInvalidFields()); }
            if (UIData == null) { UIData = ITEM_UIData.createDefaultData(); fixes.Add("UIData was missing and has been set to defaults."); }
            else { fixes.AddRange(UIData.FixMissingOrInvalidFields()); }
            if (MapData == null) { MapData = ITEM_MapData.createDefaultData(); fixes.Add("MapData was missing and has been set to defaults."); }
            else { fixes.AddRange(MapData.FixMissingOrInvalidFields()); }
            if (VehicleData == null) { VehicleData = ITEM_VehicleData.createDefaultData(); fixes.Add("VehicleData was missing and has been set to defaults."); }
            else { fixes.AddRange(VehicleData.FixMissingOrInvalidFields()); }
            if (ExternalLockData == null) { ExternalLockData = ITEM_ExternalLockData.createDefaultData(); fixes.Add("ExternalLockData was missing and has been set to defaults."); }
            else { fixes.AddRange(ExternalLockData.FixMissingOrInvalidFields()); }
            if (SandstormData == null) { SandstormData = ITEM_SandstormData.createDefaultData(); fixes.Add("SandstormData was missing and has been set to defaults."); }
            else { fixes.AddRange(SandstormData.FixMissingOrInvalidFields()); }

            return fixes;
        }
    }

    public class ITEM_GeneralData : IDeepCloneable<ITEM_GeneralData>, IEquatable<ITEM_GeneralData>
    {
        public bool? disableBaseDamage { get; set; }
        public bool? disableBaseDecay { get; set; }
        public bool? disableContainerDamage { get; set; }
        public bool? disableRespawnDialog { get; set; }
        public bool? disableRespawnInUnconsciousness { get; set; }

        public static ITEM_GeneralData createDefaultData()
        {
            return new ITEM_GeneralData()
            {
                disableBaseDamage = false,
                disableBaseDecay = false,
                disableContainerDamage = false,
                disableRespawnDialog = false,
                disableRespawnInUnconsciousness = false
            };
        }

        public ITEM_GeneralData Clone()
        {
            return new ITEM_GeneralData
            {
                disableBaseDamage = disableBaseDamage,
                disableBaseDecay = disableBaseDecay,
                disableContainerDamage = disableContainerDamage,
                disableRespawnDialog = disableRespawnDialog,
                disableRespawnInUnconsciousness = disableRespawnInUnconsciousness
            };
        }

        public bool Equals(ITEM_GeneralData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return disableBaseDamage == other.disableBaseDamage &&
                    disableBaseDecay == other.disableBaseDecay &&
                   disableContainerDamage == other.disableContainerDamage &&
                   disableRespawnDialog == other.disableRespawnDialog &&
                   disableRespawnInUnconsciousness == other.disableRespawnInUnconsciousness;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_GeneralData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_GeneralData defaultGeneralData = createDefaultData();
            if (disableBaseDamage == null) { disableBaseDamage = defaultGeneralData.disableBaseDamage; fixes.Add("GeneralData.disableBaseDamage has been set to default."); }
            if (disableBaseDecay == null) { disableBaseDecay = defaultGeneralData.disableBaseDecay; fixes.Add("GeneralData.disableBaseDecay has been set to default."); }
            if (disableContainerDamage == null) { disableContainerDamage = defaultGeneralData.disableContainerDamage; fixes.Add("GeneralData.disableContainerDamage has been set to default."); }
            if (disableRespawnDialog == null) { disableRespawnDialog = defaultGeneralData.disableRespawnDialog; fixes.Add("GeneralData.disableRespawnDialog has been set to default."); }
            if (disableRespawnInUnconsciousness == null) { disableRespawnInUnconsciousness = defaultGeneralData.disableRespawnInUnconsciousness; fixes.Add("GeneralData.disableRespawnInUnconsciousness has been set to default."); }
            return fixes;
        }
    }

    public class ITEM_PlayerData : IDeepCloneable<ITEM_PlayerData>, IEquatable<ITEM_PlayerData>
    {
        public bool? disablePersonalLight { get; set; }
        public bool? disable2dMap { get; set; }
        public BindingList<string> spawnGearPresetFiles { get; set; }
        public ITEM_StaminaData StaminaData { get; set; }
        public ITEM_ShockHandlingData ShockHandlingData { get; set; }
        public ITEM_MovementData MovementData { get; set; }
        public ITEM_DrowningData DrowningData { get; set; }
        public ITEM_WeaponObstructionData WeaponObstructionData { get; set; }

        public static ITEM_PlayerData createDefaultData()
        {
            return new ITEM_PlayerData()
            {
                disablePersonalLight = true,
                disable2dMap = false,
                spawnGearPresetFiles = new BindingList<string>(),
                StaminaData = ITEM_StaminaData.createDefaultData(),
                ShockHandlingData = ITEM_ShockHandlingData.createDefaultData(),
                MovementData = ITEM_MovementData.createDefaultData(),
                DrowningData = ITEM_DrowningData.createDefaultData(),
                WeaponObstructionData = ITEM_WeaponObstructionData.createDefaultData()
            };
        }

        public ITEM_PlayerData Clone()
        {
            return new ITEM_PlayerData
            {
                disablePersonalLight = disablePersonalLight,
                disable2dMap = disable2dMap,
                spawnGearPresetFiles = new BindingList<string>(spawnGearPresetFiles?.ToList() ?? new List<string>()),
                StaminaData = StaminaData?.Clone() ?? new ITEM_StaminaData(),
                ShockHandlingData = ShockHandlingData?.Clone() ?? new ITEM_ShockHandlingData(),
                MovementData = MovementData?.Clone() ?? new ITEM_MovementData(),
                DrowningData = DrowningData?.Clone() ?? new ITEM_DrowningData(),
                WeaponObstructionData = WeaponObstructionData?.Clone() ?? new ITEM_WeaponObstructionData()
            };
        }

        public bool Equals(ITEM_PlayerData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return disablePersonalLight == other.disablePersonalLight &&
                disable2dMap == other.disable2dMap &&
                   spawnGearPresetFiles.SequenceEqual(other.spawnGearPresetFiles) &&
                   Equals(StaminaData, other.StaminaData) &&
                   Equals(ShockHandlingData, other.ShockHandlingData) &&
                   Equals(MovementData, other.MovementData) &&
                   Equals(DrowningData, other.DrowningData) &&
                   Equals(WeaponObstructionData, other.WeaponObstructionData);
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_PlayerData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_PlayerData defaultPlayerData = createDefaultData();
            if (disablePersonalLight == null) { disablePersonalLight = defaultPlayerData.disablePersonalLight; fixes.Add("PlayerData.disablePersonalLight has been set to default."); }
            if (disable2dMap == null) { disable2dMap = defaultPlayerData.disable2dMap; fixes.Add("PlayerData.disable2dMap has been set to default."); }

            if (spawnGearPresetFiles == null) { spawnGearPresetFiles = new BindingList<string>(); fixes.Add("PlayerData.spawnGearPresetFiles was missing and has been set to an empty list."); }
            else { } // need to check each gearfile in the list); 
            
            if (StaminaData == null) { StaminaData = defaultPlayerData.StaminaData; fixes.Add("PlayerData.StaminaData was missing and has been set to defaults."); }
            else { fixes.AddRange(StaminaData.FixMissingOrInvalidFields()); }
            if (ShockHandlingData == null) { ShockHandlingData = defaultPlayerData.ShockHandlingData; fixes.Add("PlayerData.ShockHandlingData was missing and has been set to defaults."); }
            else { fixes.AddRange(ShockHandlingData.FixMissingOrInvalidFields()); }
            if (MovementData == null) { MovementData = defaultPlayerData.MovementData; fixes.Add("PlayerData.MovementData was missing and has been set to defaults."); }
            else { fixes.AddRange(MovementData.FixMissingOrInvalidFields()); }
            if (DrowningData == null) { DrowningData = defaultPlayerData.DrowningData; fixes.Add("PlayerData.DrowningData was missing and has been set to defaults."); }
            else { fixes.AddRange(DrowningData.FixMissingOrInvalidFields()); }
            if (WeaponObstructionData == null) { WeaponObstructionData = defaultPlayerData.WeaponObstructionData; fixes.Add("PlayerData.WeaponObstructionData was missing and has been set to defaults."); }
            else { fixes.AddRange(WeaponObstructionData.FixMissingOrInvalidFields()); }

            return fixes;
        }
    }

    public class ITEM_StaminaData : IDeepCloneable<ITEM_StaminaData>, IEquatable<ITEM_StaminaData>
    {
        public decimal? sprintStaminaModifierErc { get; set; }
        public decimal? sprintStaminaModifierCro { get; set; }
        public decimal? staminaWeightLimitThreshold { get; set; }
        public decimal? staminaMax { get; set; }
        public decimal? staminaKgToStaminaPercentPenalty { get; set; }
        public decimal? staminaMinCap { get; set; }
        public decimal? sprintSwimmingStaminaModifier { get; set; }
        public decimal? sprintLadderStaminaModifier { get; set; }
        public decimal? meleeStaminaModifier { get; set; }
        public decimal? obstacleTraversalStaminaModifier { get; set; }
        public decimal? holdBreathStaminaModifier { get; set; }

        public static ITEM_StaminaData createDefaultData()
        {
            return new ITEM_StaminaData()
            {
                sprintStaminaModifierErc = 1.0m,
                sprintStaminaModifierCro = 1.0m,
                staminaWeightLimitThreshold = 6000.0m,
                staminaMax = 100.0m,
                staminaKgToStaminaPercentPenalty = 1.75m,
                staminaMinCap = 5.0m,
                sprintSwimmingStaminaModifier = 1,
                sprintLadderStaminaModifier = 1,
                meleeStaminaModifier = 1,
                obstacleTraversalStaminaModifier = 1,
                holdBreathStaminaModifier = 1
            };
        }

        public ITEM_StaminaData Clone()
        {
            return new ITEM_StaminaData
            {
                sprintStaminaModifierErc = sprintStaminaModifierErc,
                sprintStaminaModifierCro = sprintStaminaModifierCro,
                staminaWeightLimitThreshold = staminaWeightLimitThreshold,
                staminaMax = staminaMax,
                staminaKgToStaminaPercentPenalty = staminaKgToStaminaPercentPenalty,
                staminaMinCap = staminaMinCap,
                sprintSwimmingStaminaModifier = sprintSwimmingStaminaModifier,
                sprintLadderStaminaModifier = sprintLadderStaminaModifier,
                meleeStaminaModifier = meleeStaminaModifier,
                obstacleTraversalStaminaModifier = obstacleTraversalStaminaModifier,
                holdBreathStaminaModifier = holdBreathStaminaModifier
            };
        }

        public bool Equals(ITEM_StaminaData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return sprintStaminaModifierErc == other.sprintStaminaModifierErc &&
                   sprintStaminaModifierCro == other.sprintStaminaModifierCro &&
                   staminaWeightLimitThreshold == other.staminaWeightLimitThreshold &&
                   staminaMax == other.staminaMax &&
                   staminaKgToStaminaPercentPenalty == other.staminaKgToStaminaPercentPenalty &&
                   staminaMinCap == other.staminaMinCap &&
                   sprintSwimmingStaminaModifier == other.sprintSwimmingStaminaModifier &&
                   sprintLadderStaminaModifier == other.sprintLadderStaminaModifier &&
                   meleeStaminaModifier == other.meleeStaminaModifier &&
                   obstacleTraversalStaminaModifier == other.obstacleTraversalStaminaModifier &&
                   holdBreathStaminaModifier == other.holdBreathStaminaModifier;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_StaminaData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_StaminaData defaultStaminaData = createDefaultData();

            if (sprintStaminaModifierErc == null)
            {
                sprintStaminaModifierErc = defaultStaminaData.sprintStaminaModifierErc;
                fixes.Add("PlayerData.StaminaData.sprintStaminaModifierErc was missing and has been set to defaults.");
            }

            if (sprintStaminaModifierCro == null)
            {
                sprintStaminaModifierCro = defaultStaminaData.sprintStaminaModifierCro;
                fixes.Add("PlayerData.StaminaData.sprintStaminaModifierCro was missing and has been set to defaults.");
            }

            if (staminaWeightLimitThreshold == null)
            {
                staminaWeightLimitThreshold = defaultStaminaData.staminaWeightLimitThreshold;
                fixes.Add("PlayerData.StaminaData.staminaWeightLimitThreshold was missing and has been set to defaults.");
            }

            if (staminaMax == null)
            {
                staminaMax = defaultStaminaData.staminaMax;
                fixes.Add("PlayerData.StaminaData.staminaMax was missing and has been set to defaults.");
            }

            if (staminaKgToStaminaPercentPenalty == null)
            {
                staminaKgToStaminaPercentPenalty = defaultStaminaData.staminaKgToStaminaPercentPenalty;
                fixes.Add("PlayerData.StaminaData.staminaKgToStaminaPercentPenalty was missing and has been set to defaults.");
            }

            if (staminaMinCap == null)
            {
                staminaMinCap = defaultStaminaData.staminaMinCap;
                fixes.Add("PlayerData.StaminaData.staminaMinCap was missing and has been set to defaults.");
            }

            if (sprintSwimmingStaminaModifier == null)
            {
                sprintSwimmingStaminaModifier = defaultStaminaData.sprintSwimmingStaminaModifier;
                fixes.Add("PlayerData.StaminaData.sprintSwimmingStaminaModifier was missing and has been set to defaults.");
            }

            if (sprintLadderStaminaModifier == null)
            {
                sprintLadderStaminaModifier = defaultStaminaData.sprintLadderStaminaModifier;
                fixes.Add("PlayerData.StaminaData.sprintLadderStaminaModifier was missing and has been set to defaults.");
            }

            if (meleeStaminaModifier == null)
            {
                meleeStaminaModifier = defaultStaminaData.meleeStaminaModifier;
                fixes.Add("PlayerData.StaminaData.meleeStaminaModifier was missing and has been set to defaults.");
            }

            if (obstacleTraversalStaminaModifier == null)
            {
                obstacleTraversalStaminaModifier = defaultStaminaData.obstacleTraversalStaminaModifier;
                fixes.Add("PlayerData.StaminaData.obstacleTraversalStaminaModifier was missing and has been set to defaults.");
            }

            if (holdBreathStaminaModifier == null)
            {
                holdBreathStaminaModifier = defaultStaminaData.holdBreathStaminaModifier;
                fixes.Add("PlayerData.StaminaData.holdBreathStaminaModifier was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_ShockHandlingData : IDeepCloneable<ITEM_ShockHandlingData>, IEquatable<ITEM_ShockHandlingData>
    {
        public decimal? shockRefillSpeedConscious { get; set; }
        public decimal? shockRefillSpeedUnconscious { get; set; }
        public bool? allowRefillSpeedModifier { get; set; }

        public static ITEM_ShockHandlingData createDefaultData()
        {
            return new ITEM_ShockHandlingData()
            {
                shockRefillSpeedConscious = 5.0m,
                shockRefillSpeedUnconscious = 1.0m,
                allowRefillSpeedModifier = true
            };
        }

        public ITEM_ShockHandlingData Clone()
        {
            return new ITEM_ShockHandlingData
            {
                shockRefillSpeedConscious = shockRefillSpeedConscious,
                shockRefillSpeedUnconscious = shockRefillSpeedUnconscious,
                allowRefillSpeedModifier = allowRefillSpeedModifier
            };
        }

        public bool Equals(ITEM_ShockHandlingData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return shockRefillSpeedConscious == other.shockRefillSpeedConscious &&
                   shockRefillSpeedUnconscious == other.shockRefillSpeedUnconscious &&
                   allowRefillSpeedModifier == other.allowRefillSpeedModifier;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_ShockHandlingData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_ShockHandlingData defaultShockHandlingData = createDefaultData();

            if (shockRefillSpeedConscious == null)
            {
                shockRefillSpeedConscious = defaultShockHandlingData.shockRefillSpeedConscious;
                fixes.Add("PlayerData.ShockHandlingData.shockRefillSpeedConscious was missing and has been set to defaults.");
            }

            if (shockRefillSpeedUnconscious == null)
            {
                shockRefillSpeedUnconscious = defaultShockHandlingData.shockRefillSpeedUnconscious;
                fixes.Add("PlayerData.ShockHandlingData.shockRefillSpeedUnconscious was missing and has been set to defaults.");
            }

            if (allowRefillSpeedModifier == null)
            {
                allowRefillSpeedModifier = defaultShockHandlingData.allowRefillSpeedModifier;
                fixes.Add("PlayerData.ShockHandlingData.allowRefillSpeedModifier was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_MovementData : IDeepCloneable<ITEM_MovementData>, IEquatable<ITEM_MovementData>
    {
        public decimal? timeToStrafeJog { get; set; }
        public decimal? rotationSpeedJog { get; set; }
        public decimal? timeToSprint { get; set; }
        public decimal? timeToStrafeSprint { get; set; }
        public decimal? rotationSpeedSprint { get; set; }
        public bool? allowStaminaAffectInertia { get; set; }

        public static ITEM_MovementData createDefaultData()
        {
            return new ITEM_MovementData()
            {
                timeToStrafeJog = 0.1m,
                rotationSpeedJog = 0.3m,
                timeToSprint = 0.45m,
                timeToStrafeSprint = 0.3m,
                rotationSpeedSprint = 0.15m,
                allowStaminaAffectInertia = true
            };
        }

        public ITEM_MovementData Clone()
        {
            return new ITEM_MovementData
            {
                timeToStrafeJog = timeToStrafeJog,
                rotationSpeedJog = rotationSpeedJog,
                timeToSprint = timeToSprint,
                timeToStrafeSprint = timeToStrafeSprint,
                rotationSpeedSprint = rotationSpeedSprint,
                allowStaminaAffectInertia = allowStaminaAffectInertia
            };
        }

        public bool Equals(ITEM_MovementData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return timeToStrafeJog == other.timeToStrafeJog &&
                   rotationSpeedJog == other.rotationSpeedJog &&
                   timeToSprint == other.timeToSprint &&
                   timeToStrafeSprint == other.timeToStrafeSprint &&
                   rotationSpeedSprint == other.rotationSpeedSprint &&
                   allowStaminaAffectInertia == other.allowStaminaAffectInertia;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_MovementData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_MovementData defaultMovementData = createDefaultData();

            if (timeToStrafeJog == null)
            {
                timeToStrafeJog = defaultMovementData.timeToStrafeJog;
                fixes.Add("PlayerData.MovementData.timeToStrafeJog was missing and has been set to defaults.");
            }

            if (rotationSpeedJog == null)
            {
                rotationSpeedJog = defaultMovementData.rotationSpeedJog;
                fixes.Add("PlayerData.MovementData.rotationSpeedJog was missing and has been set to defaults.");
            }

            if (timeToSprint == null)
            {
                timeToSprint = defaultMovementData.timeToSprint;
                fixes.Add("PlayerData.MovementData.timeToSprint was missing and has been set to defaults.");
            }

            if (timeToStrafeSprint == null)
            {
                timeToStrafeSprint = defaultMovementData.timeToStrafeSprint;
                fixes.Add("PlayerData.MovementData.timeToStrafeSprint was missing and has been set to defaults.");
            }

            if (rotationSpeedSprint == null)
            {
                rotationSpeedSprint = defaultMovementData.rotationSpeedSprint;
                fixes.Add("PlayerData.MovementData.rotationSpeedSprint was missing and has been set to defaults.");
            }

            if (allowStaminaAffectInertia == null)
            {
                allowStaminaAffectInertia = defaultMovementData.allowStaminaAffectInertia;
                fixes.Add("PlayerData.MovementData.allowStaminaAffectInertia was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_DrowningData : IDeepCloneable<ITEM_DrowningData>, IEquatable<ITEM_DrowningData>
    {
        public decimal? staminaDepletionSpeed { get; set; }
        public decimal? healthDepletionSpeed { get; set; }
        public decimal? shockDepletionSpeed { get; set; }

        public static ITEM_DrowningData createDefaultData()
        {
            return new ITEM_DrowningData()
            {
                staminaDepletionSpeed = 10.0m,
                healthDepletionSpeed = 10.0m,
                shockDepletionSpeed = 10.0m
            };
        }

        public ITEM_DrowningData Clone()
        {
            return new ITEM_DrowningData
            {
                staminaDepletionSpeed = staminaDepletionSpeed,
                healthDepletionSpeed = healthDepletionSpeed,
                shockDepletionSpeed = shockDepletionSpeed
            };
        }

        public bool Equals(ITEM_DrowningData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return staminaDepletionSpeed == other.staminaDepletionSpeed &&
                   healthDepletionSpeed == other.healthDepletionSpeed &&
                   shockDepletionSpeed == other.shockDepletionSpeed;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_DrowningData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_DrowningData defaultDrowningData = createDefaultData();

            if (staminaDepletionSpeed == null)
            {
                staminaDepletionSpeed = defaultDrowningData.staminaDepletionSpeed;
                fixes.Add("PlayerData.DrowningData.staminaDepletionSpeed was missing and has been set to defaults.");
            }

            if (healthDepletionSpeed == null)
            {
                healthDepletionSpeed = defaultDrowningData.healthDepletionSpeed;
                fixes.Add("PlayerData.DrowningData.healthDepletionSpeed was missing and has been set to defaults.");
            }

            if (shockDepletionSpeed == null)
            {
                shockDepletionSpeed = defaultDrowningData.shockDepletionSpeed;
                fixes.Add("PlayerData.DrowningData.shockDepletionSpeed was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_WeaponObstructionData : IDeepCloneable<ITEM_WeaponObstructionData>, IEquatable<ITEM_WeaponObstructionData>
    {
        public EWeaponObstructionMode? staticMode { get; set; }
        public EWeaponObstructionMode? dynamicMode { get; set; }

        public static ITEM_WeaponObstructionData createDefaultData()
        {
            return new ITEM_WeaponObstructionData()
            {
                staticMode = EWeaponObstructionMode.ENABLED,
                dynamicMode = EWeaponObstructionMode.ENABLED
            };
        }

        public ITEM_WeaponObstructionData Clone()
        {
            return new ITEM_WeaponObstructionData
            {
                staticMode = staticMode,
                dynamicMode = dynamicMode
            };
        }

        public bool Equals(ITEM_WeaponObstructionData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return staticMode == other.staticMode &&
                   dynamicMode == other.dynamicMode;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_WeaponObstructionData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            if (!staticMode.HasValue || !Enum.IsDefined(staticMode.Value))
            {
                fixes.Add($"PlayerData.WeaponObstructionData.staticMode had invalid value {(int)staticMode} and was reset to ENABLED.");
                staticMode = EWeaponObstructionMode.ENABLED;
            }
            if (!dynamicMode.HasValue || !Enum.IsDefined(dynamicMode.Value))
            {
                fixes.Add($"PlayerData.WeaponObstructionData.dynamicMode had invalid value {(int)dynamicMode} and was reset to ENABLED.");
                dynamicMode = EWeaponObstructionMode.ENABLED;
            }
            return fixes;
        }
    }

    public class ITEM_WorldData : IDeepCloneable<ITEM_WorldData>, IEquatable<ITEM_WorldData>
    {
        public int? lightingConfig { get; set; }
        public bool? bunkerBroadcastEnabled { get; set; }
        public BindingList<string> objectSpawnersArr { get; set; }
        public BindingList<decimal> environmentMinTemps { get; set; }
        public BindingList<decimal> environmentMaxTemps { get; set; }
        public BindingList<decimal> wetnessWeightModifiers { get; set; }
        public BindingList<string> playerRestrictedAreaFiles { get; set; }

        public static ITEM_WorldData createDefaultData()
        {
            decimal[] mintemp = { -3, -2, 0, 4, 9, 14, 18, 17, 12, 7, 4, 0 };
            decimal[] maxtemp = { 3, 5, 7, 14, 19, 24, 26, 25, 21, 16, 10, 5 };
            decimal[] wetness = { 1.0m, 1.0m, 1.33m, 1.66m, 2.0m };
            return new ITEM_WorldData()
            {
                lightingConfig = 1,
                bunkerBroadcastEnabled = false,
                objectSpawnersArr = new BindingList<string>(),
                environmentMaxTemps = new BindingList<decimal>(maxtemp.ToList()),
                environmentMinTemps = new BindingList<decimal>(mintemp.ToList()),
                wetnessWeightModifiers = new BindingList<decimal>(wetness.ToList()),
                playerRestrictedAreaFiles = new BindingList<string>()
            };
        }

        public ITEM_WorldData Clone()
        {
            return new ITEM_WorldData
            {
                lightingConfig = lightingConfig,
                bunkerBroadcastEnabled = bunkerBroadcastEnabled,
                objectSpawnersArr = new BindingList<string>(objectSpawnersArr?.ToList() ?? new List<string>()),
                environmentMinTemps = new BindingList<decimal>(environmentMinTemps?.ToList() ?? new List<decimal>()),
                environmentMaxTemps = new BindingList<decimal>(environmentMaxTemps?.ToList() ?? new List<decimal>()),
                wetnessWeightModifiers = new BindingList<decimal>(wetnessWeightModifiers?.ToList() ?? new List<decimal>()),
                playerRestrictedAreaFiles = new BindingList<string>(playerRestrictedAreaFiles?.ToList() ?? new List<string>())
            };
        }

        public bool Equals(ITEM_WorldData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return lightingConfig == other.lightingConfig &&
                   bunkerBroadcastEnabled == other.bunkerBroadcastEnabled &&
                   objectSpawnersArr.SequenceEqual(other.objectSpawnersArr) &&
                   environmentMinTemps.SequenceEqual(other.environmentMinTemps) &&
                   environmentMaxTemps.SequenceEqual(other.environmentMaxTemps) &&
                   wetnessWeightModifiers.SequenceEqual(other.wetnessWeightModifiers) &&
                   playerRestrictedAreaFiles.SequenceEqual(other.playerRestrictedAreaFiles);
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_WorldData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_WorldData worldDefaults = createDefaultData();
            if (lightingConfig is not (0 or 1))
            {
                fixes.Add($"WorldsData.lightingConfig had invalid value {lightingConfig} and was reset to {worldDefaults.lightingConfig}.");
                lightingConfig = worldDefaults.lightingConfig;
            }
            if (bunkerBroadcastEnabled == null)
            {
                fixes.Add($"WorldsData.bunkerBroadcastEnabled was null and was reset to {worldDefaults.bunkerBroadcastEnabled}.");
                bunkerBroadcastEnabled = worldDefaults.bunkerBroadcastEnabled;
            }
            if (objectSpawnersArr == null) { objectSpawnersArr = new BindingList<string>(); fixes.Add("WorldsData.objectSpawnersArr was missing and has been set to an empty list."); }
            if (playerRestrictedAreaFiles == null) { playerRestrictedAreaFiles = new BindingList<string>(); fixes.Add("WorldsData.playerRestrictedAreaFiles was missing and has been set to an empty list."); }
            if (environmentMinTemps?.Count != 12)
            {
                fixes.Add("WorldsData.environmentMinTemps was missing or did not have 12 monthly values and was reset to defaults.");
                environmentMinTemps = worldDefaults.environmentMinTemps;
            }
            if (environmentMaxTemps?.Count != 12)
            {
                fixes.Add("WorldsData.environmentMaxTemps was missing or did not have 12 monthly values and was reset to defaults.");
                environmentMaxTemps = worldDefaults.environmentMaxTemps;
            }
            if (wetnessWeightModifiers?.Count != 5)
            {
                fixes.Add("WorldsData.wetnessWeightModifiers was missing or did not have 5 values and was reset to defaults.");
                wetnessWeightModifiers = worldDefaults.wetnessWeightModifiers;
            }
            return fixes;
        }
    }

    public class ITEM_BaseBuildingData : IDeepCloneable<ITEM_BaseBuildingData>, IEquatable<ITEM_BaseBuildingData>
    {
        public ITEM_HologramData HologramData { get; set; }
        public ITEM_ConstructionData ConstructionData { get; set; }

        public static ITEM_BaseBuildingData createDefaultData()
        {
            return new ITEM_BaseBuildingData()
            {
                HologramData = ITEM_HologramData.createDefaultData(),
                ConstructionData = ITEM_ConstructionData.createDefaultData()
            };
        }

        public ITEM_BaseBuildingData Clone()
        {
            return new ITEM_BaseBuildingData
            {
                HologramData = HologramData?.Clone() ?? new ITEM_HologramData(),
                ConstructionData = ConstructionData?.Clone() ?? new ITEM_ConstructionData()
            };
        }

        public bool Equals(ITEM_BaseBuildingData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return Equals(HologramData, other.HologramData) &&
                   Equals(ConstructionData, other.ConstructionData);
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_BaseBuildingData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            if (HologramData == null) { HologramData = ITEM_HologramData.createDefaultData(); fixes.Add("BaseBuildingData.HologramData was missing and has been set to defaults."); }
            else { fixes.AddRange(HologramData.FixMissingOrInvalidFields()); }
            if (ConstructionData == null) { ConstructionData = ITEM_ConstructionData.createDefaultData(); fixes.Add("BaseBuildingData.ConstructionData was missing and has been set to defaults."); }
            else { fixes.AddRange(ConstructionData.FixMissingOrInvalidFields()); }
            return fixes;
        }
    }

    public class ITEM_HologramData : IDeepCloneable<ITEM_HologramData>, IEquatable<ITEM_HologramData>
    {
        public bool? disableIsCollidingBBoxCheck { get; set; }
        public bool? disableIsCollidingPlayerCheck { get; set; }
        public bool? disableIsClippingRoofCheck { get; set; }
        public bool? disableIsBaseViableCheck { get; set; }
        public bool? disableIsCollidingGPlotCheck { get; set; }
        public bool? disableIsCollidingAngleCheck { get; set; }
        public bool? disableIsPlacementPermittedCheck { get; set; }
        public bool? disableHeightPlacementCheck { get; set; }
        public bool? disableIsUnderwaterCheck { get; set; }
        public bool? disableIsInTerrainCheck { get; set; }
        public bool? disableColdAreaPlacementCheck { get; set; }
        public BindingList<string> disallowedTypesInUnderground { get; set; }

        public static ITEM_HologramData createDefaultData()
        {
            return new ITEM_HologramData()
            {
                disableIsCollidingBBoxCheck = false,
                disableIsCollidingPlayerCheck = false,
                disableIsClippingRoofCheck = false,
                disableIsBaseViableCheck = false,
                disableIsCollidingGPlotCheck = false,
                disableIsCollidingAngleCheck = false,
                disableIsPlacementPermittedCheck = false,
                disableHeightPlacementCheck = false,
                disableIsUnderwaterCheck = false,
                disableIsInTerrainCheck = false,
                disableColdAreaPlacementCheck = false,
                disallowedTypesInUnderground = new BindingList<string>(new[] { "FenceKit", "TerritoryFlagKit", "WatchtowerKit" })
            };
        }

        public ITEM_HologramData Clone()
        {
            return new ITEM_HologramData
            {
                disableIsCollidingBBoxCheck = disableIsCollidingBBoxCheck,
                disableIsCollidingPlayerCheck = disableIsCollidingPlayerCheck,
                disableIsClippingRoofCheck = disableIsClippingRoofCheck,
                disableIsBaseViableCheck = disableIsBaseViableCheck,
                disableIsCollidingGPlotCheck = disableIsCollidingGPlotCheck,
                disableIsCollidingAngleCheck = disableIsCollidingAngleCheck,
                disableIsPlacementPermittedCheck = disableIsPlacementPermittedCheck,
                disableHeightPlacementCheck = disableHeightPlacementCheck,
                disableIsUnderwaterCheck = disableIsUnderwaterCheck,
                disableIsInTerrainCheck = disableIsInTerrainCheck,
                disableColdAreaPlacementCheck = disableColdAreaPlacementCheck,
                disallowedTypesInUnderground = new BindingList<string>(
                    disallowedTypesInUnderground?.ToList() ?? new List<string>())
            };
        }

        public bool Equals(ITEM_HologramData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return disableIsCollidingBBoxCheck == other.disableIsCollidingBBoxCheck &&
                   disableIsCollidingPlayerCheck == other.disableIsCollidingPlayerCheck &&
                   disableIsClippingRoofCheck == other.disableIsClippingRoofCheck &&
                   disableIsBaseViableCheck == other.disableIsBaseViableCheck &&
                   disableIsCollidingGPlotCheck == other.disableIsCollidingGPlotCheck &&
                   disableIsCollidingAngleCheck == other.disableIsCollidingAngleCheck &&
                   disableIsPlacementPermittedCheck == other.disableIsPlacementPermittedCheck &&
                   disableHeightPlacementCheck == other.disableHeightPlacementCheck &&
                   disableIsUnderwaterCheck == other.disableIsUnderwaterCheck &&
                   disableIsInTerrainCheck == other.disableIsInTerrainCheck &&
                   disableColdAreaPlacementCheck == other.disableColdAreaPlacementCheck &&
                   disallowedTypesInUnderground.SequenceEqual(other.disallowedTypesInUnderground);
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_HologramData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_HologramData defaultHologramData = createDefaultData();

            if (disableIsCollidingBBoxCheck == null)
            {
                disableIsCollidingBBoxCheck = defaultHologramData.disableIsCollidingBBoxCheck;
                fixes.Add("PlayerData.HologramData.disableIsCollidingBBoxCheck was missing and has been set to defaults.");
            }

            if (disableIsCollidingPlayerCheck == null)
            {
                disableIsCollidingPlayerCheck = defaultHologramData.disableIsCollidingPlayerCheck;
                fixes.Add("PlayerData.HologramData.disableIsCollidingPlayerCheck was missing and has been set to defaults.");
            }

            if (disableIsClippingRoofCheck == null)
            {
                disableIsClippingRoofCheck = defaultHologramData.disableIsClippingRoofCheck;
                fixes.Add("PlayerData.HologramData.disableIsClippingRoofCheck was missing and has been set to defaults.");
            }

            if (disableIsBaseViableCheck == null)
            {
                disableIsBaseViableCheck = defaultHologramData.disableIsBaseViableCheck;
                fixes.Add("PlayerData.HologramData.disableIsBaseViableCheck was missing and has been set to defaults.");
            }

            if (disableIsCollidingGPlotCheck == null)
            {
                disableIsCollidingGPlotCheck = defaultHologramData.disableIsCollidingGPlotCheck;
                fixes.Add("PlayerData.HologramData.disableIsCollidingGPlotCheck was missing and has been set to defaults.");
            }

            if (disableIsCollidingAngleCheck == null)
            {
                disableIsCollidingAngleCheck = defaultHologramData.disableIsCollidingAngleCheck;
                fixes.Add("PlayerData.HologramData.disableIsCollidingAngleCheck was missing and has been set to defaults.");
            }

            if (disableIsPlacementPermittedCheck == null)
            {
                disableIsPlacementPermittedCheck = defaultHologramData.disableIsPlacementPermittedCheck;
                fixes.Add("PlayerData.HologramData.disableIsPlacementPermittedCheck was missing and has been set to defaults.");
            }

            if (disableHeightPlacementCheck == null)
            {
                disableHeightPlacementCheck = defaultHologramData.disableHeightPlacementCheck;
                fixes.Add("PlayerData.HologramData.disableHeightPlacementCheck was missing and has been set to defaults.");
            }

            if (disableIsUnderwaterCheck == null)
            {
                disableIsUnderwaterCheck = defaultHologramData.disableIsUnderwaterCheck;
                fixes.Add("PlayerData.HologramData.disableIsUnderwaterCheck was missing and has been set to defaults.");
            }

            if (disableIsInTerrainCheck == null)
            {
                disableIsInTerrainCheck = defaultHologramData.disableIsInTerrainCheck;
                fixes.Add("PlayerData.HologramData.disableIsInTerrainCheck was missing and has been set to defaults.");
            }

            if (disableColdAreaPlacementCheck == null)
            {
                disableColdAreaPlacementCheck = defaultHologramData.disableColdAreaPlacementCheck;
                fixes.Add("PlayerData.HologramData.disableColdAreaPlacementCheck was missing and has been set to defaults.");
            }

            if (disallowedTypesInUnderground == null)
            {
                disallowedTypesInUnderground = new BindingList<string>(
                    defaultHologramData.disallowedTypesInUnderground.ToList());

                fixes.Add("PlayerData.HologramData.disallowedTypesInUnderground was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_ConstructionData : IDeepCloneable<ITEM_ConstructionData>, IEquatable<ITEM_ConstructionData>
    {
        public bool? disablePerformRoofCheck { get; set; }
        public bool? disableIsCollidingCheck { get; set; }
        public bool? disableDistanceCheck { get; set; }
        public bool? disableItemFalling {  get; set; }
        public bool? disableDropAttachmentsOnFall { get; set; }
        public bool? disableRefundMaterialsOnFall { get; set; }

        public static ITEM_ConstructionData createDefaultData()
        {
            return new ITEM_ConstructionData()
            {
                disablePerformRoofCheck = false,
                disableIsCollidingCheck = false,
                disableDistanceCheck = false,
                disableItemFalling = false,
                disableDropAttachmentsOnFall = false,
                disableRefundMaterialsOnFall = false,
            };
        }
        public ITEM_ConstructionData Clone()
        {
            return new ITEM_ConstructionData
            {
                disablePerformRoofCheck = disablePerformRoofCheck,
                disableIsCollidingCheck = disableIsCollidingCheck,
                disableDistanceCheck = disableDistanceCheck,
                disableItemFalling = disableItemFalling,
                disableDropAttachmentsOnFall = disableDropAttachmentsOnFall,
                disableRefundMaterialsOnFall = disableRefundMaterialsOnFall
            };
        }
        public bool Equals(ITEM_ConstructionData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return disablePerformRoofCheck == other.disablePerformRoofCheck &&
                   disableIsCollidingCheck == other.disableIsCollidingCheck &&
                   disableDistanceCheck == other.disableDistanceCheck &&
                   disableItemFalling == other.disableItemFalling &&
                   disableDropAttachmentsOnFall == other.disableDropAttachmentsOnFall &&
                   disableRefundMaterialsOnFall == other.disableRefundMaterialsOnFall;

        }
        public override bool Equals(object? obj) => Equals(obj as ITEM_ConstructionData);
        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_ConstructionData defaultConstructionData = createDefaultData();

            if (disablePerformRoofCheck == null)
            {
                disablePerformRoofCheck = defaultConstructionData.disablePerformRoofCheck;
                fixes.Add("PlayerData.ConstructionData.disablePerformRoofCheck was missing and has been set to defaults.");
            }

            if (disableIsCollidingCheck == null)
            {
                disableIsCollidingCheck = defaultConstructionData.disableIsCollidingCheck;
                fixes.Add("PlayerData.ConstructionData.disableIsCollidingCheck was missing and has been set to defaults.");
            }

            if (disableDistanceCheck == null)
            {
                disableDistanceCheck = defaultConstructionData.disableDistanceCheck;
                fixes.Add("PlayerData.ConstructionData.disableDistanceCheck was missing and has been set to defaults.");
            }

            if (disableItemFalling == null)
            {
                disableItemFalling = defaultConstructionData.disableItemFalling;
                fixes.Add("PlayerData.ConstructionData.disableItemFalling was missing and has been set to defaults.");
            }

            if (disableDropAttachmentsOnFall == null)
            {
                disableDropAttachmentsOnFall = defaultConstructionData.disableDropAttachmentsOnFall;
                fixes.Add("PlayerData.ConstructionData.disableDropAttachmentsOnFall was missing and has been set to defaults.");
            }

            if (disableRefundMaterialsOnFall == null)
            {
                disableRefundMaterialsOnFall = defaultConstructionData.disableRefundMaterialsOnFall;
                fixes.Add("PlayerData.ConstructionData.disableRefundMaterialsOnFall was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_UIData : IDeepCloneable<ITEM_UIData>, IEquatable<ITEM_UIData>
    {
        public bool? use3DMap { get; set; }
        public ITEM_HitIndicationData HitIndicationData { get; set; }

        public static ITEM_UIData createDefaultData()
        {
            return new ITEM_UIData()
            {
                use3DMap = false,
                HitIndicationData = ITEM_HitIndicationData.createDefaultData()
            };
        }

        public ITEM_UIData Clone()
        {
            return new ITEM_UIData
            {
                use3DMap = use3DMap,
                HitIndicationData = HitIndicationData?.Clone() ?? new ITEM_HitIndicationData()
            };
        }

        public bool Equals(ITEM_UIData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return use3DMap == other.use3DMap &&
                   Equals(HitIndicationData, other.HitIndicationData);
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_UIData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_UIData defaultUiData = createDefaultData();
            if (use3DMap == null)
            {
                use3DMap = defaultUiData.use3DMap;
                fixes.Add("UIData.use3DMap was missing and has been set to defaults.");
            }

            if (HitIndicationData == null) { HitIndicationData = defaultUiData.HitIndicationData; fixes.Add("UIData.HitIndicationData was missing and has been set to defaults."); }
            else { fixes.AddRange(HitIndicationData.FixMissingOrInvalidFields()); }

            return fixes;
        }
    }

    public class ITEM_HitIndicationData : IDeepCloneable<ITEM_HitIndicationData>, IEquatable<ITEM_HitIndicationData>
    {
        public bool? hitDirectionOverrideEnabled { get; set; }
        public int? hitDirectionBehaviour { get; set; }
        public int? hitDirectionStyle { get; set; }
        public string? hitDirectionIndicatorColorStr { get; set; }
        public decimal? hitDirectionMaxDuration { get; set; }
        public decimal? hitDirectionBreakPointRelative { get; set; }
        public decimal? hitDirectionScatter { get; set; }
        public bool? hitIndicationPostProcessEnabled { get; set; }

        public static ITEM_HitIndicationData createDefaultData()
        {
            return new ITEM_HitIndicationData()
            {
                hitDirectionOverrideEnabled = false,
                hitDirectionBehaviour = 1,
                hitDirectionStyle = 0,
                hitDirectionIndicatorColorStr = "0xffbb0a1e",
                hitDirectionMaxDuration = 2.0m,
                hitDirectionBreakPointRelative = 0.2m,
                hitDirectionScatter = 10.0m,
                hitIndicationPostProcessEnabled = true
            };
        }

        public ITEM_HitIndicationData Clone()
        {
            return new ITEM_HitIndicationData
            {
                hitDirectionOverrideEnabled = hitDirectionOverrideEnabled,
                hitDirectionBehaviour = hitDirectionBehaviour,
                hitDirectionStyle = hitDirectionStyle,
                hitDirectionIndicatorColorStr = hitDirectionIndicatorColorStr,
                hitDirectionMaxDuration = hitDirectionMaxDuration,
                hitDirectionBreakPointRelative = hitDirectionBreakPointRelative,
                hitDirectionScatter = hitDirectionScatter,
                hitIndicationPostProcessEnabled = hitIndicationPostProcessEnabled
            };
        }

        public bool Equals(ITEM_HitIndicationData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return hitDirectionOverrideEnabled == other.hitDirectionOverrideEnabled &&
                   hitDirectionBehaviour == other.hitDirectionBehaviour &&
                   hitDirectionStyle == other.hitDirectionStyle &&
                   hitDirectionIndicatorColorStr == other.hitDirectionIndicatorColorStr &&
                   hitDirectionMaxDuration == other.hitDirectionMaxDuration &&
                   hitDirectionBreakPointRelative == other.hitDirectionBreakPointRelative &&
                   hitDirectionScatter == other.hitDirectionScatter &&
                   hitIndicationPostProcessEnabled == other.hitIndicationPostProcessEnabled;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_HitIndicationData);
        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_HitIndicationData defaultHitIndicationData = createDefaultData();

            if (hitDirectionOverrideEnabled == null)
            {
                hitDirectionOverrideEnabled = defaultHitIndicationData.hitDirectionOverrideEnabled;
                fixes.Add("UIData.HitIndicationData.hitDirectionOverrideEnabled was missing and has been set to defaults.");
            }

            if (hitDirectionBehaviour == null)
            {
                hitDirectionBehaviour = defaultHitIndicationData.hitDirectionBehaviour;
                fixes.Add("UIData.HitIndicationData.hitDirectionBehaviour was missing and has been set to defaults.");
            }
            else if (hitDirectionBehaviour is < 0 or > 2)
            {
                fixes.Add($"UIData.HitIndicationData.hitDirectionBehaviour had invalid value {hitDirectionBehaviour} and was reset to {defaultHitIndicationData.hitDirectionBehaviour}.");
                hitDirectionBehaviour = defaultHitIndicationData.hitDirectionBehaviour;
            }

            if (hitDirectionStyle == null)
            {
                hitDirectionStyle = defaultHitIndicationData.hitDirectionStyle;
                fixes.Add("UIData.HitIndicationData.hitDirectionStyle was missing and has been set to defaults.");
            }
            else if (hitDirectionStyle is < 0 or > 2)
            {
                fixes.Add($"UIData.HitIndicationData.hitDirectionStyle had invalid value {hitDirectionStyle} and was reset to {defaultHitIndicationData.hitDirectionStyle}.");
                hitDirectionStyle = defaultHitIndicationData.hitDirectionStyle;
            }

            if (string.IsNullOrWhiteSpace(hitDirectionIndicatorColorStr))
            {
                fixes.Add($"UIData.HitIndicationData.hitDirectionIndicatorColorStr was missing and was reset to {defaultHitIndicationData.hitDirectionIndicatorColorStr}.");
                hitDirectionIndicatorColorStr = defaultHitIndicationData.hitDirectionIndicatorColorStr;
            }

            if (hitDirectionMaxDuration == null)
            {
                hitDirectionMaxDuration = defaultHitIndicationData.hitDirectionMaxDuration;
                fixes.Add("UIData.HitIndicationData.hitDirectionMaxDuration was missing and has been set to defaults.");
            }

            if (hitDirectionBreakPointRelative == null)
            {
                hitDirectionBreakPointRelative = defaultHitIndicationData.hitDirectionBreakPointRelative;
                fixes.Add("UIData.HitIndicationData.hitDirectionBreakPointRelative was missing and has been set to defaults.");
            }

            if (hitDirectionScatter == null)
            {
                hitDirectionScatter = defaultHitIndicationData.hitDirectionScatter;
                fixes.Add("UIData.HitIndicationData.hitDirectionScatter was missing and has been set to defaults.");
            }

            if (hitIndicationPostProcessEnabled == null)
            {
                hitIndicationPostProcessEnabled = defaultHitIndicationData.hitIndicationPostProcessEnabled;
                fixes.Add("UIData.HitIndicationData.hitIndicationPostProcessEnabled was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_MapData : IDeepCloneable<ITEM_MapData>, IEquatable<ITEM_MapData>
    {
        public bool? ignoreMapOwnership { get; set; }
        public bool? ignoreNavItemsOwnership { get; set; }
        public bool? displayPlayerPosition { get; set; }
        public bool? displayNavInfo { get; set; }

        public static ITEM_MapData createDefaultData()
        {
            return new ITEM_MapData()
            {
                ignoreMapOwnership = false,
                ignoreNavItemsOwnership = false,
                displayPlayerPosition = false,
                displayNavInfo = true
            };
        }

        public ITEM_MapData Clone()
        {
            return new ITEM_MapData
            {
                ignoreMapOwnership = ignoreMapOwnership,
                ignoreNavItemsOwnership = ignoreNavItemsOwnership,
                displayPlayerPosition = displayPlayerPosition,
                displayNavInfo = displayNavInfo
            };
        }

        public bool Equals(ITEM_MapData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return ignoreMapOwnership == other.ignoreMapOwnership &&
                   ignoreNavItemsOwnership == other.ignoreNavItemsOwnership &&
                   displayPlayerPosition == other.displayPlayerPosition &&
                   displayNavInfo == other.displayNavInfo;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_MapData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_MapData defaultMapData = createDefaultData();

            if (ignoreMapOwnership == null)
            {
                ignoreMapOwnership = defaultMapData.ignoreMapOwnership;
                fixes.Add("UIData.MapData.ignoreMapOwnership was missing and has been set to defaults.");
            }

            if (ignoreNavItemsOwnership == null)
            {
                ignoreNavItemsOwnership = defaultMapData.ignoreNavItemsOwnership;
                fixes.Add("UIData.MapData.ignoreNavItemsOwnership was missing and has been set to defaults.");
            }

            if (displayPlayerPosition == null)
            {
                displayPlayerPosition = defaultMapData.displayPlayerPosition;
                fixes.Add("UIData.MapData.displayPlayerPosition was missing and has been set to defaults.");
            }

            if (displayNavInfo == null)
            {
                displayNavInfo = defaultMapData.displayNavInfo;
                fixes.Add("UIData.MapData.displayNavInfo was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_VehicleData : IDeepCloneable<ITEM_VehicleData>, IEquatable<ITEM_VehicleData>
    {
        public decimal? boatDecayMultiplier { get; set; }
        public decimal? motorbikeDecayMultiplier { get; set; }
        public decimal? carDecayMultiplier { get; set; }
        public bool? canDetachAttachedCarWheels { get; set; }
        public bool? canDamageAttachedCarWheels { get; set; }
        public bool? canDetachAttachedBikeWheels { get; set; }
        public bool? canDamageAttachedBikeWheels { get; set; }

        public static ITEM_VehicleData createDefaultData()
        {
            return new ITEM_VehicleData()
            {
                boatDecayMultiplier = 1,
                motorbikeDecayMultiplier = 1,
                carDecayMultiplier = 0,
                canDetachAttachedCarWheels = true,
                canDamageAttachedCarWheels = true,
                canDetachAttachedBikeWheels = true,
                canDamageAttachedBikeWheels = true
            };
        }

        public ITEM_VehicleData Clone()
        {
            return new ITEM_VehicleData
            {
                boatDecayMultiplier = boatDecayMultiplier,
                motorbikeDecayMultiplier = motorbikeDecayMultiplier,
                carDecayMultiplier = carDecayMultiplier,
                canDetachAttachedCarWheels = canDetachAttachedCarWheels,
                canDamageAttachedCarWheels = canDamageAttachedCarWheels,
                canDetachAttachedBikeWheels = canDetachAttachedBikeWheels,
                canDamageAttachedBikeWheels = canDamageAttachedBikeWheels
            };
        }

        public bool Equals(ITEM_VehicleData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            if (boatDecayMultiplier != other.boatDecayMultiplier ||
                motorbikeDecayMultiplier != other.motorbikeDecayMultiplier ||
                carDecayMultiplier != other.carDecayMultiplier ||
                canDetachAttachedCarWheels != other.canDetachAttachedCarWheels ||
                canDamageAttachedCarWheels != other.canDamageAttachedCarWheels ||
                canDetachAttachedBikeWheels != other.canDetachAttachedBikeWheels ||
                canDamageAttachedBikeWheels != other.canDamageAttachedBikeWheels)
                return false;

            return true;
        }

        public override bool Equals(object? obj) => Equals(obj as ITEM_VehicleData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_VehicleData defaultVehicleData = createDefaultData();

            if (boatDecayMultiplier == null)
            {
                boatDecayMultiplier = defaultVehicleData.boatDecayMultiplier;
                fixes.Add("VehicleData.boatDecayMultiplier was missing and has been set to defaults.");
            }

            if (motorbikeDecayMultiplier == null)
            {
                motorbikeDecayMultiplier = defaultVehicleData.motorbikeDecayMultiplier;
                fixes.Add("VehicleData.motorbikeDecayMultiplier was missing and has been set to defaults.");
            }

            if (carDecayMultiplier == null)
            {
                carDecayMultiplier = defaultVehicleData.carDecayMultiplier;
                fixes.Add("VehicleData.carDecayMultiplier was missing and has been set to defaults.");
            }

            if (canDetachAttachedCarWheels == null)
            {
                canDetachAttachedCarWheels = defaultVehicleData.canDetachAttachedCarWheels;
                fixes.Add("VehicleData.canDetachAttachedCarWheels was missing and has been set to defaults.");
            }

            if (canDamageAttachedCarWheels == null)
            {
                canDamageAttachedCarWheels = defaultVehicleData.canDamageAttachedCarWheels;
                fixes.Add("VehicleData.canDamageAttachedCarWheels was missing and has been set to defaults.");
            }

            if (canDetachAttachedBikeWheels == null)
            {
                canDetachAttachedBikeWheels = defaultVehicleData.canDetachAttachedBikeWheels;
                fixes.Add("VehicleData.canDetachAttachedBikeWheels was missing and has been set to defaults.");
            }

            if (canDamageAttachedBikeWheels == null)
            {
                canDamageAttachedBikeWheels = defaultVehicleData.canDamageAttachedBikeWheels;
                fixes.Add("VehicleData.canDamageAttachedBikeWheels was missing and has been set to defaults.");
            }

            return fixes;
        }
    }

    public class ITEM_ExternalLockData : IDeepCloneable<ITEM_ExternalLockData>, IEquatable<ITEM_ExternalLockData>
    {
        public int? protectionCountStageOne { get; set; }
        public int? protectionCountStageTwo { get; set; }
        public decimal? protectionTime { get; set; }
        public decimal? protectionResetTime { get; set; }

        public static ITEM_ExternalLockData createDefaultData()
        {
            return new ITEM_ExternalLockData()
            {
                protectionCountStageOne = 3,
                protectionCountStageTwo = 1,
                protectionTime = 30.0m,
                protectionResetTime = 3600.0m
            };
        }

        public ITEM_ExternalLockData Clone()
        {
            return new ITEM_ExternalLockData
            {
                protectionCountStageOne = protectionCountStageOne,
                protectionCountStageTwo = protectionCountStageTwo,
                protectionTime = protectionTime,
                protectionResetTime = protectionResetTime
            };
        }
        public bool Equals(ITEM_ExternalLockData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            if (protectionCountStageOne != other.protectionCountStageOne ||
                protectionCountStageTwo != other.protectionCountStageTwo ||
                protectionTime != other.protectionTime ||
                protectionResetTime != other.protectionResetTime)
                return false;

            return true;
        }
        public override bool Equals(object? obj) => Equals(obj as ITEM_ExternalLockData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_ExternalLockData defaultExternalLockData = createDefaultData();

            if (protectionCountStageOne == null)
            {
                protectionCountStageOne = defaultExternalLockData.protectionCountStageOne;
                fixes.Add("ExternalLockData.protectionCountStageOne was missing and has been set to defaults.");
            }

            if (protectionCountStageTwo == null)
            {
                protectionCountStageTwo = defaultExternalLockData.protectionCountStageTwo;
                fixes.Add("ExternalLockData.protectionCountStageTwo was missing and has been set to defaults.");
            }

            if (protectionTime == null)
            {
                protectionTime = defaultExternalLockData.protectionTime;
                fixes.Add("ExternalLockData.protectionTime was missing and has been set to defaults.");
            }

            if (protectionResetTime == null)
            {
                protectionResetTime = defaultExternalLockData.protectionResetTime;
                fixes.Add("ExternalLockData.protectionResetTime was missing and has been set to defaults.");
            }

            return fixes;
        }
    }
 
    public class ITEM_SandstormData : IDeepCloneable<ITEM_SandstormData>, IEquatable<ITEM_SandstormData>
    {
        public decimal? sandstormFrequency { get; set; }

        public static ITEM_SandstormData createDefaultData()
        {
            return new ITEM_SandstormData()
            {
                sandstormFrequency = 0
            };
        }
        public ITEM_SandstormData Clone()
        {
            return new ITEM_SandstormData
            {
                sandstormFrequency = sandstormFrequency
            };
        }
        public bool Equals(ITEM_SandstormData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            if (sandstormFrequency != other.sandstormFrequency)
                return false;

            return true;
        }
        public override bool Equals(object? obj) => Equals(obj as ITEM_SandstormData);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            ITEM_SandstormData defaultSandstormData = createDefaultData();

            if (sandstormFrequency == null || sandstormFrequency < 0)
            {
                fixes.Add($"SandstormData.sandstormFrequency had invalid value {sandstormFrequency} and was reset to {defaultSandstormData.sandstormFrequency}.");
                sandstormFrequency = defaultSandstormData.sandstormFrequency;
            }

            return fixes;
        }
    }
}

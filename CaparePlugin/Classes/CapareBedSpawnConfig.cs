using Day2eEditor;
using System.ComponentModel;

namespace CaparePlugin
{
    /// <summary>
    /// $profile:Capare/BedSpawn/CapareBedSpawn.json
    /// Capare_Bedspawn - CapareBedSpawnConfig.c
    /// Settings only: claimed beds are stored on the sleeping bags themselves, not in this file.
    /// </summary>
    public class CapareBedSpawnConfig : CapareConfigBase<CapareBedSpawnData>
    {
        public CapareBedSpawnConfig(string path) : base(path)
        {
        }
        protected override CapareBedSpawnData CreateDefaultData()
        {
            return CapareBedSpawnData.CreateDefault();
        }
        protected override IEnumerable<string> ValidateData()
        {
            return Data.FixMissingOrInvalidFields();
        }
    }

    public class CapareBedSpawnData : IEquatable<CapareBedSpawnData>, IDeepCloneable<CapareBedSpawnData>
    {
        public bool CanDestroyOtherBeds { get; set; }
        public int DestroyTimeSeconds { get; set; }
        // Expansion only: also list territory flags in the spawn menu
        public bool UseExpansionFlagRespawn { get; set; }
        public int NumberOfBedspawnAllowed { get; set; }
        // Non-Expansion with the menu off: pick a random bed instead of the newest one
        public bool UseRandomBedWhenMultiple { get; set; }
        // Lifts the player a little so they don't spawn inside the bag
        public float SpawnHeightOffset { get; set; }
        public BindingList<string> DestroyBedTools { get; set; }
        // Lifetime of a deployed bag in seconds. 0 = the lifetime from types.xml
        public int BedLifetimeSeconds { get; set; }
        public bool RefreshLifetimeOnUse { get; set; }
        // Own spawn select menu, only used when Expansion spawn selection is not active
        public bool EnableSpawnSelectMenu { get; set; }
        public int SpawnSelectTimeoutSeconds { get; set; }
        public int BedRespawnCooldownSeconds { get; set; }
        public bool HideCharacterWhileSelecting { get; set; }
        // Where the character is hidden while the menu is open. 0 0 0 = a corner of the map
        public Vec3 SpawnSelectHoldPosition { get; set; }

        public CapareBedSpawnData()
        {
            DestroyBedTools = new BindingList<string>();
            SpawnSelectHoldPosition = new Vec3(0f, 0f, 0f);
        }

        // Same values as the CapareBedSpawnConfig constructor in the mod
        public static CapareBedSpawnData CreateDefault()
        {
            return new CapareBedSpawnData()
            {
                CanDestroyOtherBeds = true,
                DestroyTimeSeconds = 60,
                UseExpansionFlagRespawn = false,
                NumberOfBedspawnAllowed = 3,
                UseRandomBedWhenMultiple = false,
                SpawnHeightOffset = 0.2f,
                DestroyBedTools = new BindingList<string>() { "Hatchet", "WoodAxe", "FireFighterAxe", "Pickaxe", "Crowbar" },
                BedLifetimeSeconds = 0,
                RefreshLifetimeOnUse = true,
                EnableSpawnSelectMenu = true,
                SpawnSelectTimeoutSeconds = 60,
                BedRespawnCooldownSeconds = 600,
                HideCharacterWhileSelecting = true,
                SpawnSelectHoldPosition = new Vec3(0f, 0f, 0f)
            };
        }

        // The same limits CapareBedSpawnConfig.Load() applies in the mod
        public List<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            if (DestroyBedTools == null)
            {
                DestroyBedTools = new BindingList<string>();
                fixes.Add("Initialized DestroyBedTools");
            }
            if (SpawnSelectHoldPosition == null)
            {
                SpawnSelectHoldPosition = new Vec3(0f, 0f, 0f);
                fixes.Add("Initialized SpawnSelectHoldPosition");
            }
            if (NumberOfBedspawnAllowed < 1)
            {
                NumberOfBedspawnAllowed = 1;
                fixes.Add("NumberOfBedspawnAllowed was below 1 and has been set to 1");
            }
            if (DestroyTimeSeconds < 1)
            {
                DestroyTimeSeconds = 1;
                fixes.Add("DestroyTimeSeconds was below 1 and has been set to 1");
            }
            if (SpawnSelectTimeoutSeconds < 10)
            {
                SpawnSelectTimeoutSeconds = 10;
                fixes.Add("SpawnSelectTimeoutSeconds was below 10 and has been set to 10");
            }
            if (BedRespawnCooldownSeconds < 0)
            {
                BedRespawnCooldownSeconds = 0;
                fixes.Add("BedRespawnCooldownSeconds was below 0 and has been set to 0");
            }
            if (BedLifetimeSeconds < 0)
            {
                BedLifetimeSeconds = 0;
                fixes.Add("BedLifetimeSeconds was below 0 and has been set to 0");
            }
            return fixes;
        }

        public bool Equals(CapareBedSpawnData? other) => CapareJson.AreEqual(this, other);
        public override bool Equals(object? obj) => Equals(obj as CapareBedSpawnData);
        public override int GetHashCode() => base.GetHashCode();
        public CapareBedSpawnData Clone() => CapareJson.Clone(this);
    }
}

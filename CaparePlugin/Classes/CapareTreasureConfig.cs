using Day2eEditor;
using System.ComponentModel;

namespace CaparePlugin
{
    /// <summary>
    /// $profile:Capare/Treasure/CapareTreasure.json
    /// Capare_Treasure - Capare_Treasure_Config.c / Capare_Treasure_Stash.c / Capare_Treasure_Stash_Position.c
    /// </summary>
    public class CapareTreasureConfig : CapareConfigBase<CapareTreasureData>
    {
        public CapareTreasureConfig(string path) : base(path)
        {
        }
        protected override CapareTreasureData CreateDefaultData()
        {
            return CapareTreasureData.CreateDefault();
        }
        protected override IEnumerable<string> ValidateData()
        {
            return Data.FixMissingOrInvalidFields();
        }
    }

    public class CapareTreasureData : IEquatable<CapareTreasureData>, IDeepCloneable<CapareTreasureData>
    {
        public BindingList<CapareTreasureStash> m_Capare_Treasure_Stashs { get; set; }

        public CapareTreasureData()
        {
        }

        // Same stashes Capare_Treasure_Config.DefaultConfig() writes in the mod
        public static CapareTreasureData CreateDefault()
        {
            var data = new CapareTreasureData() { m_Capare_Treasure_Stashs = new BindingList<CapareTreasureStash>() };
            data.m_Capare_Treasure_Stashs.Add(new CapareTreasureStash("Capare_Treasure_Photo_001", "Im a buried Treasure Come and find me.....", true));
            data.m_Capare_Treasure_Stashs.Add(new CapareTreasureStash("Capare_Treasure_Photo_002", "Im a different buried Treasure Come and find me.....", true));
            data.m_Capare_Treasure_Stashs.Add(new CapareTreasureStash("Capare_Treasure_Photo_003", "Im Not a buried Treasure, Come and find me.....", false));
            data.m_Capare_Treasure_Stashs.Add(new CapareTreasureStash("Capare_Treasure_Photo_004", "Im also Not a buried Treasure, Come and find me.....", false));
            return data;
        }

        // The same repairs Capare_Treasure_Config.Validate() makes in the mod
        public List<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            if (m_Capare_Treasure_Stashs == null)
            {
                m_Capare_Treasure_Stashs = new BindingList<CapareTreasureStash>();
                fixes.Add("Initialized m_Capare_Treasure_Stashs");
            }
            for (int i = m_Capare_Treasure_Stashs.Count - 1; i >= 0; i--)
            {
                if (m_Capare_Treasure_Stashs[i] == null)
                {
                    m_Capare_Treasure_Stashs.RemoveAt(i);
                    fixes.Add($"Removed empty stash {i}");
                }
            }
            foreach (CapareTreasureStash stash in m_Capare_Treasure_Stashs)
            {
                if (stash.StashPosition == null)
                {
                    stash.StashPosition = new CapareTreasureStashPosition();
                    fixes.Add($"Initialized StashPosition for {stash.StashName}");
                }
                stash.StashPosition.Position ??= new Vec3(0f, 0f, 0f);
                stash.StashPosition.Rotation ??= new Vec3(0f, 0f, 0f);
                if (stash.RewardTables == null)
                {
                    stash.RewardTables = new BindingList<string>();
                    fixes.Add($"Initialized RewardTables for {stash.StashName}");
                }
                if (stash.TriggerRadius <= 0)
                {
                    stash.TriggerRadius = 50;
                    fixes.Add($"TriggerRadius for {stash.StashName} was 0 or less and has been set to 50");
                }
            }
            return fixes;
        }

        public bool Equals(CapareTreasureData other) => CapareJson.AreEqual(this, other);
        public override bool Equals(object? obj) => Equals(obj as CapareTreasureData);
        public override int GetHashCode() => base.GetHashCode();
        public CapareTreasureData Clone() => CapareJson.Clone(this);
    }
    public class CapareTreasureStash
    {
        // Must be the class name of the photo / document that gives the clue
        public string StashName { get; set; }
        public CapareTreasureStashPosition StashPosition { get; set; }
        public float TriggerRadius { get; set; }
        // Shown after the photo / document has been read
        public string Description { get; set; }
        // Must be a Capare_Tresure_Container_Base, e.g. Capare_Treasure_Seachest
        public string ContainerType { get; set; }
        public bool IsUnderground { get; set; }
        // Reward tables from the Capare Loot Framework
        public BindingList<string> RewardTables { get; set; }

        public CapareTreasureStash() { }
        public CapareTreasureStash(string stashName, string description, bool isUnderground)
        {
            StashName = stashName;
            StashPosition = new CapareTreasureStashPosition();
            TriggerRadius = 50;
            Description = description;
            ContainerType = "Capare_Treasure_Seachest";
            IsUnderground = isUnderground;
            RewardTables = new BindingList<string>() { "Reward_Table_1", "Reward_Table_2" };
        }
        public override string ToString() => StashName;
    }
    public class CapareTreasureStashPosition
    {
        public Vec3 Position { get; set; } = new Vec3(0f, 0f, 0f);
        // Only needed when the stash is not underground
        public Vec3 Rotation { get; set; } = new Vec3(0f, 0f, 0f);
    }
}

using Day2eEditor;
using System.ComponentModel;

namespace CaparePlugin
{
    /// <summary>
    /// $profile:Capare/DeadSignal/DeadSignal.json
    /// Capare_Scripts - Capare_DeadSignalConfig.c (only the values the mod writes to the file; the rest is tuned in code)
    /// </summary>
    public class CapareDeadSignalConfig : CapareConfigBase<CapareDeadSignalData>
    {
        public CapareDeadSignalConfig(string path) : base(path)
        {
        }
        protected override CapareDeadSignalData CreateDefaultData()
        {
            return CapareDeadSignalData.CreateDefault();
        }
        protected override IEnumerable<string> ValidateData()
        {
            return Data.FixMissingOrInvalidFields();
        }
    }

    public class CapareDeadSignalData : IEquatable<CapareDeadSignalData>, IDeepCloneable<CapareDeadSignalData>
    {
        // Capare_DeadSignalConfig.CURRENT_VERSION this editor was written against.
        // The editor never changes ConfigVersion itself: an older file is upgraded by the mod on the next start.
        public const int KnownVersion = 23;

        public int ConfigVersion { get; set; }
        public bool DebugLogging { get; set; }
        public bool RunEventManager { get; set; }
        public float EventWeight { get; set; }
        public float EventCooldownSeconds { get; set; }
        // The event won't start from the pool unless a full run fits before the restart. 0 = no check
        public float RestartIntervalHours { get; set; }
        // Real-world hours from the end of one pool event to the start of the next. 0 = no limit
        public float MinRealHoursBetweenEvents { get; set; }
        // Minutes after a quest container is unlocked before it locks and restocks. 0 = only at restart
        public float QuestContainerRefillMinutes { get; set; }
        public bool BroadcastEnabled { get; set; }
        public bool BlowoutEnabled { get; set; }
        public float InitPhaseSeconds { get; set; }
        public float MidPhaseSeconds { get; set; }
        // Steam64 IDs allowed to use the "/ds" chat commands
        public BindingList<string> AdminSteamIDs { get; set; }
        public CapareDeadSignalQuestItems QuestItems { get; set; }
        public CapareDeadSignalBlowout Blowout { get; set; }

        public CapareDeadSignalData()
        {
        }

        // Same values Capare_DeadSignalConfig.SetDefaults() writes in the mod
        public static CapareDeadSignalData CreateDefault()
        {
            return new CapareDeadSignalData()
            {
                ConfigVersion = KnownVersion,
                DebugLogging = true,
                RunEventManager = true,
                EventWeight = 1.0f,
                EventCooldownSeconds = 14400,
                RestartIntervalHours = 4,
                MinRealHoursBetweenEvents = 24,
                QuestContainerRefillMinutes = 30,
                BroadcastEnabled = true,
                BlowoutEnabled = true,
                InitPhaseSeconds = 180,
                MidPhaseSeconds = 1500,
                AdminSteamIDs = new BindingList<string>() { "76561198019833908" },
                QuestItems = CapareDeadSignalQuestItems.CreateDefault(),
                Blowout = new CapareDeadSignalBlowout()
            };
        }

        public List<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            if (AdminSteamIDs == null)
            {
                AdminSteamIDs = new BindingList<string>();
                fixes.Add("Initialized AdminSteamIDs");
            }
            if (QuestItems == null)
            {
                QuestItems = CapareDeadSignalQuestItems.CreateDefault();
                fixes.Add("QuestItems was missing and has been set to the mod's default lists");
            }
            else
            {
                // A missing list gets the mod's default items. The mod only fills them in when it upgrades an older file,
                // so a list left empty here would stay empty and that quest container would never be stocked.
                CapareDeadSignalQuestItems defaults = CapareDeadSignalQuestItems.CreateDefault();
                foreach (var (name, _) in QuestItems.GetLists())
                {
                    if (QuestItems.GetList(name) == null)
                    {
                        QuestItems.SetList(name, defaults.GetList(name));
                        fixes.Add($"QuestItems.{name} was missing and has been set to the mod's default items");
                    }
                }
            }
            if (Blowout == null)
            {
                Blowout = new CapareDeadSignalBlowout();
                fixes.Add("Blowout was missing and has been set to defaults");
            }
            if (ConfigVersion > KnownVersion)
                Console.WriteLine($"[Capare] DeadSignal.json is config version {ConfigVersion}, newer than this editor knows ({KnownVersion}). Settings added since then are not shown and would be dropped on save.");
            return fixes;
        }

        public bool Equals(CapareDeadSignalData? other) => CapareJson.AreEqual(this, other);
        public override bool Equals(object? obj) => Equals(obj as CapareDeadSignalData);
        public override int GetHashCode() => base.GetHashCode();
        public CapareDeadSignalData Clone() => CapareJson.Clone(this);
    }

    /// <summary>
    /// What is put in each quest container every server start / event (class names)
    /// </summary>
    public class CapareDeadSignalQuestItems
    {
        public BindingList<string> Stage1BunkerDesk { get; set; }
        public BindingList<string> Stage2CacheTwelve { get; set; }
        public BindingList<string> Stage3BarracksLocker { get; set; }
        public BindingList<string> Stage4RelayArchive { get; set; }
        public BindingList<string> Stage7StoreCabinet { get; set; }
        public BindingList<string> Stage7SecuredDesk { get; set; }
        public BindingList<string> Stage10CodebookDesk { get; set; }
        public BindingList<string> Stage8VargaBriefcase { get; set; }
        public BindingList<string> OriginLostScoutBackpack { get; set; }
        public BindingList<string> OriginStash { get; set; }

        // Field name and the title shown in the tree, in file order
        public static readonly (string Name, string Title)[] Lists =
        {
            ("Stage1BunkerDesk", "Stage 1 - CSN Bunker Desk"),
            ("Stage2CacheTwelve", "Stage 2 - Cache Twelve Cabinet"),
            ("Stage3BarracksLocker", "Stage 3 - Barracks Locker"),
            ("Stage4RelayArchive", "Stage 4 - Relay Archive Cabinet"),
            ("Stage7StoreCabinet", "Stage 7 - Summit Store Cabinet"),
            ("Stage7SecuredDesk", "Stage 7 - Summit Secured Desk"),
            ("Stage10CodebookDesk", "Stage 10 - x18 Lab Codebook Desk"),
            ("Stage8VargaBriefcase", "Stage 8 - Varga's Briefcase"),
            ("OriginLostScoutBackpack", "Origin Site - Lost Scout Backpack"),
            ("OriginStash", "Origin Site - Seal Pit Stash"),
        };

        public IEnumerable<(string Name, string Title)> GetLists() => Lists;
        public BindingList<string> GetList(string name) => (BindingList<string>)typeof(CapareDeadSignalQuestItems).GetProperty(name)!.GetValue(this)!;
        public void SetList(string name, BindingList<string> list) => typeof(CapareDeadSignalQuestItems).GetProperty(name)!.SetValue(this, list);

        // Same lists Capare_DeadSignalQuestItemsConfig.SetDefaultLists() fills in the mod
        public static CapareDeadSignalQuestItems CreateDefault()
        {
            return new CapareDeadSignalQuestItems()
            {
                Stage1BunkerDesk = new() { "Capare_Doc_Journal1", "Capare_QuestKey_CacheTwelve" },
                Stage2CacheTwelve = new() { "Capare_Doc_Journal2", "Capare_KeyCard_SecurityBadge_L1" },
                Stage3BarracksLocker = new() { "Capare_Doc_Journal3", "Capare_KeyCard_RelayControl", "Capare_SignalRecordingTape" },
                Stage4RelayArchive = new() { "Capare_Doc_Journal4", "Capare_RebreatherBlueprint", "Capare_QuestKey_Briefcase" },
                Stage7StoreCabinet = new() { "Capare_QuestKey_SummitDesk" },
                Stage7SecuredDesk = new() { "Capare_Doc_Journal5", "Capare_Doc_ContainmentReport", "Capare_Doc_AttenuatorBlueprint" },
                Stage10CodebookDesk = new() { "Capare_Doc_OperatorCodebook" },
                Stage8VargaBriefcase = new() { "Capare_SignalTerminal_Keycard", "Capare_Doc_Journal6", "Capare_Doc_VargaFinalNote", "Capare_Doc_Photograph", "Capare_Doc_StabilityOpsMap" },
                OriginLostScoutBackpack = new() { "Roadflare", "Roadflare", "Chemlight_White" },
                OriginStash = new() { "NVGoggles", "Battery9V", "Battery9V", "PersonalRadio", "Chemlight_Red", "Chemlight_Red" }
            };
        }
    }

    /// <summary>
    /// The blowout at the end of the event (the timeline itself is tuned in code)
    /// </summary>
    public class CapareDeadSignalBlowout
    {
        public float BlackoutSeconds { get; set; } = 300;
        public float ReducedBlackoutSeconds { get; set; } = 150;
        public float GroundZeroRadius { get; set; } = 10000;
        public float ShockwaveRadius { get; set; } = 12000;
    }
}

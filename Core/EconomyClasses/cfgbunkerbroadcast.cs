using System.ComponentModel;

namespace Day2eEditor
{
    /// <summary>
    /// cfgbunkerbroadcast.json (added with the Nasdara DLC). Only used when cfggameplay WorldsData.bunkerBroadcastEnabled is on.
    /// The file is optional: when it is missing the game falls back to dz/worlds/&lt;world&gt;/ce/cfgbunkerbroadcast.json,
    /// so the editor never creates it on its own. Ranges below mirror CfgBunkerBroadcastJsonData.c; a value out of range
    /// makes the game reject the whole file and the broadcast feature stays off.
    /// </summary>
    public class cfgbunkerbroadcastConfig : SingleFileConfigLoaderBase<cfgbunkerbroadcast>
    {
        public cfgbunkerbroadcastConfig(string path) : base(path)
        {
        }

        protected override cfgbunkerbroadcast CreateDefaultData()
        {
            return cfgbunkerbroadcast.CreateDefault();
        }

        public override void Load()
        {
            HasErrors = false;
            _errors.Clear();

            try
            {
                Data = AppServices.GetRequired<FileService>().LoadOrCreateJson<cfgbunkerbroadcast>(
                    _path,
                    createNew: CreateDefaultData,
                    onError: HandleLoadError,
                    configName: "cfgbunkerbroadcast",
                    useBoolConvertor: false,
                    useVecConvertor: true
                );

                var issues = ValidateData();
                if (issues?.Any() == true)
                {
                    Console.WriteLine("Validation issues in " + FileName + ":");
                    foreach (var msg in issues)
                        Console.WriteLine("- " + msg);

                    MarkDirty();
                }

                OnAfterLoad(Data);
                ClonedData = CloneData(Data);
            }
            catch (Exception ex)
            {
                HandleLoadError(ex);
            }
        }

        public override IEnumerable<string> Save()
        {
            if (Data is null)
                return Array.Empty<string>();

            if (!AreEqual(Data, ClonedData) || IsDirty == true)
            {
                ClearDirty();
                AppServices.GetRequired<FileService>().SaveJson(_path, Data, false, true);
                ClonedData = CloneData(Data);
                return new[] { _path };
            }

            return Array.Empty<string>();
        }

        protected override IEnumerable<string> ValidateData()
        {
            return Data?.FixMissingOrInvalidFields() ?? Enumerable.Empty<string>();
        }
    }

    public class cfgbunkerbroadcast : IEquatable<cfgbunkerbroadcast>, IDeepCloneable<cfgbunkerbroadcast>
    {
        // Property order matches the vanilla file so a saved file stays easy to compare
        public BunkerBroadcastSettings bunkerSettings { get; set; }
        public BunkerBroadcastSchedulerSettings schedulerSettings { get; set; }
        public BunkerBroadcastPlaybackSettings playbackSettings { get; set; }
        public BindingList<BunkerBroadcastProxy> proxies { get; set; }

        public static cfgbunkerbroadcast CreateDefault()
        {
            return new cfgbunkerbroadcast
            {
                bunkerSettings = BunkerBroadcastSettings.CreateDefault(),
                schedulerSettings = BunkerBroadcastSchedulerSettings.CreateDefault(),
                playbackSettings = BunkerBroadcastPlaybackSettings.CreateDefault(),
                proxies = new BindingList<BunkerBroadcastProxy>()
            };
        }

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();

            if (bunkerSettings == null)
            {
                bunkerSettings = BunkerBroadcastSettings.CreateDefault();
                fixes.Add("bunkerSettings was missing and has been set to defaults.");
            }
            else
                fixes.AddRange(bunkerSettings.FixMissingOrInvalidFields());

            if (schedulerSettings == null)
            {
                schedulerSettings = BunkerBroadcastSchedulerSettings.CreateDefault();
                fixes.Add("schedulerSettings was missing and has been set to defaults.");
            }
            else
                fixes.AddRange(schedulerSettings.FixMissingOrInvalidFields());

            if (playbackSettings == null)
            {
                playbackSettings = BunkerBroadcastPlaybackSettings.CreateDefault();
                fixes.Add("playbackSettings was missing and has been set to defaults.");
            }
            else
                fixes.AddRange(playbackSettings.FixMissingOrInvalidFields());

            if (proxies == null)
            {
                proxies = new BindingList<BunkerBroadcastProxy>();
                fixes.Add("proxies was missing and has been set to an empty list.");
            }

            for (int i = proxies.Count - 1; i >= 0; i--)
            {
                if (proxies[i] == null)
                {
                    proxies.RemoveAt(i);
                    fixes.Add($"proxies[{i}] was empty and has been removed.");
                }
                else if (proxies[i].position == null)
                {
                    proxies[i].position = new Vec3(0f, 0f, 0f);
                    fixes.Add($"proxies[{i}].position was missing and has been set to [0, 0, 0].");
                }
            }

            return fixes;
        }

        public bool Equals(cfgbunkerbroadcast? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return Equals(bunkerSettings, other.bunkerSettings) &&
                   Equals(schedulerSettings, other.schedulerSettings) &&
                   Equals(playbackSettings, other.playbackSettings) &&
                   (proxies ?? new()).SequenceEqual(other.proxies ?? new());
        }

        public override bool Equals(object? obj) => Equals(obj as cfgbunkerbroadcast);

        public cfgbunkerbroadcast Clone()
        {
            return new cfgbunkerbroadcast
            {
                bunkerSettings = bunkerSettings?.Clone(),
                schedulerSettings = schedulerSettings?.Clone(),
                playbackSettings = playbackSettings?.Clone(),
                proxies = new BindingList<BunkerBroadcastProxy>(proxies?.Select(x => x.Clone()).ToList() ?? new List<BunkerBroadcastProxy>())
            };
        }
    }

    public enum BunkerBroadcastLockCodeMode
    {
        [Description("Digits only (0-9)")]
        NUMERIC = 0,
        [Description("Digits and lowercase letters (0-9, a-z)")]
        ALPHANUMERIC = 1
    }

    public class BunkerBroadcastSettings : IEquatable<BunkerBroadcastSettings>, IDeepCloneable<BunkerBroadcastSettings>
    {
        public const int MIN_ACTIVE = 1, MAX_ACTIVE = 30;
        public const int MIN_LOCKCODE_LENGTH = 3, MAX_LOCKCODE_LENGTH = 6;

        public int? numberOfActive { get; set; }
        public int? lockCodeLength { get; set; }
        public int? lockCodeMode { get; set; }

        // Game script defaults
        public static BunkerBroadcastSettings CreateDefault() => new() { numberOfActive = 2, lockCodeLength = 4, lockCodeMode = 0 };

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            var d = CreateDefault();
            numberOfActive = BunkerBroadcastValidation.FixInt(numberOfActive, d.numberOfActive!.Value, MIN_ACTIVE, MAX_ACTIVE, "bunkerSettings.numberOfActive", fixes);
            lockCodeLength = BunkerBroadcastValidation.FixInt(lockCodeLength, d.lockCodeLength!.Value, MIN_LOCKCODE_LENGTH, MAX_LOCKCODE_LENGTH, "bunkerSettings.lockCodeLength", fixes);
            lockCodeMode = BunkerBroadcastValidation.FixInt(lockCodeMode, d.lockCodeMode!.Value, 0, 1, "bunkerSettings.lockCodeMode", fixes);
            return fixes;
        }

        public bool Equals(BunkerBroadcastSettings? other)
        {
            if (other is null) return false;
            return numberOfActive == other.numberOfActive &&
                   lockCodeLength == other.lockCodeLength &&
                   lockCodeMode == other.lockCodeMode;
        }

        public override bool Equals(object? obj) => Equals(obj as BunkerBroadcastSettings);

        public BunkerBroadcastSettings Clone() => new()
        {
            numberOfActive = numberOfActive,
            lockCodeLength = lockCodeLength,
            lockCodeMode = lockCodeMode
        };
    }

    public class BunkerBroadcastSchedulerSettings : IEquatable<BunkerBroadcastSchedulerSettings>, IDeepCloneable<BunkerBroadcastSchedulerSettings>
    {
        public const int BATCH_LIFETIME_MIN = 1, BATCH_LIFETIME_MAX = 1000;   // minutes
        public const int REPORT_INTERVAL_MIN = 1, REPORT_INTERVAL_MAX = 120;  // minutes

        public int? batchLifetimeLength { get; set; }
        public int? reportInterval { get; set; }
        public BindingList<BunkerBroadcastPeriod> periods { get; set; }

        // Game script defaults
        public static BunkerBroadcastSchedulerSettings CreateDefault() => new()
        {
            batchLifetimeLength = 1,
            reportInterval = 1,
            periods = new BindingList<BunkerBroadcastPeriod>()
        };

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            var d = CreateDefault();
            batchLifetimeLength = BunkerBroadcastValidation.FixInt(batchLifetimeLength, d.batchLifetimeLength!.Value, BATCH_LIFETIME_MIN, BATCH_LIFETIME_MAX, "schedulerSettings.batchLifetimeLength", fixes);
            reportInterval = BunkerBroadcastValidation.FixInt(reportInterval, d.reportInterval!.Value, REPORT_INTERVAL_MIN, REPORT_INTERVAL_MAX, "schedulerSettings.reportInterval", fixes);

            if (periods == null)
            {
                periods = new BindingList<BunkerBroadcastPeriod>();
                fixes.Add("schedulerSettings.periods was missing and has been set to an empty list.");
            }

            for (int i = periods.Count - 1; i >= 0; i--)
            {
                if (periods[i] == null)
                {
                    periods.RemoveAt(i);
                    fixes.Add($"schedulerSettings.periods[{i}] was empty and has been removed.");
                    continue;
                }
                fixes.AddRange(periods[i].FixMissingOrInvalidFields($"schedulerSettings.periods[{i}]"));
            }

            return fixes;
        }

        public bool Equals(BunkerBroadcastSchedulerSettings? other)
        {
            if (other is null) return false;
            return batchLifetimeLength == other.batchLifetimeLength &&
                   reportInterval == other.reportInterval &&
                   (periods ?? new()).SequenceEqual(other.periods ?? new());
        }

        public override bool Equals(object? obj) => Equals(obj as BunkerBroadcastSchedulerSettings);

        public BunkerBroadcastSchedulerSettings Clone() => new()
        {
            batchLifetimeLength = batchLifetimeLength,
            reportInterval = reportInterval,
            periods = new BindingList<BunkerBroadcastPeriod>(periods?.Select(x => x.Clone()).ToList() ?? new List<BunkerBroadcastPeriod>())
        };
    }

    /// <summary>A time window (24h "HHMM" strings) in which bunker broadcasts run. A window may cross midnight, e.g. 1745 to 0600.</summary>
    public class BunkerBroadcastPeriod : IEquatable<BunkerBroadcastPeriod>, IDeepCloneable<BunkerBroadcastPeriod>
    {
        public string? startTime { get; set; }
        public string? endTime { get; set; }

        public static BunkerBroadcastPeriod CreateDefault() => new() { startTime = "0000", endTime = "2359" };

        public static bool IsValidTime(string? time)
        {
            if (time == null || time.Length != 4 || !time.All(char.IsDigit))
                return false;
            int hhmm = int.Parse(time);
            return hhmm / 100 <= 23 && hhmm % 100 <= 59;
        }

        public static string ToTime(int hour, int minute) => $"{hour:00}{minute:00}";

        internal IEnumerable<string> FixMissingOrInvalidFields(string path)
        {
            var fixes = new List<string>();
            var d = CreateDefault();
            if (!IsValidTime(startTime))
            {
                fixes.Add($"{path}.startTime '{startTime}' is not a valid HHMM time and has been set to {d.startTime}.");
                startTime = d.startTime;
            }
            if (!IsValidTime(endTime))
            {
                fixes.Add($"{path}.endTime '{endTime}' is not a valid HHMM time and has been set to {d.endTime}.");
                endTime = d.endTime;
            }
            return fixes;
        }

        public override string ToString()
        {
            static string Fmt(string? t) => IsValidTime(t) ? $"{t![..2]}:{t[2..]}" : t ?? "?";
            return $"{Fmt(startTime)} - {Fmt(endTime)}";
        }

        public bool Equals(BunkerBroadcastPeriod? other)
        {
            if (other is null) return false;
            return startTime == other.startTime && endTime == other.endTime;
        }

        public override bool Equals(object? obj) => Equals(obj as BunkerBroadcastPeriod);

        public BunkerBroadcastPeriod Clone() => new() { startTime = startTime, endTime = endTime };
    }

    public class BunkerBroadcastPlaybackSettings : IEquatable<BunkerBroadcastPlaybackSettings>, IDeepCloneable<BunkerBroadcastPlaybackSettings>
    {
        public const decimal DURATION_MIN = 0.1m, DURATION_MAX = 5.0m;        // seconds
        public const decimal PAUSE_MIN = 0.5m, PAUSE_MAX = 10.0m;             // seconds
        public const int BUNKER_REPETITIONS_MIN = 0, BUNKER_REPETITIONS_MAX = 3;
        public const int MESSAGE_REPETITIONS_MIN = 0, MESSAGE_REPETITIONS_MAX = 5;

        public decimal? dotDuration { get; set; }
        public decimal? dashDuration { get; set; }
        public decimal? symbolGapDuration { get; set; }
        public decimal? wordGapDuration { get; set; }
        public decimal? pauseBetweenBunkers { get; set; }
        public int? messageRepetitions { get; set; }
        public int? bunkerRepetitions { get; set; }

        // Game script defaults
        public static BunkerBroadcastPlaybackSettings CreateDefault() => new()
        {
            dotDuration = 0.3m,
            dashDuration = 0.4m,
            symbolGapDuration = 0.1m,
            wordGapDuration = 0.3m,
            pauseBetweenBunkers = 2.0m,
            messageRepetitions = 0,
            bunkerRepetitions = 0
        };

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();
            var d = CreateDefault();
            dotDuration = BunkerBroadcastValidation.FixDecimal(dotDuration, d.dotDuration!.Value, DURATION_MIN, DURATION_MAX, "playbackSettings.dotDuration", fixes);
            dashDuration = BunkerBroadcastValidation.FixDecimal(dashDuration, d.dashDuration!.Value, DURATION_MIN, DURATION_MAX, "playbackSettings.dashDuration", fixes);
            symbolGapDuration = BunkerBroadcastValidation.FixDecimal(symbolGapDuration, d.symbolGapDuration!.Value, DURATION_MIN, DURATION_MAX, "playbackSettings.symbolGapDuration", fixes);
            wordGapDuration = BunkerBroadcastValidation.FixDecimal(wordGapDuration, d.wordGapDuration!.Value, DURATION_MIN, DURATION_MAX, "playbackSettings.wordGapDuration", fixes);
            pauseBetweenBunkers = BunkerBroadcastValidation.FixDecimal(pauseBetweenBunkers, d.pauseBetweenBunkers!.Value, PAUSE_MIN, PAUSE_MAX, "playbackSettings.pauseBetweenBunkers", fixes);
            messageRepetitions = BunkerBroadcastValidation.FixInt(messageRepetitions, d.messageRepetitions!.Value, MESSAGE_REPETITIONS_MIN, MESSAGE_REPETITIONS_MAX, "playbackSettings.messageRepetitions", fixes);
            bunkerRepetitions = BunkerBroadcastValidation.FixInt(bunkerRepetitions, d.bunkerRepetitions!.Value, BUNKER_REPETITIONS_MIN, BUNKER_REPETITIONS_MAX, "playbackSettings.bunkerRepetitions", fixes);
            return fixes;
        }

        public bool Equals(BunkerBroadcastPlaybackSettings? other)
        {
            if (other is null) return false;
            return dotDuration == other.dotDuration &&
                   dashDuration == other.dashDuration &&
                   symbolGapDuration == other.symbolGapDuration &&
                   wordGapDuration == other.wordGapDuration &&
                   pauseBetweenBunkers == other.pauseBetweenBunkers &&
                   messageRepetitions == other.messageRepetitions &&
                   bunkerRepetitions == other.bunkerRepetitions;
        }

        public override bool Equals(object? obj) => Equals(obj as BunkerBroadcastPlaybackSettings);

        public BunkerBroadcastPlaybackSettings Clone() => new()
        {
            dotDuration = dotDuration,
            dashDuration = dashDuration,
            symbolGapDuration = symbolGapDuration,
            wordGapDuration = wordGapDuration,
            pauseBetweenBunkers = pauseBetweenBunkers,
            messageRepetitions = messageRepetitions,
            bunkerRepetitions = bunkerRepetitions
        };
    }

    /// <summary>A possible bunker location. Each batch the game picks numberOfActive of these to broadcast.</summary>
    public class BunkerBroadcastProxy : IEquatable<BunkerBroadcastProxy>, IDeepCloneable<BunkerBroadcastProxy>
    {
        public Vec3 position { get; set; }

        public bool Equals(BunkerBroadcastProxy? other)
        {
            if (other is null) return false;
            return Equals(position, other.position);
        }

        public override bool Equals(object? obj) => Equals(obj as BunkerBroadcastProxy);

        public BunkerBroadcastProxy Clone() => new() { position = position?.Clone() };
    }

    internal static class BunkerBroadcastValidation
    {
        // Out-of-range values are clamped rather than reset, so a near-miss keeps the user's intent
        public static int FixInt(int? value, int fallback, int min, int max, string name, List<string> fixes)
        {
            if (value == null)
            {
                fixes.Add($"{name} was missing and has been set to {fallback}.");
                return fallback;
            }
            if (value < min || value > max)
            {
                int clamped = Math.Clamp(value.Value, min, max);
                fixes.Add($"{name} {value} is outside the game's range ({min}-{max}) and has been set to {clamped}.");
                return clamped;
            }
            return value.Value;
        }

        public static decimal FixDecimal(decimal? value, decimal fallback, decimal min, decimal max, string name, List<string> fixes)
        {
            if (value == null)
            {
                fixes.Add($"{name} was missing and has been set to {fallback}.");
                return fallback;
            }
            if (value < min || value > max)
            {
                decimal clamped = Math.Clamp(value.Value, min, max);
                fixes.Add($"{name} {value} is outside the game's range ({min}-{max}) and has been set to {clamped}.");
                return clamped;
            }
            return value.Value;
        }
    }
}

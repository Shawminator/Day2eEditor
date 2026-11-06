using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Day2eEditor
{
    public class SpawnGearPresetsConfig : MultiFileConfigLoaderBase<SpawnGearPresetFile>
    {
        public SpawnGearPresetsConfig(string basePath) : base(basePath)
        {
        }

        public void Load(string basePath, BindingList<string> presetPaths)
        {
            BasePath = basePath;
            ResetState();

            foreach (var relativePath in presetPaths ?? new BindingList<string>())
            {
                var fullPath = Path.Combine(BasePath, relativePath.Replace('/', Path.DirectorySeparatorChar));

                try
                {
                    var item = LoadItem(fullPath);

                    OnAfterItemLoad(item, fullPath);
                    _clonedItems[GetID(item)] = item.Clone();

                    var issues = ValidateItem(item);
                    if (issues?.Any() == true)
                    {
                        Console.WriteLine("Validation issues in " + item.FileName + ":");
                        foreach (var msg in issues)
                            Console.WriteLine("- " + msg);
                    }

                    MutableItems.Add(item);
                }
                catch (Exception ex)
                {
                    HasErrors = true;
                    HandleItemError(fullPath, ex);
                }
            }

            OnAfterLoadAll();
        }

        protected override SpawnGearPresetFile LoadItem(string filePath)
        {
            var data = AppServices.GetRequired<FileService>().LoadOrCreateJson<SpawnGearPresetData>(
                filePath,
                createNew: () => new SpawnGearPresetData(),
                configName: "SpawnGearPreset",
                useBoolConvertor: false
            );

            return new SpawnGearPresetFile(filePath)
            {
                Data = data,
                ModFolder = Path.GetRelativePath(BasePath, Path.GetDirectoryName(filePath) ?? BasePath)
            };
        }
        protected override void SaveItem(SpawnGearPresetFile item)
        {
            AppServices.GetRequired<FileService>().SaveJson(item.FilePath, item.Data);
            item.IsDirty = false;
        }

        protected override string GetItemFileName(SpawnGearPresetFile item) => item.FileName;
        protected override string GetItemFilePath(SpawnGearPresetFile SpawnGearPresetFile)
           => SpawnGearPresetFile.FilePath;
        protected override Guid GetID(SpawnGearPresetFile item) => item.Id;

        protected override bool ShouldDelete(SpawnGearPresetFile item) => item.ToDelete;

        protected override void DeleteItemFile(SpawnGearPresetFile item)
        {
            if (!string.IsNullOrWhiteSpace(item.FilePath) && File.Exists(item.FilePath))
            {
                File.Delete(item.FilePath);
                Helper.DeleteEmptyFoldersUpToBase(
                    Path.GetDirectoryName(item.FilePath),
                    AppServices.GetRequired<EconomyManager>().basePath);
            }
        }
        protected override IEnumerable<string> ValidateItem(SpawnGearPresetFile Data)
        {
            return Data.FixMissingOrInvalidFields();
        }
    }

    public class SpawnGearPresetFile : IDeepCloneable<SpawnGearPresetFile>, IEquatable<SpawnGearPresetFile>
    {
        private readonly string _path;

        public string FileName => Path.GetFileName(_path);
        public string FilePath => _path;

        public Guid Id { get; set; } = Guid.NewGuid();
        public bool IsDirty { get; set; }
        public bool ToDelete { get; set; }
        public string ModFolder { get; set; } = string.Empty;

        public SpawnGearPresetData Data { get; set; } = new();

        public SpawnGearPresetFile(string path)
        {
            _path = path;
        }

        public SpawnGearPresetFile Clone()
        {
            return new SpawnGearPresetFile(_path)
            {
                Id = Id,
                IsDirty = IsDirty,
                ToDelete = ToDelete,
                ModFolder = ModFolder,
                Data = Data.Clone()
            };
        }

        public bool Equals(SpawnGearPresetFile? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return
                Id == other.Id &&
                string.Equals(_path, other._path, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(ModFolder, other.ModFolder, StringComparison.OrdinalIgnoreCase) &&
                ToDelete == other.ToDelete &&
                Equals(Data, other.Data);
        }

        public override bool Equals(object? obj) => Equals(obj as SpawnGearPresetFile);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();

            if (Data == null)
            {
                fixes.Add("Data was null and was recreated.");
                Data = new SpawnGearPresetData();
            }

            ValidateData(Data, fixes);

            return fixes;
        }

        private static void ValidateData(
            SpawnGearPresetData data,
            List<string> fixes)
        {
            if (string.IsNullOrWhiteSpace(data.name))
            {
                fixes.Add("SpawnGearPresetData.name was null or empty.");
                data.name = "Give Me A Name";
            }

            if (data.spawnWeight < 0)
            {
                fixes.Add($"SpawnGearPresetData.spawnWeight was {data.spawnWeight} and reset to 1.");
                data.spawnWeight = 1;
            }

            data.characterTypes ??= new BindingList<string>();
            data.attachmentSlotItemSets ??= new BindingList<Attachmentslotitemset>();
            data.discreteUnsortedItemSets ??= new BindingList<Discreteunsorteditemset>();

            for (int i = data.characterTypes.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(data.characterTypes[i]))
                {
                    fixes.Add($"characterTypes[{i}] was null or empty and was removed.");
                    data.characterTypes.RemoveAt(i);
                }
            }

            for (int i = data.attachmentSlotItemSets.Count - 1; i >= 0; i--)
            {
                var item = data.attachmentSlotItemSets[i];

                if (item == null)
                {
                    fixes.Add($"attachmentSlotItemSets[{i}] was null and was removed.");
                    data.attachmentSlotItemSets.RemoveAt(i);
                    continue;
                }

                ValidateAttachmentSlotItemSet(item, fixes, $"attachmentSlotItemSets[{i}]");
            }

            for (int i = data.discreteUnsortedItemSets.Count - 1; i >= 0; i--)
            {
                var item = data.discreteUnsortedItemSets[i];

                if (item == null)
                {
                    fixes.Add($"discreteUnsortedItemSets[{i}] was null and was removed.");
                    data.discreteUnsortedItemSets.RemoveAt(i);
                    continue;
                }

                ValidateDiscreteUnsortedItemSet(item, fixes, $"discreteUnsortedItemSets[{i}]");
            }
        }

        private static void ValidateAttachmentSlotItemSet(
            Attachmentslotitemset item,
            List<string> fixes,
            string path)
        {
            if (string.IsNullOrWhiteSpace(item.slotName))
            {
                fixes.Add($"{path}.slotName was null or empty.");
                item.slotName = string.Empty;
            }

            item.discreteItemSets ??= new BindingList<Discreteitemset>();

            for (int i = item.discreteItemSets.Count - 1; i >= 0; i--)
            {
                var child = item.discreteItemSets[i];

                if (child == null)
                {
                    fixes.Add($"{path}.discreteItemSets[{i}] was null and was removed.");
                    item.discreteItemSets.RemoveAt(i);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(child.itemType))
                {
                    fixes.Add($"{path}.discreteItemSets[{i}] had an empty itemType and was removed.");
                    item.discreteItemSets.RemoveAt(i);
                    continue;
                }

                ValidateDiscreteItemSet(
                    child,
                    fixes,
                    $"{path}.discreteItemSets[{i}]");
            }
        }

        private static void ValidateDiscreteItemSet(
            Discreteitemset item,
            List<string> fixes,
            string path)
        {
            if (string.IsNullOrWhiteSpace(item.itemType))
            {
                fixes.Add($"{path}.itemType was null or empty.");
                item.itemType = string.Empty;
            }

            if (item.spawnWeight < 0)
            {
                fixes.Add($"{path}.spawnWeight was {item.spawnWeight} and reset to 0.");
                item.spawnWeight = 0;
            }

            if (item.quickBarSlot < -1 || item.quickBarSlot > 9)
            {
                fixes.Add($"{path}.quickBarSlot was {item.quickBarSlot} and reset to -1.");
                item.quickBarSlot = -1;
            }

            item.attributes ??= new Attributes();
            item.complexChildrenTypes ??= new BindingList<Complexchildrentype>();
            item.simpleChildrenTypes ??= new BindingList<string>();

            ValidateAttributes(item.attributes, fixes, $"{path}.attributes");

            for (int i = item.simpleChildrenTypes.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(item.simpleChildrenTypes[i]))
                {
                    fixes.Add($"{path}.simpleChildrenTypes[{i}] was null or empty and was removed.");
                    item.simpleChildrenTypes.RemoveAt(i);
                }
            }

            for (int i = item.complexChildrenTypes.Count - 1; i >= 0; i--)
            {
                var child = item.complexChildrenTypes[i];

                if (child == null)
                {
                    fixes.Add($"{path}.complexChildrenTypes[{i}] was null and removed.");
                    item.complexChildrenTypes.RemoveAt(i);
                    continue;
                }

                ValidateComplexChildrenType(
                    child,
                    fixes,
                    $"{path}.complexChildrenTypes[{i}]");
            }
        }

        private static void ValidateComplexChildrenType(
            Complexchildrentype item,
            List<string> fixes,
            string path)
        {
            if (string.IsNullOrWhiteSpace(item.itemType))
            {
                fixes.Add($"{path}.itemType was null or empty.");
                item.itemType = string.Empty;
            }

            if (item.quickBarSlot < -1 || item.quickBarSlot > 9)
            {
                fixes.Add($"{path}.quickBarSlot was {item.quickBarSlot} and reset to -1.");
                item.quickBarSlot = -1;
            }

            item.attributes ??= new Attributes();
            item.simpleChildrenTypes ??= new BindingList<string>();

            ValidateAttributes(item.attributes, fixes, $"{path}.attributes");

            for (int i = item.simpleChildrenTypes.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(item.simpleChildrenTypes[i]))
                {
                    fixes.Add($"{path}.simpleChildrenTypes[{i}] was null or empty and was removed.");
                    item.simpleChildrenTypes.RemoveAt(i);
                }
            }
        }

        private static void ValidateDiscreteUnsortedItemSet(
            Discreteunsorteditemset item,
            List<string> fixes,
            string path)
        {
            if (string.IsNullOrWhiteSpace(item.name))
            {
                fixes.Add($"{path}.name was null or empty.");
                item.name = string.Empty;
            }

            if (item.spawnWeight < 0)
            {
                fixes.Add($"{path}.spawnWeight was {item.spawnWeight} and reset to 0.");
                item.spawnWeight = 0;
            }

            item.attributes ??= new Attributes();
            item.complexChildrenTypes ??= new BindingList<Complexchildrentype>();
            item.simpleChildrenTypes ??= new BindingList<string>();

            ValidateAttributes(item.attributes, fixes, $"{path}.attributes");

            for (int i = 0; i < item.simpleChildrenTypes.Count; i++)
            {
                if (item.simpleChildrenTypes[i] == null)
                {
                    fixes.Add($"{path}.simpleChildrenTypes[{i}] was null.");
                    item.simpleChildrenTypes[i] = string.Empty;
                }
            }

            for (int i = item.complexChildrenTypes.Count - 1; i >= 0; i--)
            {
                var child = item.complexChildrenTypes[i];

                if (child == null)
                {
                    fixes.Add($"{path}.complexChildrenTypes[{i}] was null and removed.");
                    item.complexChildrenTypes.RemoveAt(i);
                    continue;
                }

                ValidateComplexChildrenType(
                    child,
                    fixes,
                    $"{path}.complexChildrenTypes[{i}]");
            }
        }

        private static void ValidateAttributes(
            Attributes attributes,
            List<string> fixes,
            string path)
        {
            if (attributes.healthMin < 0)
            {
                fixes.Add($"{path}.healthMin was below 0 and reset to 0.");
                attributes.healthMin = 0;
            }

            if (attributes.healthMin > 1)
            {
                fixes.Add($"{path}.healthMin was above 1 and reset to 1.");
                attributes.healthMin = 1;
            }

            if (attributes.healthMax < 0)
            {
                fixes.Add($"{path}.healthMax was below 0 and reset to 0.");
                attributes.healthMax = 0;
            }

            if (attributes.healthMax > 1)
            {
                fixes.Add($"{path}.healthMax was above 1 and reset to 1.");
                attributes.healthMax = 1;
            }

            if (attributes.healthMin > attributes.healthMax)
            {
                fixes.Add($"{path}.healthMin exceeded healthMax and values were swapped.");

                (attributes.healthMin, attributes.healthMax) =
                    (attributes.healthMax, attributes.healthMin);
            }

            if (attributes.quantityMin < 0)
            {
                fixes.Add($"{path}.quantityMin was below 0 and reset to 0.");
                attributes.quantityMin = 0;
            }

            if (attributes.quantityMax < 0)
            {
                fixes.Add($"{path}.quantityMax was below 0 and reset to 0.");
                attributes.quantityMax = 0;
            }

            if (attributes.quantityMin > attributes.quantityMax)
            {
                fixes.Add($"{path}.quantityMin exceeded quantityMax and values were swapped.");

                (attributes.quantityMin, attributes.quantityMax) =
                    (attributes.quantityMax, attributes.quantityMin);
            }
        }
    }

    public class SpawnGearPresetData : IHasSpawnWeight, IHasSpawnName, IDeepCloneable<SpawnGearPresetData>, IEquatable<SpawnGearPresetData>
    {
        public string name { get; set; } = string.Empty;
        public int spawnWeight { get; set; } = 1;
        public BindingList<string> characterTypes { get; set; } = new();
        public BindingList<Attachmentslotitemset> attachmentSlotItemSets { get; set; } = new();
        public BindingList<Discreteunsorteditemset> discreteUnsortedItemSets { get; set; } = new();

        [JsonIgnore]
        public int SpawnWeight { get => spawnWeight; set => spawnWeight = value; }

        [JsonIgnore]
        public string Name { get => name; set => name = value; }

        public override string ToString() => name;

        public SpawnGearPresetData Clone()
        {
            return new SpawnGearPresetData
            {
                name = name,
                spawnWeight = spawnWeight,
                characterTypes = new BindingList<string>(characterTypes?.ToList() ?? new List<string>()),
                attachmentSlotItemSets = new BindingList<Attachmentslotitemset>(
                    attachmentSlotItemSets?.Select(x => x.Clone()).ToList() ?? new List<Attachmentslotitemset>()),
                discreteUnsortedItemSets = new BindingList<Discreteunsorteditemset>(
                    discreteUnsortedItemSets?.Select(x => x.Clone()).ToList() ?? new List<Discreteunsorteditemset>())
            };
        }

        public bool Equals(SpawnGearPresetData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return
                name == other.name &&
                spawnWeight == other.spawnWeight &&
                ListEqual(characterTypes, other.characterTypes) &&
                ListEqual(attachmentSlotItemSets, other.attachmentSlotItemSets) &&
                ListEqual(discreteUnsortedItemSets, other.discreteUnsortedItemSets);
        }

        public override bool Equals(object? obj) => Equals(obj as SpawnGearPresetData);

        private static bool ListEqual<T>(IList<T>? a, IList<T>? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            if (a.Count != b.Count) return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                    return false;
            }

            return true;
        }
    }

    public class Attachmentslotitemset : IDeepCloneable<Attachmentslotitemset>, IEquatable<Attachmentslotitemset>
    {
        public string slotName { get; set; } = string.Empty;
        public BindingList<Discreteitemset> discreteItemSets { get; set; } = new();

        public Attachmentslotitemset Clone()
        {
            return new Attachmentslotitemset
            {
                slotName = slotName,
                discreteItemSets = new BindingList<Discreteitemset>(
                    discreteItemSets?.Select(x => x.Clone()).ToList() ?? new List<Discreteitemset>())
            };
        }

        public bool Equals(Attachmentslotitemset? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return slotName == other.slotName &&
                   ListEqual(discreteItemSets, other.discreteItemSets);
        }

        public override bool Equals(object? obj) => Equals(obj as Attachmentslotitemset);

        private static bool ListEqual<T>(IList<T>? a, IList<T>? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            if (a.Count != b.Count) return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                    return false;
            }

            return true;
        }
    }

    public class Discreteitemset : IHasSpawnWeight, IHasSpawnItemType, IHasSimpleChildren, IHasQuikBarSlot, IHassimpleChildrenUseDefaultAttributes,
        IDeepCloneable<Discreteitemset>, IEquatable<Discreteitemset>
    {
        public string itemType { get; set; } = string.Empty;
        public int spawnWeight { get; set; }
        public Attributes attributes { get; set; } = new();
        public int quickBarSlot { get; set; }
        public BindingList<Complexchildrentype> complexChildrenTypes { get; set; } = new();
        public bool simpleChildrenUseDefaultAttributes { get; set; }
        public BindingList<string> simpleChildrenTypes { get; set; } = new();

        [JsonIgnore]
        public string ItemType { get => itemType; set => itemType = value; }

        [JsonIgnore]
        public int SpawnWeight { get => spawnWeight; set => spawnWeight = value; }

        [JsonIgnore]
        public int QuickBarSlot { get => quickBarSlot; set => quickBarSlot = value; }

        [JsonIgnore]
        public bool SimpleChildrenUseDefaultAttributes
        {
            get => simpleChildrenUseDefaultAttributes;
            set => simpleChildrenUseDefaultAttributes = value;
        }

        [JsonIgnore]
        public BindingList<string> SimpleChildrenTypes
        {
            get => simpleChildrenTypes;
            set => simpleChildrenTypes = value;
        }

        public Discreteitemset Clone()
        {
            return new Discreteitemset
            {
                itemType = itemType,
                spawnWeight = spawnWeight,
                attributes = attributes?.Clone() ?? new Attributes(),
                quickBarSlot = quickBarSlot,
                complexChildrenTypes = new BindingList<Complexchildrentype>(
                    complexChildrenTypes?.Select(x => x.Clone()).ToList() ?? new List<Complexchildrentype>()),
                simpleChildrenUseDefaultAttributes = simpleChildrenUseDefaultAttributes,
                simpleChildrenTypes = new BindingList<string>(simpleChildrenTypes?.ToList() ?? new List<string>())
            };
        }

        public bool Equals(Discreteitemset? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return itemType == other.itemType &&
                   spawnWeight == other.spawnWeight &&
                   Equals(attributes, other.attributes) &&
                   quickBarSlot == other.quickBarSlot &&
                   simpleChildrenUseDefaultAttributes == other.simpleChildrenUseDefaultAttributes &&
                   ListEqual(complexChildrenTypes, other.complexChildrenTypes) &&
                   ListEqual(simpleChildrenTypes, other.simpleChildrenTypes);
        }

        public override bool Equals(object? obj) => Equals(obj as Discreteitemset);

        private static bool ListEqual<T>(IList<T>? a, IList<T>? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            if (a.Count != b.Count) return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                    return false;
            }

            return true;
        }
    }

    public class Attributes : IDeepCloneable<Attributes>, IEquatable<Attributes>
    {
        public decimal healthMin { get; set; }
        public decimal healthMax { get; set; }
        public decimal quantityMin { get; set; }
        public decimal quantityMax { get; set; }

        public Attributes Clone()
        {
            return new Attributes
            {
                healthMin = healthMin,
                healthMax = healthMax,
                quantityMin = quantityMin,
                quantityMax = quantityMax
            };
        }

        public bool Equals(Attributes? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return healthMin == other.healthMin &&
                   healthMax == other.healthMax &&
                   quantityMin == other.quantityMin &&
                   quantityMax == other.quantityMax;
        }

        public override bool Equals(object? obj) => Equals(obj as Attributes);
    }

    public class Complexchildrentype : IHasSpawnItemType, IHasSimpleChildren, IHasQuikBarSlot, IHassimpleChildrenUseDefaultAttributes,
        IDeepCloneable<Complexchildrentype>, IEquatable<Complexchildrentype>
    {
        public string itemType { get; set; } = string.Empty;
        public Attributes attributes { get; set; } = new();
        public int quickBarSlot { get; set; }
        public bool simpleChildrenUseDefaultAttributes { get; set; }
        public BindingList<string> simpleChildrenTypes { get; set; } = new();

        [JsonIgnore]
        public string ItemType { get => itemType; set => itemType = value; }

        [JsonIgnore]
        public int QuickBarSlot { get => quickBarSlot; set => quickBarSlot = value; }

        [JsonIgnore]
        public bool SimpleChildrenUseDefaultAttributes
        {
            get => simpleChildrenUseDefaultAttributes;
            set => simpleChildrenUseDefaultAttributes = value;
        }

        [JsonIgnore]
        public BindingList<string> SimpleChildrenTypes
        {
            get => simpleChildrenTypes;
            set => simpleChildrenTypes = value;
        }

        public Complexchildrentype Clone()
        {
            return new Complexchildrentype
            {
                itemType = itemType,
                attributes = attributes?.Clone() ?? new Attributes(),
                quickBarSlot = quickBarSlot,
                simpleChildrenUseDefaultAttributes = simpleChildrenUseDefaultAttributes,
                simpleChildrenTypes = new BindingList<string>(simpleChildrenTypes?.ToList() ?? new List<string>())
            };
        }

        public bool Equals(Complexchildrentype? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return itemType == other.itemType &&
                   Equals(attributes, other.attributes) &&
                   quickBarSlot == other.quickBarSlot &&
                   simpleChildrenUseDefaultAttributes == other.simpleChildrenUseDefaultAttributes &&
                   ListEqual(simpleChildrenTypes, other.simpleChildrenTypes);
        }

        public override bool Equals(object? obj) => Equals(obj as Complexchildrentype);

        private static bool ListEqual<T>(IList<T>? a, IList<T>? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            if (a.Count != b.Count) return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                    return false;
            }

            return true;
        }
    }

    public class Discreteunsorteditemset : IHasSpawnWeight, IHasSpawnName, IHasSimpleChildren, IHassimpleChildrenUseDefaultAttributes,
        IDeepCloneable<Discreteunsorteditemset>, IEquatable<Discreteunsorteditemset>
    {
        public string name { get; set; } = string.Empty;
        public int spawnWeight { get; set; }
        public Attributes attributes { get; set; } = new();
        public BindingList<Complexchildrentype> complexChildrenTypes { get; set; } = new();
        public bool simpleChildrenUseDefaultAttributes { get; set; }
        public BindingList<string> simpleChildrenTypes { get; set; } = new();

        [JsonIgnore]
        public int SpawnWeight { get => spawnWeight; set => spawnWeight = value; }

        [JsonIgnore]
        public string Name { get => name; set => name = value; }

        [JsonIgnore]
        public bool SimpleChildrenUseDefaultAttributes
        {
            get => simpleChildrenUseDefaultAttributes;
            set => simpleChildrenUseDefaultAttributes = value;
        }

        [JsonIgnore]
        public BindingList<string> SimpleChildrenTypes
        {
            get => simpleChildrenTypes;
            set => simpleChildrenTypes = value;
        }

        public Discreteunsorteditemset Clone()
        {
            return new Discreteunsorteditemset
            {
                name = name,
                spawnWeight = spawnWeight,
                attributes = attributes?.Clone() ?? new Attributes(),
                complexChildrenTypes = new BindingList<Complexchildrentype>(
                    complexChildrenTypes?.Select(x => x.Clone()).ToList() ?? new List<Complexchildrentype>()),
                simpleChildrenUseDefaultAttributes = simpleChildrenUseDefaultAttributes,
                simpleChildrenTypes = new BindingList<string>(simpleChildrenTypes?.ToList() ?? new List<string>())
            };
        }

        public bool Equals(Discreteunsorteditemset? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return name == other.name &&
                   spawnWeight == other.spawnWeight &&
                   Equals(attributes, other.attributes) &&
                   simpleChildrenUseDefaultAttributes == other.simpleChildrenUseDefaultAttributes &&
                   ListEqual(complexChildrenTypes, other.complexChildrenTypes) &&
                   ListEqual(simpleChildrenTypes, other.simpleChildrenTypes);
        }

        public override bool Equals(object? obj) => Equals(obj as Discreteunsorteditemset);

        private static bool ListEqual<T>(IList<T>? a, IList<T>? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            if (a.Count != b.Count) return false;

            for (int i = 0; i < a.Count; i++)
            {
                if (!Equals(a[i], b[i]))
                    return false;
            }

            return true;
        }
    }
}
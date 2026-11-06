using System.ComponentModel;
using System.Text.Json.Serialization;

namespace Day2eEditor
{
    public class PlayerRestrictedFilesConfig : MultiFileConfigLoaderBase<PlayerRestrictedFile>
    {
        public PlayerRestrictedFilesConfig(string basePath) : base(basePath)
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

        protected override PlayerRestrictedFile LoadItem(string filePath)
        {
            var data = AppServices.GetRequired<FileService>().LoadOrCreateJson<PlayerRestrictedData>(
                filePath,
                createNew: () => new PlayerRestrictedData(),
                configName: "RestrictedArea",
                useBoolConvertor: false,
                useVecConvertor: true,
                usePraBoxConvertor: true
            );

            var file = new PlayerRestrictedFile(filePath)
            {
                Data = data,
                ModFolder = Path.GetRelativePath(BasePath, Path.GetDirectoryName(filePath) ?? BasePath)
            };

            return file;
        }
        protected override void SaveItem(PlayerRestrictedFile item)
        {
            AppServices.GetRequired<FileService>().SaveJson(item.FilePath, item.Data, false, true, true);
            item.IsDirty = false;
        }

        protected override string GetItemFileName(PlayerRestrictedFile item) => item.FileName;
        protected override string GetItemFilePath(PlayerRestrictedFile PlayerRestrictedFile)
            => PlayerRestrictedFile.FilePath;
        protected override Guid GetID(PlayerRestrictedFile item) => item.Id;

        protected override bool ShouldDelete(PlayerRestrictedFile item) => item.ToDelete;

        protected override void DeleteItemFile(PlayerRestrictedFile item)
        {
            if (!string.IsNullOrWhiteSpace(item.FilePath) && File.Exists(item.FilePath))
            {
                File.Delete(item.FilePath);
                Helper.DeleteEmptyFoldersUpToBase(
                    Path.GetDirectoryName(item.FilePath),
                    AppServices.GetRequired<EconomyManager>().basePath);
            }
        }
        protected override IEnumerable<string> ValidateItem(PlayerRestrictedFile Data)
        {
            return Data.FixMissingOrInvalidFields();
        }
    }

    public class PlayerRestrictedFile : IDeepCloneable<PlayerRestrictedFile>, IEquatable<PlayerRestrictedFile>
    {
        private readonly string _path;

        public string FileName => Path.GetFileName(_path);
        public string FilePath => _path;

        public Guid Id { get; set; } = Guid.NewGuid();
        public bool IsDirty { get; set; }
        public bool ToDelete { get; set; }
        public string ModFolder { get; set; } = string.Empty;

        public PlayerRestrictedData Data { get; set; } = new();


        public PlayerRestrictedFile(string path)
        {
            _path = path;
        }

        public PlayerRestrictedFile Clone()
        {
            return new PlayerRestrictedFile(_path)
            {
                Id = Id,
                IsDirty = IsDirty,
                ToDelete = ToDelete,
                ModFolder = ModFolder,
                Data = Data.Clone(),
            };
        }

        public bool Equals(PlayerRestrictedFile? other)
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

        public override bool Equals(object? obj) => Equals(obj as PlayerRestrictedFile);

        internal IEnumerable<string> FixMissingOrInvalidFields()
        {
            var fixes = new List<string>();

            return fixes;
        }
    }

    public class PlayerRestrictedData : IDeepCloneable<PlayerRestrictedData>, IEquatable<PlayerRestrictedData>
    {
        public string areaName { get; set; } = string.Empty;
        public BindingList<PRABoxes>? PRABoxes { get; set; }
        public BindingList<Vec3>? SafePositions3D { get; set; }

        public PlayerRestrictedData Clone()
        {
            return new PlayerRestrictedData
            {
                areaName = areaName,
                PRABoxes = new BindingList<PRABoxes>(PRABoxes?.Select(x => x.Clone()).ToList() ?? new List<PRABoxes>()),
                SafePositions3D = new BindingList<Vec3>(SafePositions3D?.Select(x => x.Clone()).ToList() ?? new List<Vec3>())
            };
        }

        public bool Equals(PlayerRestrictedData? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return areaName == other.areaName &&
                   Helper.ListEquals(PRABoxes, other.PRABoxes) &&
                   Helper.ListEquals(SafePositions3D, other.SafePositions3D);
        }

        public override bool Equals(object? obj) => Equals(obj as PlayerRestrictedData);

    }

    public class PRABoxes : IDeepCloneable<PRABoxes>, IEquatable<PRABoxes>
    {
        public Vec3 HalfExtents { get; set; } = new Vec3();
        public Vec3 Orientation { get; set; } = new Vec3();
        public Vec3 Position { get; set; } = new Vec3();

        public PRABoxes Clone()
        {
            return new PRABoxes
            {
                HalfExtents = HalfExtents?.Clone() ?? new Vec3(),
                Orientation = Orientation?.Clone() ?? new Vec3(),
                Position = Position?.Clone() ?? new Vec3()
            };
        }

        public bool Equals(PRABoxes? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;

            return Equals(HalfExtents, other.HalfExtents) &&
                   Equals(Orientation, other.Orientation) &&
                   Equals(Position, other.Position);
        }

        public override bool Equals(object? obj) => Equals(obj as PRABoxes);
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Day2eEditor
{
    public abstract class MultiFileConfigLoaderBase<TItem> : IMultiFileConfigLoader<TItem> where TItem : IDeepCloneable<TItem>, IEquatable<TItem>
    {
        protected readonly List<string> _errors = new();
        protected readonly Dictionary<Guid, TItem> _clonedItems = new();

        protected string BasePath;

        public string FilePath => BasePath;
        public string FileName => Path.GetFileName(BasePath);

        public List<TItem> MutableItems { get; protected set; } = new();
        public IReadOnlyList<TItem> Items => MutableItems;

        public bool HasErrors { get; protected set; }
        public IReadOnlyList<string> Errors => _errors;

        protected MultiFileConfigLoaderBase(string path)
        {
            BasePath = path;
        }

        public virtual void Load()
        {
            ResetState();

            if (!Directory.Exists(BasePath))
                return;

            var filePaths = Directory.GetFiles(
                BasePath,
                "*.json",
                SearchOption.AllDirectories
            );


            foreach (var file in filePaths)
            {
                try
                {
                    var item = LoadItem(file);

                    OnAfterItemLoad(item, file);
                    _clonedItems[GetID(item)] = CloneItem(item);
                    var issues = ValidateItem(item);
                    if (issues?.Any() == true)
                    {
                        Console.WriteLine($"Validation issues in {Path.GetFileName(file)}:");
                        foreach (var msg in issues)
                        {
                            Console.WriteLine("- " + msg);
                        }
                    }
                    MutableItems.Add(item);
                   }
                catch (Exception ex)
                {
                    HasErrors = true;
                    HandleItemError(file, ex);
                }
            }

            OnAfterLoadAll();
        }

        public virtual IEnumerable<string> Save()
        {
            var saved = new List<string>();

            for (int i = MutableItems.Count - 1; i >= 0; i--)
            {
                var item = MutableItems[i];
                var id = GetID(item);
                var fileName = GetItemFileName(item);
                var fullfielName = GetItemFilePath(item);
                if (ShouldDelete(item))
                {
                    DeleteItemFile(item);
                    MutableItems.RemoveAt(i);
                    _clonedItems.Remove(id);
                    saved.Add("File Remove " + fullfielName);
                    continue;
                }

                if (item is IHasLoadErrors { HasErrors: true })
                {
                    Console.WriteLine($"[Save] Skipped {fileName}: it didn't load cleanly, so saving would overwrite the real file.");
                    continue;
                }

                if (!_clonedItems.TryGetValue(id, out var baseline))
                {
                    SaveItem(item);
                    _clonedItems[id] = CloneItem(item);
                    saved.Add(fullfielName);
                    continue;
                }

                if (!AreEqual(item, baseline))
                {
                    SaveItem(item);
                    RemoveRenamedFile(GetItemFilePath(_clonedItems[id]), GetItemFilePath(item), saved);
                    _clonedItems[id] = CloneItem(item);
                    saved.Add(fullfielName);
                }
            }
            return saved;
        }

        public virtual bool NeedToSave()
        {
            foreach (var item in MutableItems)
            {
                var id = GetID(item);

                if (ShouldDelete(item))
                    return true;

                if (!_clonedItems.TryGetValue(id, out var baseline))
                    return true;

                if (!AreEqual(item, baseline))
                    return true;
            }

            return false;
        }

        protected virtual void ResetState()
        {
            HasErrors = false;
            _errors.Clear();
            MutableItems.Clear();
            _clonedItems.Clear();
        }

        protected abstract TItem LoadItem(string filePath);
        protected abstract void SaveItem(TItem item);
        protected abstract string GetItemFileName(TItem item);
        protected abstract string GetItemFilePath(TItem item);
        protected abstract Guid GetID(TItem item);
        protected abstract bool ShouldDelete(TItem item);
        protected abstract void DeleteItemFile(TItem item);

        protected virtual void OnAfterItemLoad(TItem item, string path) { }
        protected virtual void OnAfterLoadAll() { }

        /// <summary>
        /// After a renamed item is saved under its new name: deletes the file under the old name and
        /// queues the old name for removal from the server, so the server doesn't keep both files.
        /// </summary>
        protected void RemoveRenamedFile(string oldPath, string newPath, List<string> saved)
        {
            // Case-insensitive: on Windows a case-only rename is the same file, so deleting the "old" one would delete the new save
            if (string.IsNullOrWhiteSpace(oldPath) ||
                string.Equals(oldPath, newPath, StringComparison.OrdinalIgnoreCase))
                return;

            if (File.Exists(oldPath))
                File.Delete(oldPath);

            saved.Add("File Remove " + oldPath);
        }

        protected virtual void HandleItemError(string path, Exception ex)
        {
            // Load errors can arrive here without an exception reaching Load() (the file service
            // reports them and hands back a blank item), so flag the error here too.
            HasErrors = true;
            var msg = $"Error in {Path.GetFileName(path)}: {ex.Message}";
            _errors.Add(msg);
            Console.WriteLine(msg);
        }
        protected virtual IEnumerable<string> ValidateItem(TItem item) => Enumerable.Empty<string>();
        protected virtual bool AreEqual(TItem a, TItem b)
            => a.Equals(b);

        protected virtual TItem CloneItem(TItem item)
            => item.Clone();
    }
}
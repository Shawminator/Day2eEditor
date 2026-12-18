using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Day2eEditor
{
    public enum PendingServerAction
    {
        Upload,
        Remove,
        Download,
        // Changed both locally (waiting to upload) and on the server; the user picks which copy wins
        Conflict
    }
    public class PendingUploadFile
    {
        public string FileName { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public string ProjectName { get; set; } = string.Empty;
        public DateTime LastSavedAt { get; set; }
        public PendingServerAction Action { get; set; } = PendingServerAction.Upload;
    }
    public class UploadTrackerService
    {
        private const string RemovePrefix = "File Remove ";

        private readonly string _saveFilePath;
        private readonly Dictionary<string, List<PendingUploadFile>> _pendingFiles;

        public IReadOnlyDictionary<string, List<PendingUploadFile>> PendingFiles => _pendingFiles;

        // Set when the saved tracker file couldn't be read, so the host can tell the user
        public string? LoadError { get; private set; }

        // The server's modified time (UTC) for each file the last time it was uploaded or
        // downloaded, per project. If the server's time differs from this later, the file was
        // changed on the server since we last synced, whichever copy looks newer.
        private readonly string _syncStatePath;
        private readonly Dictionary<string, Dictionary<string, DateTime>> _serverTimes;

        public UploadTrackerService(string saveFilePath)
        {
            _saveFilePath = saveFilePath;
            _pendingFiles = new Dictionary<string, List<PendingUploadFile>>(StringComparer.OrdinalIgnoreCase);
            _syncStatePath = Path.Combine(
                Path.GetDirectoryName(Path.GetFullPath(saveFilePath)) ?? string.Empty,
                "syncState.json");
            _serverTimes = new Dictionary<string, Dictionary<string, DateTime>>(StringComparer.OrdinalIgnoreCase);
            Load();
            LoadSyncState();
        }

        // -----------------------------
        // Last-synced server times
        // -----------------------------

        public DateTime? GetLastSyncedServerTime(string projectName, string filePath)
        {
            if (string.IsNullOrWhiteSpace(projectName) || string.IsNullOrWhiteSpace(filePath))
                return null;

            if (_serverTimes.TryGetValue(projectName, out var times) &&
                times.TryGetValue(NormalizePath(filePath), out var time))
                return time;

            return null;
        }

        public void SetLastSyncedServerTime(string projectName, string filePath, DateTime serverModifiedUtc)
        {
            SetLastSyncedServerTimes(projectName, new[] { (filePath, serverModifiedUtc) });
        }

        public void SetLastSyncedServerTimes(string projectName, IEnumerable<(string FilePath, DateTime ServerModifiedUtc)> entries)
        {
            if (string.IsNullOrWhiteSpace(projectName) || entries == null)
                return;

            if (!_serverTimes.TryGetValue(projectName, out var times))
            {
                times = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                _serverTimes[projectName] = times;
            }

            foreach (var (filePath, serverModifiedUtc) in entries)
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    continue;

                times[NormalizePath(filePath)] = DateTime.SpecifyKind(serverModifiedUtc.ToUniversalTime(), DateTimeKind.Utc);
            }

            SaveSyncState();
        }

        public void ForgetServerTime(string projectName, string filePath)
        {
            if (string.IsNullOrWhiteSpace(projectName) || string.IsNullOrWhiteSpace(filePath))
                return;

            if (_serverTimes.TryGetValue(projectName, out var times) && times.Remove(NormalizePath(filePath)))
                SaveSyncState();
        }

        // Clears pending entries for every file inside a folder (e.g. after the whole folder
        // was replaced from the server)
        public void MarkUploadedUnder(string projectName, string folderPath)
        {
            if (string.IsNullOrWhiteSpace(projectName) || string.IsNullOrWhiteSpace(folderPath))
                return;

            if (!_pendingFiles.TryGetValue(projectName, out var list))
                return;

            string prefix = NormalizePath(folderPath).TrimEnd('/') + "/";
            if (list.RemoveAll(x => NormalizePath(x.FullPath).StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) > 0)
                Save();
        }

        private void SaveSyncState()
        {
            var json = JsonSerializer.Serialize(_serverTimes, new JsonSerializerOptions { WriteIndented = true });
            string tempPath = _syncStatePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _syncStatePath, overwrite: true);
        }

        private void LoadSyncState()
        {
            if (!File.Exists(_syncStatePath))
                return;

            try
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, DateTime>>>(
                    File.ReadAllText(_syncStatePath));
                if (data == null)
                    return;

                foreach (var kvp in data)
                {
                    if (string.IsNullOrWhiteSpace(kvp.Key) || kvp.Value == null)
                        continue;

                    var times = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
                    foreach (var entry in kvp.Value)
                        times[NormalizePath(entry.Key)] = DateTime.SpecifyKind(entry.Value.ToUniversalTime(), DateTimeKind.Utc);

                    _serverTimes[kvp.Key] = times;
                }
            }
            catch (Exception ex)
            {
                // Only an aid for spotting server changes; without it the older newer-than check is used
                _serverTimes.Clear();
                Console.WriteLine($"[UploadTracker] Could not read {_syncStatePath}: {ex.Message}");
            }
        }

        public void InitializeProjects(IEnumerable<Project> projects)
        {
            if (projects == null)
                return;

            foreach (var project in projects)
            {
                if (project == null || string.IsNullOrWhiteSpace(project.ProjectName))
                    continue;

                EnsureProjectExists(project.ProjectName);
            }

            Save();
        }

        public void MarkForUpload(string projectName, IEnumerable<string> filePaths)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                throw new ArgumentException("Project name cannot be empty.", nameof(projectName));

            if (filePaths == null || filePaths.Count()== 0)
                return;

            EnsureProjectExists(projectName);

            var list = _pendingFiles[projectName];

            foreach (var filePath in filePaths)
            {
                if (string.IsNullOrWhiteSpace(filePath))
                    continue;

                var action = DetermineAction(filePath);
                var displayFileName = Path.GetFileName(filePath);
                var normalizedPath = NormalizePath(filePath);

                // Match on the full path so files with the same name in different folders stay separate
                var existing = list.FirstOrDefault(x =>
                    string.Equals(NormalizePath(x.FullPath), normalizedPath, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    existing.FileName = displayFileName;
                    existing.FullPath = filePath.Replace("File Remove ", "");
                    existing.ProjectName = projectName;
                    existing.LastSavedAt = DateTime.Now;
                    existing.Action = action;
                }
                else
                {
                    list.Add(new PendingUploadFile
                    {
                        FileName = displayFileName,
                        FullPath = filePath.Replace("File Remove ", ""),
                        ProjectName = projectName,
                        LastSavedAt = DateTime.Now,
                        Action = action
                    });
                }
            }

            Save();
        }
        public void MarkUploaded(string projectName, string filePath)
        {
            if (string.IsNullOrWhiteSpace(projectName) || string.IsNullOrWhiteSpace(filePath))
                return;

            if (!_pendingFiles.TryGetValue(projectName, out var list))
                return;

            // Compare normalised paths, as MarkForUpload does, so '/' vs '\' differences still match
            var normalizedPath = NormalizePath(filePath);
            list.RemoveAll(x =>
                string.Equals(NormalizePath(x.FullPath), normalizedPath, StringComparison.OrdinalIgnoreCase));

            Save();
        }

        public PendingUploadFile? FindFile(string projectName, string filePath)
        {
            if (string.IsNullOrWhiteSpace(projectName) || string.IsNullOrWhiteSpace(filePath))
                return null;

            if (!_pendingFiles.TryGetValue(projectName, out var list))
                return null;

            var normalizedPath = NormalizePath(filePath);
            return list.FirstOrDefault(x =>
                string.Equals(NormalizePath(x.FullPath), normalizedPath, StringComparison.OrdinalIgnoreCase));
        }

        public void MarkAllUploaded(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return;

            if (!_pendingFiles.ContainsKey(projectName))
                return;

            _pendingFiles[projectName].Clear();
            Save();
        }

        public IReadOnlyList<PendingUploadFile> GetFilesForProject(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return Array.Empty<PendingUploadFile>();

            if (_pendingFiles.TryGetValue(projectName, out var list))
                return list
                    .OrderBy(x => x.Action)
                    .ThenBy(x => x.FileName)
                    .ToList()
                    .AsReadOnly();

            return Array.Empty<PendingUploadFile>();
        }

        public List<PendingUploadFile> GetAllPendingFiles()
        {
            return _pendingFiles.Values
                .SelectMany(x => x)
                .OrderBy(x => x.ProjectName)
                .ThenBy(x => x.Action)
                .ThenBy(x => x.FileName)
                .ToList();
        }

        public int GetPendingCount(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return 0;

            return _pendingFiles.TryGetValue(projectName, out var list) ? list.Count : 0;
        }

        public bool HasPendingFiles(string projectName)
        {
            return GetPendingCount(projectName) > 0;
        }

        public List<PendingUploadFile> GetFilesToUpload(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return new List<PendingUploadFile>();

            if (!_pendingFiles.TryGetValue(projectName, out var list))
                return new List<PendingUploadFile>();

            return list
                .Where(x => x.Action == PendingServerAction.Upload)
                .OrderBy(x => x.FileName)
                .ToList();
        }

        public List<PendingUploadFile> GetFilesToRemove(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return new List<PendingUploadFile>();

            if (!_pendingFiles.TryGetValue(projectName, out var list))
                return new List<PendingUploadFile>();

            return list
                .Where(x => x.Action == PendingServerAction.Remove)
                .OrderBy(x => x.FileName)
                .ToList();
        }

        public void RemoveMissingFiles()
        {
            foreach (var project in _pendingFiles.Keys.ToList())
            {
                _pendingFiles[project].RemoveAll(x =>
                    x.Action == PendingServerAction.Upload && !File.Exists(x.FullPath));
            }

            Save();
        }

        public string GetPendingFilesReport(string projectName)
        {
            var files = GetFilesForProject(projectName);

            if (files.Count == 0)
                return "No files need server changes.";

            return string.Join(Environment.NewLine,
                files.Select(x => $"{GetActionLabel(x.Action)} {x.FileName} ({x.LastSavedAt:g})"));
        }

        private PendingServerAction DetermineAction(string filePath)
        {
            if (filePath.StartsWith(RemovePrefix, StringComparison.OrdinalIgnoreCase))
                return PendingServerAction.Remove;

            return PendingServerAction.Upload;
        }

        private string GetActionLabel(PendingServerAction action)
        {
            return action switch
            {
                PendingServerAction.Remove => "[REMOVE]",
                PendingServerAction.Download => "[DOWNLOAD]",
                PendingServerAction.Conflict => "[CONFLICT]",
                _ => "[UPLOAD]"
            };
        }

        private void EnsureProjectExists(string projectName)
        {
            if (!_pendingFiles.ContainsKey(projectName))
            {
                _pendingFiles[projectName] = new List<PendingUploadFile>();
            }
        }

        public void RenameProject(string oldName, string newName)
        {
            if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName))
                return;

            if (!_pendingFiles.Remove(oldName, out var list))
                list = new List<PendingUploadFile>();

            foreach (var file in list)
                file.ProjectName = newName;

            _pendingFiles[newName] = list;
            Save();

            if (_serverTimes.Remove(oldName, out var times))
            {
                _serverTimes[newName] = times;
                SaveSyncState();
            }
        }

        public void RemoveProject(string projectName)
        {
            if (string.IsNullOrWhiteSpace(projectName))
                return;

            if (_pendingFiles.Remove(projectName))
            {
                Save();
            }

            if (_serverTimes.Remove(projectName))
            {
                SaveSyncState();
            }
        }

        private void Save()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(_pendingFiles, options);

            // Write to a temp file and swap it in, so a crash mid-write can't leave a half-written tracker
            string tempPath = _saveFilePath + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _saveFilePath, overwrite: true);
        }

        private void Load()
        {
            if (!File.Exists(_saveFilePath))
                return;

            try
            {
                var json = File.ReadAllText(_saveFilePath);

                var data = JsonSerializer.Deserialize<Dictionary<string, List<PendingUploadFile>>>(json);

                if (data == null)
                    return;

                _pendingFiles.Clear();

                foreach (var kvp in data)
                {
                    if (string.IsNullOrWhiteSpace(kvp.Key))
                        continue;

                    var deduped = kvp.Value
                        .Where(x => x != null && !string.IsNullOrWhiteSpace(x.FullPath))
                        .GroupBy(x => NormalizePath(x.FullPath))
                        .Select(g => g
                            .OrderByDescending(x => x.LastSavedAt)
                            .First())
                        .ToList();

                    _pendingFiles[kvp.Key] = deduped;
                }
            }
            catch (Exception ex)
            {
                _pendingFiles.Clear();

                // Keep the unreadable file instead of letting the next save overwrite it
                string backupPath = Path.Combine(
                    Path.GetDirectoryName(Path.GetFullPath(_saveFilePath)) ?? string.Empty,
                    $"{Path.GetFileNameWithoutExtension(_saveFilePath)}.unreadable-{DateTime.Now:yyyyMMdd-HHmmss}.json");

                try
                {
                    File.Copy(_saveFilePath, backupPath, overwrite: true);
                    LoadError = $"The list of files waiting to upload could not be read ({ex.Message}).\n\n" +
                                $"A copy of it was kept at:\n{backupPath}\n\n" +
                                "The list starts empty. Use \"Check for changes on server\" in the File Manager to find files that still need uploading.";
                }
                catch (Exception copyEx)
                {
                    LoadError = $"The list of files waiting to upload could not be read ({ex.Message}), " +
                                $"and a backup copy could not be made ({copyEx.Message}).";
                }

                Console.WriteLine($"[UploadTracker] {LoadError}");
            }
        }
        private static string NormalizePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            path = path.Replace("File Remove ", "", StringComparison.OrdinalIgnoreCase);
            path = path.Replace("\\", "/");

            return path.Trim();
        }
    }
}
using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Day2eEditor
{
    public class ProjectManager
    {
        private const string ProjectsFileName = "projects.json";
        private readonly string _projectsFolder;
        private ProjectStore _store = new();

        public BindingList<Project> Projects => _store.Projects;
        public Project? CurrentProject => _store.Projects.FirstOrDefault(p => p.ProjectName == _store.ActiveProject);

        // Set when projects.json couldn't be read, so the host can tell the user
        public string? LoadError { get; private set; }

        public bool ProjectExists(string projectName) =>
            _store.Projects.Any(p => string.Equals(p.ProjectName, projectName, StringComparison.OrdinalIgnoreCase));

        public ProjectManager(string projectsFolder)
        {
            _projectsFolder = projectsFolder;
            Directory.CreateDirectory(_projectsFolder);
        }
        // Returns false, and adds nothing, if a project with that name already exists
        public bool AddProject(Project project)
        {
            if (ProjectExists(project.ProjectName))
                return false;

            _store.Projects.Add(project);
            SortProjects();
            Save();
            return true;
        }
        public void RemoveProject(Project project)
        {
            _store.Projects.Remove(project);

            // Clear rather than pick another project: the economy data loaded is for the removed one
            if (_store.ActiveProject == project.ProjectName)
                _store.ActiveProject = string.Empty;

            Save();
        }
        public bool RenameProject(Project project, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName) || project.ProjectName == newName)
                return true;

            if (_store.Projects.Any(p => p != project && p.ProjectName.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                return false;

            string oldName = project.ProjectName;
            project.ProjectName = newName;

            if (_store.ActiveProject == oldName)
                _store.ActiveProject = newName;

            AppServices.GetRequired<UploadTrackerService>().RenameProject(oldName, newName);
            SortProjects();
            return true;
        }
        public void SetCurrentProject(Project project)
        {
            if (_store.Projects.Contains(project))
            {
                _store.ActiveProject = project.ProjectName;
                Console.WriteLine($"The Current Active Project is  {CurrentProject.ProjectName}");
                AppServices.GetRequired<EconomyManager>().SetProject(project);
                Console.WriteLine("Please click the select section to get the pop out menu");
                Save();
            }
        }
        public void Load()
        {
            Console.WriteLine($"Loading {ProjectsFileName}");
            var path = Path.Combine(_projectsFolder, ProjectsFileName);

            if (!File.Exists(path))
            {
                Console.WriteLine("Projects file not found. Creating a new one.");
                _store = new ProjectStore
                {
                    ActiveProject = "",
                    Projects = new BindingList<Project>()
                };
                Save();
                return;
            }

            ProjectStore? loaded;
            try
            {
                loaded = JsonSerializer.Deserialize<ProjectStore>(File.ReadAllText(path));
            }
            catch (Exception ex)
            {
                // Keep the unreadable file instead of letting the next save overwrite it, and start empty
                string backupPath = Path.Combine(
                    Path.GetDirectoryName(Path.GetFullPath(path)) ?? string.Empty,
                    $"projects.unreadable-{DateTime.Now:yyyyMMdd-HHmmss}.json");
                try
                {
                    File.Copy(path, backupPath, overwrite: true);
                    LoadError = $"Your projects list could not be read ({ex.Message}).\n\n" +
                                $"A copy of it was kept at:\n{backupPath}\n\n" +
                                "The editor will start with no projects. Your project folders have not been touched; " +
                                "add them again in the Project Manager, or fix the copy and rename it back to projects.json.";
                }
                catch (Exception copyEx)
                {
                    LoadError = $"Your projects list could not be read ({ex.Message}), and a backup copy could not be made ({copyEx.Message}).";
                }
                Console.WriteLine($"[ERROR] {LoadError}");
                loaded = null;
            }

            if (loaded != null)
            {
                // Convert to BindingList and sort, dropping entries too broken to use
                var sorted = (loaded.Projects ?? new BindingList<Project>())
                    .Where(p => p != null)
                    .OrderBy(p => p.ProjectName)
                    .ToList();
                loaded.Projects = new BindingList<Project>(sorted);
                loaded.ActiveProject ??= string.Empty;
                _store = loaded;
            }
            bool anyChanges = false;

            foreach (var p in _store.Projects)
            {
                bool canFix = true;

                // Older or hand-edited files can be missing fields
                p.ProjectRoot ??= string.Empty;
                p.ProfileName ??= string.Empty;
                p.MpMissionPath ??= string.Empty;
                p.MapPath ??= string.Empty;
                if (p.ServerSettings == null)
                {
                    p.ServerSettings = new ProjectServerSettings();
                    anyChanges = true;
                }

                // --- Normalize ProjectRoot ---
                var normalizedRoot = p.ProjectRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (p.ProjectRoot != normalizedRoot)
                {
                    Console.WriteLine($"[INFO] Normalised Project root from : {p.ProjectRoot} to {normalizedRoot} for Project : {p.ProjectName}");
                    p.ProjectRoot = normalizedRoot;
                    anyChanges = true;
                }

                // --- Check ProjectRoot ---
                if (!Directory.Exists(p.ProjectRoot))
                {
                    Console.WriteLine($"[ERROR] Project root missing: {p.ProjectRoot}");
                    canFix = false;
                }

                // --- Check mission folder ---
                var missionDir = Path.Combine(p.ProjectRoot, "mpmissions", p.MpMissionPath);
                if (!Directory.Exists(missionDir))
                {
                    Console.WriteLine($"[ERROR] Mission folder missing: {missionDir}");
                    canFix = false;
                }

                // --- Optional checks ---
                var mapFile = Path.Combine("MapAddons", p.MapPath);
                if (!File.Exists(mapFile))
                {
                    Console.WriteLine($"[WARN] Map file missing: {mapFile}, Please download and Install from Project Manager");
                }

                var profileDir = Path.Combine(p.ProjectRoot, p.ProfileName);
                if (!Directory.Exists(profileDir))
                {
                    Console.WriteLine($"[WARN] Profile directory missing: {profileDir}");
                    canFix = false;
                }

                // --- MapSize validation ---
                // Only correct it from the list when the map is listed; a map that isn't (0) keeps the
                // size entered for it in the Project Manager
                var newSize = Helper.Getmapsizefrommissionpath(p.MpMissionPath);
                if (newSize > 0 && p.MapSize != newSize)
                {
                    p.MapSize = newSize;
                    anyChanges = true;
                }
 
                // --- Ensure ProjectName ---
                if (string.IsNullOrWhiteSpace(p.ProjectName))
                {
                    p.ProjectName = Path.GetFileNameWithoutExtension(p.MpMissionPath);
                    anyChanges = true;
                }

                // --- If not fixable, clear active project ---
                if (!canFix && _store.ActiveProject == p.ProjectName)
                {
                    Console.WriteLine($"[INFO] Clearing active project: {p.ProjectName}");
                    _store.ActiveProject = string.Empty;
                    anyChanges = true;
                }
            }

            if (anyChanges)
            {
                Save();
            }
        }
        public void Save()
        {
            var path = Path.Combine(_projectsFolder, ProjectsFileName);
            var json = JsonSerializer.Serialize(_store, new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            // Write to a temp file and swap it in, so a crash mid-write can't leave a half-written file
            string tempPath = path + ".tmp";
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, path, overwrite: true);
            Console.WriteLine($"[INFO] Saved Project json.");
        }
        private void SortProjects()
        {
            var sorted = _store.Projects.OrderBy(p => p.ProjectName).ToList();

            _store.Projects.RaiseListChangedEvents = false;
            _store.Projects.Clear();
            foreach (var project in sorted)
                _store.Projects.Add(project);
            _store.Projects.RaiseListChangedEvents = true;
            _store.Projects.ResetBindings();
        }

        public void SetExternalFiles()
        {
            Console.WriteLine("[Project Manager] Checking External Data Files");
            checkMapSizes();
        }
        private void checkMapSizes()
        {
            string filePath = "Data\\MapSizes.txt";

            // Ensure the directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            List<string> fileMapSizes = new List<string>();

            if (File.Exists(filePath))
            {
                fileMapSizes = File.ReadAllLines(filePath).ToList();
            }

            // Add any missing entries from the static list
            bool updated = false;
            foreach (string slot in MapSizes)
            {
                if (!fileMapSizes.Contains(slot))
                {
                    fileMapSizes.Add(slot);
                    updated = true;
                }
            }

            // If there were updates, write back to the file
            if (updated || !File.Exists(filePath))
            {
                File.WriteAllLines(filePath, fileMapSizes);
            }
        }
        static List<string> MapSizes = new List<string>()
        {
            "chernarusplus:15360",
            "chernarusplusgloom:15360",
            "banov:15360",
            "namalsk:12800",
            "enoch:12800",
            "enochgloom:12800",
            "takistanplus:12800",
            "esseker:12800",
            "deerisle:16384",
            "rostow:14336",
            "iztek:8192",
            "valning:10240",
            "pripyat:20480",
            "yiprit:20480",
            "barrington:10240",
            "vela:10240",
            "chiemsee:10240",
            "melkart:20480",
            "thezone:20480",
            "capare:20480",
            "nhchernobyl:20480",
            "NukeZZonE:15360",
            "lux:15360",
            "vis_island:20480",
            "bearisland:10240",
            "fogfall:20480",
            "swansisland:2048",
            "anastara:10240",
            "alteria:8192",
            "bitterroot:12288",
            "sakhal:15360",
            "arsteinen:15360",
            "raman:32768",
            "NorthTakistan:12288",
            "GreenCounty:10240",
            "hashima:5120",
            "Deadfall:10240",
            "pnw:10240"
        };
    }
}

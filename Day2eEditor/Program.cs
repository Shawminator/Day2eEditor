
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;

namespace Day2eEditor
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // The editor and its plugins open Data\, MapAddons\, Plugins\ and Projects\ by relative path.
            // Run from the exe's folder so those resolve the same however the editor was started
            // (shortcut "Start in", another folder's command line, etc.)
            string startFolder = Environment.CurrentDirectory;
            Environment.CurrentDirectory = AppContext.BaseDirectory;

            ApplicationConfiguration.Initialize();
            // Before any window is made: the start-up message boxes below are WinForms windows, and the mode
            // can't be changed once one exists
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            // DayZ config files always use '.' decimals; don't let the PC's regional settings change how numbers are read or written
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            Thread.CurrentThread.CurrentUICulture = CultureInfo.InvariantCulture;

            //Register updatemanager
            var updateManager = new UpdateManager();
            try
            {
                // Offline is fine: the editor starts with what it has, without a pop-up.
                var updateResult = Task.Run(() => updateManager.CheckAndUpdateAsync()).GetAwaiter().GetResult();
                if (updateResult.MissingRuntime is int runtime)
                {
                    string url = UpdateCheckResult.RuntimeDownloadUrl(runtime);
                    var answer = DarkMessageBox.Show(
                        $"A new version of Day2eEditor is available, but it needs the .NET {runtime} Desktop Runtime, which isn't installed on this PC.\n\n" +
                        $"Install \".NET Desktop Runtime {runtime}\" (Windows x64) from:\n{url}\n\n" +
                        "Then restart the editor and it will update. Until then, this version keeps working as it is.\n\n" +
                        "Open the download page now?",
                        "Update needs .NET " + runtime, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (answer == DialogResult.Yes)
                    {
                        try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
                        catch (Exception ex) { Console.WriteLine($"Could not open {url}: {ex.Message}"); }
                    }
                }
                if (updateResult.Errors.Count > 0)
                    DarkMessageBox.Show("Some updates could not be installed:\n\n" + string.Join("\n\n", updateResult.Errors),
                                    "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                DarkMessageBox.Show($"Update failed:\n{ex.Message}", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Never leave the Projects window without a manifest, whatever happened above.
            try { AppServices.GetRequired<Manifest>(); }
            catch (InvalidOperationException) { AppServices.Register(new Manifest()); }
            AppServices.Register(updateManager);
            AppServices.Register<IPluginInstaller>(updateManager);

           

            // Register fileService
            AppServices.Register(new FileService());

            //Register projectmanager
            var projectManager = new ProjectManager("Projects");
            AppServices.Register(projectManager);
            projectManager.SetExternalFiles();
            projectManager.Load();
            if (projectManager.LoadError != null)
            {
                DarkMessageBox.Show(projectManager.LoadError, "Projects", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Register upload tracker
            // Keep the tracker next to the exe, so it doesn't depend on the folder the app was started from
            string trackerPath = Path.Combine(AppContext.BaseDirectory, "pendingUploads.json");
            string oldTrackerPath = Path.Combine(startFolder, "pendingUploads.json");
            if (!File.Exists(trackerPath) && File.Exists(oldTrackerPath))
            {
                try { File.Copy(oldTrackerPath, trackerPath); }
                catch (Exception ex) { Console.WriteLine($"[UploadTracker] Could not move {oldTrackerPath}: {ex.Message}"); }
            }

            var uploadTracker = new UploadTrackerService(trackerPath);
            uploadTracker.InitializeProjects(projectManager.Projects);
            AppServices.Register(uploadTracker);
            if (uploadTracker.LoadError != null)
            {
                DarkMessageBox.Show(uploadTracker.LoadError, "Upload Tracker", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            string activeProject = projectManager.CurrentProject == null
                ? "Active Project : None Selected"
                : $"Active Project : {projectManager.CurrentProject.ProjectName}";

            Console.WriteLine(activeProject);

            //Register Filetransfermanager
            var fileTransfer = new FileTransferManager();
            AppServices.Register<IFileTransferService>(fileTransfer);

            // EconomyManager
            Console.WriteLine("[Load] Loading Economy Manager");
            var economyManager = new EconomyManager();
            economyManager.SetExternalFiles();
            AppServices.Register(economyManager);
            if (projectManager.CurrentProject != null)
            {
                economyManager.SetProject(projectManager.CurrentProject);
                if (economyManager.HasErrors)
                {
                    // Show the problems but keep starting: the Economy window won't open until they are fixed,
                    // and the File Manager / Projects windows are how they get fixed (re-download, switch project)
                    var errorForm = new ErrorDialog("EconomyManager Errors", economyManager.Errors)
                    {
                        StartPosition = FormStartPosition.CenterScreen
                    };
                    errorForm.ShowDialog();
                }
            }
            // Visual styles, text rendering and the DPI mode are set at the top
            Application.Run(new Form1(activeProject));
        }
    }
}
using Day2eEditor;
using System.Windows.Forms;

namespace DayZFileManagerPlugin
{
    public partial class DayZFileManagerForm : Form
    {
        private IPluginForm _plugin;
        private readonly ProjectManager _projectManager;
        private readonly UploadTrackerService _uploadTrackerService;


        private static readonly Color UploadRowColor =
            Color.FromArgb(225, 245, 234);   // Soft green

        private static readonly Color RemoveRowColor =
            Color.FromArgb(252, 228, 228);   // Soft red/pink

        private static readonly Color DownloadRowColor =
            Color.FromArgb(215, 230, 252);   // Soft blue

        private static readonly Color ConflictRowColor =
            Color.FromArgb(255, 222, 140);   // Amber

        // FTP servers often round times to whole seconds
        private static readonly TimeSpan TimeTolerance = TimeSpan.FromSeconds(2);

        private static Color GetRowColor(PendingServerAction action) => action switch
        {
            PendingServerAction.Upload => UploadRowColor,
            PendingServerAction.Download => DownloadRowColor,
            PendingServerAction.Conflict => ConflictRowColor,
            _ => RemoveRowColor
        };


        public DayZFileManagerForm(IPluginForm plugin)
        {
            InitializeComponent();
            _plugin = plugin;
            _projectManager = AppServices.GetRequired<ProjectManager>();
            _uploadTrackerService = AppServices.GetRequired<UploadTrackerService>();
            menuStrip1.RenderMode = ToolStripRenderMode.Professional;
            menuStrip1.Renderer =
                new ToolStripProfessionalRenderer(new DarkColorTable());

            menuStrip1.ForeColor = SystemColors.Control;
            ConfigurePendingListView();
        }
        private void ConfigurePendingListView()
        {
            pendingListView.View = View.Details;
            pendingListView.CheckBoxes = true;
            pendingListView.FullRowSelect = true;
            pendingListView.HideSelection = false;
            pendingListView.MultiSelect = true;
            pendingListView.GridLines = false;

            pendingListView.Columns.Clear();
            pendingListView.Columns.Add("Action", 80);
            pendingListView.Columns.Add("File", 180);
            pendingListView.Columns.Add("Relative Path", 350);
            pendingListView.Columns.Add("Last Saved", 150);
        }
        private void DayZFileManagerForm_Load(object sender, EventArgs e)
        {
            PopulatePendingListView();
        }
        public void PopulatePendingListView(List<SyncItem> syncItems = null)
        {
            pendingListView.BeginUpdate();
            pendingListView.Items.Clear();

            var project = _projectManager.CurrentProject;
            var pendingFiles = _uploadTrackerService.GetFilesForProject(project.ProjectName);

            

            if (syncItems != null)
            {
                foreach (var item in syncItems)
                {
                    string relativePath = string.IsNullOrEmpty(item.LocalPath)
                        ? item.RelativePath
                        : Path.GetRelativePath(project.ProjectRoot, item.LocalPath);

                    var listItem = new ListViewItem(item.Action.ToString())
                    {
                        Tag = item,
                        Checked = false
                    };

                    // Server-only files have no local timestamp, so show the server's
                    var modified = item.Action == PendingServerAction.Download ? item.RemoteModified : item.LocalModified;

                    listItem.SubItems.Add(Path.GetFileName(item.RelativePath));
                    listItem.SubItems.Add(relativePath);
                    listItem.SubItems.Add(modified.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
                    listItem.ForeColor = GetRowColor(item.Action);
                    pendingListView.Items.Add(listItem);
                }
            }
            else
            {
                if (pendingFiles == null || pendingFiles.Count == 0)
                {
                    pendingListView.EndUpdate();
                    return;
                }
                foreach (var item in pendingFiles)
                {
                    string relativePath;

                    try
                    {
                        relativePath = Path.GetRelativePath(
                            project.ProjectRoot,
                            item.FullPath);
                    }
                    catch
                    {
                        relativePath = item.FullPath;
                    }
                    var listItem = new ListViewItem(item.Action.ToString())
                    {
                        Tag = item,
                        Checked = false
                    };

                    listItem.SubItems.Add(item.FileName);
                    listItem.SubItems.Add(relativePath);
                    listItem.SubItems.Add(item.LastSavedAt.ToString("yyyy-MM-dd HH:mm"));
                    listItem.ForeColor = GetRowColor(item.Action);

                    pendingListView.Items.Add(listItem);

                }
            }

            pendingListView.EndUpdate();
        }
        private void uploadAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProcessRows(pendingListView.Items.Cast<ListViewItem>().ToList());
        }
        private void uploadCheckedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pendingListView.CheckedItems.Count == 0)
            {
                MessageBox.Show(
                    "No files selected.",
                    "Upload",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            ProcessRows(pendingListView.CheckedItems.Cast<ListViewItem>().ToList());
        }
        // Upload all and Upload checked share this, so both handle every action the same way
        private void ProcessRows(List<ListViewItem> rows)
        {
            var ftp = AppServices.GetRequired<IFileTransferService>();
            var project = _projectManager.CurrentProject;

            foreach (ListViewItem row in rows)
            {
                string localPath;
                string remotePath;
                PendingServerAction action;
                string displayName;

                if (row.Tag is PendingUploadFile pending)
                {
                    localPath = pending.FullPath;
                    remotePath = GetRemotePathFor(project, localPath);
                    action = pending.Action;
                    displayName = pending.FileName;
                }
                else if (row.Tag is SyncItem syncitem)
                {
                    localPath = syncitem.LocalPath;
                    remotePath = !string.IsNullOrEmpty(syncitem.RemotePath)
                        ? syncitem.RemotePath
                        : GetRemotePathFor(project, localPath);
                    action = syncitem.Action;
                    displayName = Path.GetFileName(syncitem.RelativePath);
                }
                else
                {
                    continue;
                }

                try
                {
                    // Check the server first, and ask the user when something needs their decision
                    Cursor.Current = Cursors.WaitCursor;
                    var decision = CheckBeforeTransfer(ftp, project, localPath, remotePath, displayName, ref action);
                    Cursor.Current = Cursors.Default;

                    if (decision == TransferDecision.CancelAll)
                        break;

                    if (decision == TransferDecision.Skip)
                        continue;

                    if (decision == TransferDecision.Proceed)
                    {
                        Cursor.Current = Cursors.WaitCursor;
                        switch (action)
                        {
                            case PendingServerAction.Upload:
                                ftp.Upload(project.ServerSettings, localPath, remotePath);
                                Console.WriteLine($"UPLOAD OK: {displayName}");
                                // Read the time back rather than assume it: not every server accepts a set modified time
                                var uploaded = ftp.GetFileInfo(project.ServerSettings, remotePath);
                                _uploadTrackerService.SetLastSyncedServerTime(project.ProjectName, localPath,
                                    uploaded?.Modified ?? File.GetLastWriteTimeUtc(localPath));
                                break;

                            case PendingServerAction.Remove:
                                ftp.Delete(project.ServerSettings, remotePath);
                                Console.WriteLine($"DELETE OK: {displayName}");
                                _uploadTrackerService.ForgetServerTime(project.ProjectName, localPath);
                                break;

                            case PendingServerAction.Download:
                                ftp.Download(project.ServerSettings, remotePath, localPath);
                                Console.WriteLine($"DOWNLOADED OK: {displayName}");
                                // The download gives the local file the server's time
                                _uploadTrackerService.SetLastSyncedServerTime(project.ProjectName, localPath,
                                    File.GetLastWriteTimeUtc(localPath));
                                break;
                        }
                        Cursor.Current = Cursors.Default;
                    }

                    // Remove from tracker after success
                    _uploadTrackerService.MarkUploaded(project.ProjectName, localPath);

                    row.Remove();
                }
                catch (Exception ex)
                {
                    Cursor.Current = Cursors.Default;
                    Console.WriteLine($"[FAIL] {action}: {displayName} - {ex.Message}");
                    MessageBox.Show(
                        $"Failed:\n{displayName}\n\n{ex.Message}",
                        "Transfer Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        private enum TransferDecision
        {
            Proceed,    // Carry out the (possibly changed) action
            Done,       // Nothing left to do; take the file off the list
            Skip,       // Leave the file on the list
            CancelAll   // Stop processing the remaining files
        }

        private TransferDecision CheckBeforeTransfer(
            IFileTransferService ftp,
            Project project,
            string localPath,
            string remotePath,
            string displayName,
            ref PendingServerAction action)
        {
            switch (action)
            {
                case PendingServerAction.Upload:
                    {
                        if (!File.Exists(localPath))
                        {
                            Cursor.Current = Cursors.Default;
                            var answer = MessageBox.Show(
                                $"{displayName} no longer exists on your PC, so it can't be uploaded.\n\n{localPath}\n\nTake it off the list?",
                                "File Missing",
                                MessageBoxButtons.YesNoCancel,
                                MessageBoxIcon.Warning);

                            return answer switch
                            {
                                DialogResult.Yes => TransferDecision.Done,
                                DialogResult.Cancel => TransferDecision.CancelAll,
                                _ => TransferDecision.Skip
                            };
                        }

                        var remote = ftp.GetFileInfo(project.ServerSettings, remotePath);
                        var lastSynced = _uploadTrackerService.GetLastSyncedServerTime(project.ProjectName, localPath);

                        if (remote == null)
                        {
                            if (lastSynced == null)
                                return TransferDecision.Proceed;   // A new file

                            // It was on the server when we last synced, so someone has deleted it there since
                            Cursor.Current = Cursors.Default;
                            var answer = MessageBox.Show(
                                $"{displayName} has been deleted from the server since you last synced it.\n\n" +
                                "Upload your copy anyway?\n\n" +
                                "Yes: upload it\nNo: skip it for now\nCancel: stop",
                                "Deleted On Server",
                                MessageBoxButtons.YesNoCancel,
                                MessageBoxIcon.Warning);

                            return answer switch
                            {
                                DialogResult.Yes => TransferDecision.Proceed,
                                DialogResult.Cancel => TransferDecision.CancelAll,
                                _ => TransferDecision.Skip
                            };
                        }

                        if (ServerChangedSinceSync(remote, lastSynced, File.GetLastWriteTimeUtc(localPath)))
                        {
                            return ResolveConflict(ftp, project, localPath, remotePath, remote, displayName,
                                $"{displayName} has been changed on the server since you last synced it. " +
                                "Uploading your copy would replace the server's changes. Compare them and choose which copy to keep.",
                                ref action);
                        }

                        return TransferDecision.Proceed;
                    }

                case PendingServerAction.Remove:
                    {
                        // Already gone from the server, so there's nothing to delete
                        var remote = ftp.GetFileInfo(project.ServerSettings, remotePath);
                        if (remote == null)
                        {
                            Console.WriteLine($"ALREADY REMOVED: {displayName}");
                            _uploadTrackerService.ForgetServerTime(project.ProjectName, localPath);
                            return TransferDecision.Done;
                        }

                        // Deleting would throw away changes someone made on the server since our last sync
                        var lastSynced = _uploadTrackerService.GetLastSyncedServerTime(project.ProjectName, localPath);
                        if (lastSynced != null && (remote.Modified - lastSynced.Value).Duration() > TimeTolerance)
                        {
                            Cursor.Current = Cursors.Default;
                            var answer = MessageBox.Show(
                                $"{displayName} has been changed on the server since you last synced it " +
                                $"(server copy changed {remote.Modified.ToLocalTime():yyyy-MM-dd HH:mm}).\n\n" +
                                "Delete it from the server anyway?\n\n" +
                                "Yes: delete it\nNo: skip it for now\nCancel: stop",
                                "Changed On Server",
                                MessageBoxButtons.YesNoCancel,
                                MessageBoxIcon.Warning);

                            return answer switch
                            {
                                DialogResult.Yes => TransferDecision.Proceed,
                                DialogResult.Cancel => TransferDecision.CancelAll,
                                _ => TransferDecision.Skip
                            };
                        }

                        return TransferDecision.Proceed;
                    }

                case PendingServerAction.Download:
                    {
                        // Downloading over a file that's waiting to upload would lose the local changes
                        var tracked = _uploadTrackerService.FindFile(project.ProjectName, localPath);
                        if (tracked?.Action == PendingServerAction.Upload && File.Exists(localPath))
                        {
                            var remote = ftp.GetFileInfo(project.ServerSettings, remotePath);
                            if (remote == null)
                                return TransferDecision.Skip;

                            return ResolveConflict(ftp, project, localPath, remotePath, remote, displayName,
                                $"{displayName} has changes on your PC that haven't been uploaded, and the server has a different copy. " +
                                "Downloading would replace your changes. Compare them and choose which copy to keep.",
                                ref action);
                        }

                        return TransferDecision.Proceed;
                    }

                case PendingServerAction.Conflict:
                    {
                        var remote = ftp.GetFileInfo(project.ServerSettings, remotePath);
                        if (remote == null)
                        {
                            // The server copy has gone since the check, so ours just needs uploading
                            action = PendingServerAction.Upload;
                            return TransferDecision.Proceed;
                        }

                        return ResolveConflict(ftp, project, localPath, remotePath, remote, displayName,
                            $"{displayName} was changed both on your PC (not uploaded yet) and on the server. " +
                            "Compare them and choose which copy to keep.",
                            ref action);
                    }
            }

            return TransferDecision.Proceed;
        }

        private TransferDecision ResolveConflict(
            IFileTransferService ftp,
            Project project,
            string localPath,
            string remotePath,
            RemoteItem remote,
            string displayName,
            string reason,
            ref PendingServerAction action)
        {
            string tempDir = Path.Combine(Path.GetTempPath(), "Day2eEditor", "compare");
            Directory.CreateDirectory(tempDir);
            string serverCopy = Path.Combine(tempDir, $"{Guid.NewGuid():N}_{Path.GetFileName(localPath)}");

            try
            {
                ftp.Download(project.ServerSettings, remotePath, serverCopy);

                // Same contents means only the times differ: line the local time up with the
                // server's so the file stops being flagged, and there's nothing to transfer
                if (FilesAreIdentical(localPath, serverCopy))
                {
                    File.SetLastWriteTimeUtc(localPath, remote.Modified);
                    _uploadTrackerService.SetLastSyncedServerTime(project.ProjectName, localPath, remote.Modified);
                    Console.WriteLine($"SAME ON BOTH SIDES: {displayName}");
                    return TransferDecision.Done;
                }

                Cursor.Current = Cursors.Default;
                using var dialog = new FileConflictForm(displayName, reason, localPath, serverCopy, remote.Modified);
                dialog.ShowDialog(this);

                switch (dialog.Choice)
                {
                    case ConflictChoice.KeepLocal:
                        action = PendingServerAction.Upload;
                        return TransferDecision.Proceed;

                    case ConflictChoice.UseServer:
                        // The server copy is already downloaded (with the server's time), so put it in place
                        Directory.CreateDirectory(Path.GetDirectoryName(localPath)!);
                        File.Move(serverCopy, localPath, overwrite: true);
                        _uploadTrackerService.SetLastSyncedServerTime(project.ProjectName, localPath, remote.Modified);
                        Console.WriteLine($"USED SERVER COPY: {displayName}");
                        return TransferDecision.Done;

                    case ConflictChoice.CancelAll:
                        return TransferDecision.CancelAll;

                    default:
                        return TransferDecision.Skip;
                }
            }
            finally
            {
                if (File.Exists(serverCopy))
                    File.Delete(serverCopy);
            }
        }

        // With a recorded server time, any difference from it means the server copy was changed
        // since we last synced. Without one (files never synced through the editor) fall back to
        // "the server copy is newer than ours".
        private static bool ServerChangedSinceSync(RemoteItem remote, DateTime? lastSyncedServerTime, DateTime localModifiedUtc)
        {
            if (lastSyncedServerTime != null)
                return (remote.Modified - lastSyncedServerTime.Value).Duration() > TimeTolerance;

            return remote.Modified - localModifiedUtc > TimeTolerance;
        }

        private static bool FilesAreIdentical(string first, string second)
        {
            var a = new FileInfo(first);
            var b = new FileInfo(second);
            if (a.Length != b.Length)
                return false;

            return File.ReadAllBytes(first).AsSpan().SequenceEqual(File.ReadAllBytes(second));
        }

        // The server check only compares files, so use the tracker to spot files that were
        // deleted on purpose and files that changed on both sides
        private void ApplyTrackerToSyncItems(Project project, List<SyncItem> items)
        {
            foreach (var item in items)
            {
                if (string.IsNullOrEmpty(item.LocalPath))
                    continue;

                // Ours looks newer, but the server copy has also changed since we last synced it
                if (item.Action == PendingServerAction.Upload && !string.IsNullOrEmpty(item.RemotePath))
                {
                    var lastSynced = _uploadTrackerService.GetLastSyncedServerTime(project.ProjectName, item.LocalPath);
                    if (lastSynced != null && (item.RemoteModified - lastSynced.Value).Duration() > TimeTolerance)
                        item.Action = PendingServerAction.Conflict;
                    continue;
                }

                if (item.Action != PendingServerAction.Download)
                    continue;

                var tracked = _uploadTrackerService.FindFile(project.ProjectName, item.LocalPath);
                if (tracked == null)
                    continue;

                bool existsLocally = File.Exists(item.LocalPath);

                if (!existsLocally && tracked.Action == PendingServerAction.Remove)
                {
                    item.Action = PendingServerAction.Remove;
                    item.LocalModified = tracked.LastSavedAt.ToUniversalTime();
                }
                else if (existsLocally && tracked.Action == PendingServerAction.Upload)
                {
                    item.Action = PendingServerAction.Conflict;
                }
            }
        }
        private static string GetRemotePathFor(Project project, string localPath)
        {
            string relativePath = Path.GetRelativePath(project.ProjectRoot, localPath);
            return CombineRemote(project.ServerSettings.RootPath, relativePath);
        }
        // The attachment dump written by the Economy Manager's dump script into the profile
        // folder ($profile:\UniversalAttachments.json); the Economy Manager reads it from there.
        private const string AttachmentDumpFile = "UniversalAttachments.json";

        // Remote servers (Linux especially) need '/' separators, which Path.Combine doesn't give on Windows
        private static string CombineRemote(string root, params string[] parts)
        {
            string path = (root ?? string.Empty).Replace("\\", "/").TrimEnd('/');
            foreach (string part in parts)
            {
                string cleaned = part.Replace("\\", "/").Trim('/');
                if (cleaned.Length > 0)
                    path += "/" + cleaned;
            }
            return path;
        }
        private void ShowTransferError(string action, Exception ex)
        {
            Console.WriteLine($"[FAIL] {action}: {ex.Message}");
            MessageBox.Show(
                $"{action} failed:\n\n{ex.Message}",
                "File Transfer",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        private void TestConnectionButton_Click(object sender, EventArgs e)
        {

            var ftp = AppServices.GetRequired<IFileTransferService>();

            bool ok = ftp.TestConnection(_projectManager.CurrentProject.ServerSettings);
            if (ok)
            {
                MessageBox.Show(
                    "Connection successful.",
                    "File Transfer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Connection failed.",
                    "File Transfer",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void SelectRootDieButton_Click(object sender, EventArgs e)
        {
            NewProjectFTP ftpproject = new NewProjectFTP();
            DialogResult result = ftpproject.ShowDialog();
            if (result == DialogResult.OK)
            {
                string serverroot = ftpproject.MpMissionDirectory;
                _projectManager.CurrentProject.ServerSettings.RootPath = serverroot;
                _projectManager.Save();
            }
        }
        private void DownloadAllButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "This will remove ALL local files in the selected profile and mission folders.\n\nDo you want to continue?",
                "Confirm Download",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            var ftp = AppServices.GetRequired<IFileTransferService>();
            string profileDir = _projectManager.CurrentProject.ProfileName;
            string mpMissionDirectory = _projectManager.CurrentProject.MpMissionPath;

            string mpMissionPath = Path.GetFileName(mpMissionDirectory);
            string profile = Path.GetFileName(profileDir);

            string localProfilePath = Path.Combine(_projectManager.CurrentProject.ProjectRoot, profile);
            string localMissionPath = Path.Combine(_projectManager.CurrentProject.ProjectRoot, "mpmissions", mpMissionPath);

            string remoteProfilePath = CombineRemote(_projectManager.CurrentProject.ServerSettings.RootPath, profile);
            string remoteMissionPath = CombineRemote(_projectManager.CurrentProject.ServerSettings.RootPath, "mpmissions", mpMissionPath);

            // Download into temporary folders first and only replace the local files once both
            // downloads succeeded, so a failed transfer can't leave the project empty
            string tempProfilePath = localProfilePath + ".download";
            string tempMissionPath = localMissionPath + ".download";

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                DeleteIfExists(tempProfilePath);
                DeleteIfExists(tempMissionPath);

                ftp.DownloadDirectory(_projectManager.CurrentProject.ServerSettings, remoteProfilePath, tempProfilePath);
                ftp.DownloadDirectory(_projectManager.CurrentProject.ServerSettings, remoteMissionPath, tempMissionPath);

                // Every downloaded file now matches the server, so remember the server's time for
                // each one (the download gave them the server's times)
                var syncedTimes = CollectFileTimes(tempProfilePath, localProfilePath)
                    .Concat(CollectFileTimes(tempMissionPath, localMissionPath))
                    .ToList();

                Helper.ClearDirectory(localProfilePath, AttachmentDumpFile, "map_output.txt");
                Helper.ClearDirectory(localMissionPath);

                MoveDirectoryContents(tempProfilePath, localProfilePath);
                MoveDirectoryContents(tempMissionPath, localMissionPath);

                var project = _projectManager.CurrentProject;
                _uploadTrackerService.SetLastSyncedServerTimes(project.ProjectName, syncedTimes);

                // Local edits in these folders were just replaced by the server's files
                _uploadTrackerService.MarkUploadedUnder(project.ProjectName, localProfilePath);
                _uploadTrackerService.MarkUploadedUnder(project.ProjectName, localMissionPath);
                PopulatePendingListView();
            }
            catch (Exception ex)
            {
                ShowTransferError("Download all", ex);
                return;
            }
            finally
            {
                DeleteIfExists(tempProfilePath);
                DeleteIfExists(tempMissionPath);
                Cursor.Current = Cursors.Default;
            }

            AppServices.GetRequired<EconomyManager>().SetProject(_projectManager.CurrentProject);
        }
        private static void DeleteIfExists(string directory)
        {
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
        }
        // Each file under source, as the path it will have under destination, with its time
        private static IEnumerable<(string FilePath, DateTime ServerModifiedUtc)> CollectFileTimes(string source, string destination)
        {
            if (!Directory.Exists(source))
                return Enumerable.Empty<(string, DateTime)>();

            return Directory.EnumerateFiles(source, "*", SearchOption.AllDirectories)
                .Select(f => (Path.Combine(destination, Path.GetRelativePath(source, f)), File.GetLastWriteTimeUtc(f)))
                .ToList();
        }
        private static void MoveDirectoryContents(string source, string destination)
        {
            Directory.CreateDirectory(destination);

            foreach (string file in Directory.GetFiles(source))
                File.Move(file, Path.Combine(destination, Path.GetFileName(file)), overwrite: true);

            foreach (string dir in Directory.GetDirectories(source))
                MoveDirectoryContents(dir, Path.Combine(destination, Path.GetFileName(dir)));
        }
        private void pendingListView_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            bool anyChecked = pendingListView.CheckedItems.Count > 0;

            uploadAllToolStripMenuItem.Enabled = !anyChecked;
        }
        private void uploadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool noitems = pendingListView.Items.Count == 0;
            if (noitems)
            {
                uploadAllToolStripMenuItem.Enabled = !noitems;
                uploadCheckedToolStripMenuItem.Enabled = !noitems;
            }

        }
        private void button1_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "This will Download and Overwrite any Map_out.txt thats it currently in the profile dir.\n\nDo you want to continue?",
                "Confirm Download",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            var ftp = AppServices.GetRequired<IFileTransferService>();
            string profileDir = _projectManager.CurrentProject.ProfileName;
            string profile = Path.GetFileName(profileDir);
            string localProfilePath = Path.Combine(_projectManager.CurrentProject.ProjectRoot, profile);
            string localmapoutputpath = Path.Combine(localProfilePath, "map_output.txt");
            string remotemapoutputpath = CombineRemote(_projectManager.CurrentProject.ServerSettings.RootPath, profile, "map_output.txt");

            try
            {
                ftp.Download(_projectManager.CurrentProject.ServerSettings, remotemapoutputpath, localmapoutputpath);
            }
            catch (Exception ex)
            {
                ShowTransferError("Downloading map_output.txt", ex);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                $"This will overwrite any {AttachmentDumpFile} that's currently in the profile folder.\n\nDo you want to continue?",
                "Confirm Download",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            var ftp = AppServices.GetRequired<IFileTransferService>();
            string profileDir = _projectManager.CurrentProject.ProfileName;
            string profile = Path.GetFileName(profileDir);
            string localProfilePath = Path.Combine(_projectManager.CurrentProject.ProjectRoot, profile);
            string localDumpPath = Path.Combine(localProfilePath, AttachmentDumpFile);
            string remoteDumpPath = CombineRemote(_projectManager.CurrentProject.ServerSettings.RootPath, profile, AttachmentDumpFile);

            try
            {
                ftp.Download(_projectManager.CurrentProject.ServerSettings, remoteDumpPath, localDumpPath);
            }
            catch (Exception ex)
            {
                ShowTransferError($"Downloading {AttachmentDumpFile}", ex);
            }
        }
        private void pendingListView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void button3_Click(object sender, EventArgs e)
        {
            var project = _projectManager.CurrentProject;
            foreach (ListViewItem row in pendingListView.Items)
            {
                if (row.Tag is not PendingUploadFile pending)
                    continue;

                // Remove from tracker after success
                _uploadTrackerService.MarkUploaded(
                     project.ProjectName,
                     pending.FullPath);

                row.Remove();
            }
        }
        private void connectionToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void checkForChangesOnServerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var ftp = AppServices.GetRequired<IFileTransferService>();
            string profileDir = _projectManager.CurrentProject.ProfileName;
            string mpMissionDirectory = _projectManager.CurrentProject.MpMissionPath;

            string mpMissionPath = Path.GetFileName(mpMissionDirectory);
            string profile = Path.GetFileName(profileDir);

            string localProfilePath = Path.Combine(_projectManager.CurrentProject.ProjectRoot, profile);
            string localMissionPath = Path.Combine(_projectManager.CurrentProject.ProjectRoot, "mpmissions", mpMissionPath);

            string remoteProfilePath = CombineRemote(_projectManager.CurrentProject.ServerSettings.RootPath, profile);
            string remoteMissionPath = CombineRemote(_projectManager.CurrentProject.ServerSettings.RootPath, "mpmissions", mpMissionPath);

            List<SyncItem> filechanges;
            try
            {
                filechanges = ftp.CheckForChanges(_projectManager.CurrentProject.ServerSettings, remoteProfilePath, localProfilePath);
                filechanges.AddRange(ftp.CheckForChanges(_projectManager.CurrentProject.ServerSettings, remoteMissionPath, localMissionPath));
            }
            catch (Exception ex)
            {
                ShowTransferError("Checking for changes", ex);
                return;
            }

            ApplyTrackerToSyncItems(_projectManager.CurrentProject, filechanges);
            PopulatePendingListView(filechanges);

        }
    }
    public class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => Color.FromArgb(30, 30, 30);
        public override Color MenuStripGradientEnd => Color.FromArgb(30, 30, 30);
        public override Color MenuItemPressedGradientBegin => Color.RoyalBlue;
        public override Color MenuItemPressedGradientEnd => Color.RoyalBlue;
        public override Color MenuItemSelected => Color.FromArgb(60, 63, 65);
        public override Color MenuItemBorder => Color.FromArgb(60, 63, 65);

        public override Color ToolStripDropDownBackground => Color.FromArgb(40, 40, 40);
    }

    [PluginInfo("DayZ File Manager", "DayZFileManagerPlugin", "DayZFileManagerPlugin.DayZFileManager.png")]
    public class PluginDayZFileManager : IPluginForm, IDisposable
    {
        private bool disposed = false;

        public string pluginIdentifier => "DayZFileManagerPlugin";
        public string pluginName => "DayZ File Manager";

        public Form GetForm()
        {
            return new DayZFileManagerForm(this);
        }
        public override string ToString()
        {
            return pluginName;
        }

        public void Dispose()
        {
            if (!disposed)
            {
                // Dispose any resources (e.g., file handles, etc.)
                disposed = true;
            }
        }
    }
}

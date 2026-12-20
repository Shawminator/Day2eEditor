using Day2eEditor;
using System.Diagnostics;
using System.Windows.Forms;

namespace ProjectsPlugin
{

    public partial class ProjectForm : Form
    {
        private IPluginForm _plugin;
        private Manifest _manifest;
        private ProjectManager _ProjectManager;
        private ListViewItem _clickedItem;
        private string appDirectory;
        public ProjectForm(IPluginForm plugin)
        {
            InitializeComponent();
            _plugin = plugin;
            _manifest = AppServices.GetRequired<Manifest>();
            _ProjectManager = AppServices.GetRequired<ProjectManager>();
            AutoScaleMode = AutoScaleMode.Dpi;
        }

        private void ProjectForm_Load(object sender, EventArgs e)
        {
            appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (_manifest.Plugins != null)
            {
                foreach (var plugin in _manifest.Plugins)
                {
                    ListViewItem item = new ListViewItem();
                    item.Text = plugin.Name;
                    item.Tag = plugin;
                    if (AppServices.GetRequired<List<PluginEntry>>().FirstOrDefault(x => x.Identifier == plugin.Name) != null)
                        item.SubItems.Add("Installed");
                    PluginLB.Items.Add(item);
                }
            }
            if (_manifest.MapAddons != null)
            {
                foreach (var mapaddon in _manifest.MapAddons)
                {
                    string imagePath = Path.Combine(appDirectory, "MapAddons", mapaddon.MapInfo.MapPng);
                    string XYZPath = Path.Combine(appDirectory, "MapAddons", mapaddon.MapInfo.MapXYZ);
                    ListViewItem item = new ListViewItem();
                    item.Text = mapaddon.Name;
                    item.Tag = mapaddon;
                    if (File.Exists(imagePath) && File.Exists(XYZPath))
                        item.SubItems.Add("Installed");
                    MapAddonsLB.Items.Add(item);
                }
            }

            ProtocolCB.DataSource = new[]
            {
                new EnumItem<TransferProtocol> { Value = TransferProtocol.Ftp,  Text = "FTP" },
                new EnumItem<TransferProtocol> { Value = TransferProtocol.Ftps, Text = "FTPS (FTP over TLS)" },
                new EnumItem<TransferProtocol> { Value = TransferProtocol.Sftp, Text = "SFTP (SSH)" }
            };

            ProtocolCB.DisplayMember = "Text";
            ProtocolCB.ValueMember = "Value";

            ProjectTypeComboBox.SelectedIndex = 0;

            listBoxProjects.DataSource = _ProjectManager.Projects;
            listBoxProjects.Invalidate();
            listBoxProjects.SelectedItem = _ProjectManager.CurrentProject;
        }

        private void ProjectForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_plugin is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private async void downloadAndInstallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var item = _clickedItem;
            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            // async void: anything thrown here would crash the editor, so report failures instead
            try
            {
                if (item?.Tag is PluginInfo plugin)
                {
                    await AppServices.GetRequired<IPluginInstaller>().DownloadNewPluginAsync(plugin);
                    this.Cursor = Cursors.Default;
                    DarkMessageBox.Show($"{plugin.Name} Downloaded.", "Plugin Download", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MarkInstalled(item);
                }
                else if (item?.Tag is MapAddonInfo mapaddoninfo)
                {
                    await AppServices.GetRequired<IPluginInstaller>().DownloadMapAddonAsync(mapaddoninfo);
                    this.Cursor = Cursors.Default;
                    DarkMessageBox.Show($"{mapaddoninfo.Name} Downloaded.", "MapAddon Download", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MarkInstalled(item);
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.Show($"Download failed:\n\n{ex.Message}", "Download Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
        private static void MarkInstalled(ListViewItem item)
        {
            if (item.SubItems.Count < 2)
                item.SubItems.Add("Installed");
        }
        private static void MarkNotInstalled(ListViewItem item)
        {
            if (item.SubItems.Count > 1)
                item.SubItems.RemoveAt(1);
        }
        private void removeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_clickedItem?.Tag is PluginInfo plugin)
            {
                var result = DarkMessageBox.Show($"Are you sure you want to remove {plugin.Name}?\nIt will be deleted on next application start.",
                                             "Confirm Removal",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    MarkNotInstalled(_clickedItem);

                    string pluginPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins", $"{plugin.Name}.dll");
                    string deleteMarkerPath = pluginPath + ".delete";

                    try
                    {
                        if (!File.Exists(pluginPath) && File.Exists(deleteMarkerPath))
                        {
                            DarkMessageBox.Show($"{plugin.Name} is already marked for deletion. It will be removed on next start.", "Marked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _clickedItem = null;
                            return;
                        }
                        // overwrite: a marker left from an earlier removal that couldn't be deleted yet
                        File.Move(pluginPath, deleteMarkerPath, overwrite: true);
                        DarkMessageBox.Show($"{plugin.Name} marked for deletion. It will be removed on next start.", "Marked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        DarkMessageBox.Show($"Failed to mark plugin for deletion: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    _clickedItem = null;
                }
            }
            else if (_clickedItem?.Tag is MapAddonInfo mapaddoninfo)
            {
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string imagePath = Path.Combine(appDirectory, "MapAddons", mapaddoninfo.MapInfo.MapPng);
                string xyzPath = Path.Combine(appDirectory, "MapAddons", mapaddoninfo.MapInfo.MapXYZ);

                // Names differ in case between the manifest and projects (sakhal_map.png vs sakhal_Map.png)
                var usedBy = _ProjectManager.Projects
                    .Where(p => string.Equals(p.MapPath, mapaddoninfo.MapInfo.MapPng, StringComparison.OrdinalIgnoreCase))
                    .Select(p => p.ProjectName)
                    .ToList();

                if (usedBy.Count > 0)
                {
                    var result = DarkMessageBox.Show($"{mapaddoninfo.Name} is used by: {string.Join(", ", usedBy)}.\nAre you sure you want to remove it?",
                                                 "Confirm Removal",
                                                 MessageBoxButtons.YesNo,
                                                 MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                }

                try
                {
                    File.Delete(imagePath);
                    File.Delete(xyzPath);
                    MarkNotInstalled(_clickedItem);
                }
                catch (Exception ex)
                {
                    // Usually the map is open in a map view; it can be removed once that is closed
                    DarkMessageBox.Show($"{mapaddoninfo.Name} could not be removed:\n\n{ex.Message}\n\nClose any map views using it and try again.",
                        "Remove MapAddon", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void PluginLB_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            if (PluginLB.Visible)
            {
                var item = PluginLB.GetItemAt(e.X, e.Y);

                if (item == null)
                    return;

                _clickedItem = item;

                if (_clickedItem.Text == "ProjectsPlugin" ||
                    _clickedItem.Text == "EconomyPlugin" ||
                    _clickedItem.Text == "DayZFileManagerPlugin")
                {
                    return;
                }

                PluginCM.Show(PluginLB, e.Location);
            }
            else if (MapAddonsLB.Visible)
            {
                var item = MapAddonsLB.GetItemAt(e.X, e.Y);

                if (item == null)
                    return;

                _clickedItem = item;

                PluginCM.Show(MapAddonsLB, e.Location);
            }
        }
        private void ProjectTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string projecttype = ProjectTypeComboBox.GetItemText(ProjectTypeComboBox.SelectedItem);         
            if (projecttype == "Create Blank")
            {
                ProjectNameLabel.Visible = true;
                ProjectNameTB.Visible = true;

                SelectProjectFolderlabel.Visible = true;
                SelectProjectFolderlabel.Text = "Select Project Folder";
                ProjectFolderTB.Visible = true;
                ProjectFolderTB.ReadOnly = true;
                ProjectFolderTB.Text = "";
                SelectProjectFolderbutton.Visible = true;

                ProfileFolderNamelabel.Visible = true;
                ProfileFolderNamelabel.Text = "Profile Folder Name";
                ProjectProfileTB.Visible = true;
                ProjectProfileTB.Text = "Profiles";
                ProjectProfileTB.ReadOnly = false;
                selectProfilefolderNamebutton.Visible = false;

                MissionFoldertoUselabel.Visible = true;
                MissionFoldertoUselabel.Text = "Mission Folder to use";
                ProjectMissionFolderTB.Visible = true;
                ProjectMissionFolderTB.Text = "dayzOffline.chernarusplus";
                ProjectMissionFolderTB.ReadOnly = false;
                MissionFoldertoUsebutton.Visible = false;
            }
            else if (projecttype == "Create Project to Existing Project Files")
            {
                ProjectNameLabel.Visible = true;
                ProjectNameTB.Visible = true;

                SelectProjectFolderlabel.Visible = true;
                SelectProjectFolderlabel.Text = "Project Folder";
                ProjectFolderTB.Visible = true;
                ProjectFolderTB.ReadOnly = true;
                ProjectFolderTB.Text = "Will Be Auto populated....";
                SelectProjectFolderbutton.Visible = false;

                ProfileFolderNamelabel.Visible = true;
                ProfileFolderNamelabel.Text = "Profile Path";
                ProjectProfileTB.Visible = true;
                ProjectProfileTB.Text = " <Full Path to Profiles Required> Select using the button to my right";
                ProjectProfileTB.ReadOnly = true;
                selectProfilefolderNamebutton.Visible = true;

                MissionFoldertoUselabel.Visible = true;
                MissionFoldertoUselabel.Text = "Mission Path";
                ProjectMissionFolderTB.Visible = true;
                ProjectMissionFolderTB.Text = " <Full Path to Missions folder Required> Select using the button to my right";
                ProjectMissionFolderTB.ReadOnly = true;
                MissionFoldertoUsebutton.Visible = true;

            }
        }
        private void CreateProjectbutton_Click(object sender, EventArgs e)
        {
            string projecttype = ProjectTypeComboBox.GetItemText(ProjectTypeComboBox.SelectedItem);
            if (projecttype == "Create Blank")
            {
                string ProjectFolder = ProjectFolderTB.Text;
                string ProjectName = ProjectNameTB.Text.Trim();
                if (ProjectFolder == "" || ProjectName == "")
                {
                    DarkMessageBox.Show("Please select both a Project name and a directory where to save it.");
                    return;
                }
                if (!CheckNewProjectName(ProjectName, usedAsFolder: true))
                    return;

                if (ProjectProfileTB.Text.Trim() == "" || ProjectMissionFolderTB.Text.Trim() == "")
                {
                    DarkMessageBox.Show("Please select both a Profile name and an exact mpmission name.");
                    return;
                }
                Directory.CreateDirectory(Path.Combine(ProjectFolder, ProjectName));

                string missionsfolder = ProjectMissionFolderTB.Text.Trim();
                string profilefolder = ProjectProfileTB.Text.Trim();
                string mpmissionpath = Path.GetFileName(missionsfolder);
                string PmissionFolder = Path.Combine(ProjectFolder, ProjectName, "mpmissions", Path.GetFileName(missionsfolder));
                string Pprofilefolder = Path.Combine(ProjectFolder, ProjectName, profilefolder);

                Directory.CreateDirectory(PmissionFolder);
                Directory.CreateDirectory(Pprofilefolder);

                Project project = new Project();
                project.AddNames(ProjectName);
                project.MapSize = Helper.Getmapsizefrommissionpath(mpmissionpath);
                project.MpMissionPath = mpmissionpath;
                project.MapPath = GetMapPathFor(mpmissionpath);
                project.ProfileName = profilefolder;
                project.ProjectRoot = Path.Combine(ProjectFolder, ProjectName);
                AddNewProject(project);
            }
            else if (projecttype == "Create Project to Existing Project Files")
            {
                // The project folder may not have been worked out yet if the folders were picked in a different order
                UpdateExistingProjectFolder(showMismatch: false);

                string ProjectPath = ProjectFolderTB.Text;
                string ProjectName = ProjectNameTB.Text.Trim();
                if (ProjectName == "")
                {
                    DarkMessageBox.Show("Please select a Project name.");
                    return;
                }
                if (!CheckNewProjectName(ProjectName, usedAsFolder: false))
                    return;
                string missionsfolder = ProjectMissionFolderTB.Text;

                // The text boxes start out holding placeholder text, so make sure real folders were picked
                if (!Directory.Exists(ProjectProfileTB.Text) || !Directory.Exists(missionsfolder))
                {
                    DarkMessageBox.Show("Please select both the profile folder and the mission folder using the buttons.");
                    return;
                }
                if (!Directory.Exists(ProjectPath))
                {
                    DarkMessageBox.Show("The project folder could not be worked out. The mission folder must be inside an \"mpmissions\" folder, " +
                                    "and the profile folder must be in the same server folder as that \"mpmissions\" folder.");
                    return;
                }

                string profilefolder = Path.GetFileName(ProjectProfileTB.Text.TrimEnd('\\', '/'));
                string mpmissionpath = Path.GetFileName(missionsfolder.TrimEnd('\\', '/'));

                Project project = new Project();
                project.AddNames(ProjectName);
                project.MapSize = Helper.Getmapsizefrommissionpath(mpmissionpath);
                project.MpMissionPath = mpmissionpath;
                project.MapPath = GetMapPathFor(mpmissionpath);
                project.ProfileName = profilefolder;
                project.ProjectRoot = ProjectPath;
                if (!AddNewProject(project))
                    return;
                DarkMessageBox.Show("Project created, select the project from the list and load....");
            }
        }
        // Refuses names already used by a project, and names that can't be a folder name
        private bool CheckNewProjectName(string projectName, bool usedAsFolder)
        {
            if (_ProjectManager.ProjectExists(projectName))
            {
                DarkMessageBox.Show($"A project called {projectName} already exists. Please choose another name.",
                    "Create Project", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (usedAsFolder && projectName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                DarkMessageBox.Show("The project name is used as a folder name, so it can't contain any of these: \\ / : * ? \" < > |",
                    "Create Project", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
        private bool AddNewProject(Project project)
        {
            if (!_ProjectManager.AddProject(project))
            {
                DarkMessageBox.Show($"A project called {project.ProjectName} already exists. Please choose another name.",
                    "Create Project", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (project.MapSize == 0)
                Console.WriteLine($"[WARN] {Helper.GetMapNameFromMissionPath(project.MpMissionPath)} isn't in Data\\MapSizes.txt; set the map size for {project.ProjectName} in the Project Manager.");

            CheckMapanddownload(project);
            listBoxProjects.SelectedItem = project;
            return true;
        }
        // The map image name for a mission. Uses the manifest's spelling when it has that map,
        // as some addons use "_map.png" and others "_Map.png"
        private string GetMapPathFor(string mpmissionpath)
        {
            string mapPath = Helper.GetMapNameFromMissionPath(mpmissionpath).ToLower() + "_Map.png";

            var addon = _manifest.MapAddons?.FirstOrDefault(x =>
                string.Equals(x.MapInfo.MapPng, mapPath, StringComparison.OrdinalIgnoreCase));

            return addon?.MapInfo.MapPng ?? mapPath;
        }
        private async void CheckMapanddownload(Project project)
        {
            MapAddonInfo? mapaddon = _manifest.MapAddons?.FirstOrDefault(x =>
                string.Equals(x.MapInfo.MapPng, project.MapPath, StringComparison.OrdinalIgnoreCase));
            if (mapaddon == null)
                return;

            string imagePath = Path.Combine(appDirectory, "MapAddons", mapaddon.MapInfo.MapPng);
            string XYZPath = Path.Combine(appDirectory, "MapAddons", mapaddon.MapInfo.MapXYZ);
            if (File.Exists(imagePath) && File.Exists(XYZPath))
                return;

            // async void: a failed download must be reported, not allowed to crash the editor
            try
            {
                await AppServices.GetRequired<IPluginInstaller>().DownloadMapAddonAsync(mapaddon);

                var addonItem = MapAddonsLB.Items.Cast<ListViewItem>().FirstOrDefault(x => x.Tag == mapaddon);
                if (addonItem != null)
                    MarkInstalled(addonItem);
            }
            catch (Exception ex)
            {
                DarkMessageBox.Show($"The map for this project could not be downloaded:\n\n{ex.Message}\n\nYou can install it later from the Map Addons list.",
                    "MapAddon Download", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SelectProjectFolderbutton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fb = new FolderBrowserDialog();
            if (fb.ShowDialog() == DialogResult.OK)
            {
                ProjectFolderTB.Text = fb.SelectedPath;
            }
            else
                ProjectFolderTB.Text = "";
        }
        private void selectProfilefolderNamebutton_Click(object sender, EventArgs e)
        {
            Form owner = Form.ActiveForm ?? Application.OpenForms[0];
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select the profile folder";
                dialog.UseDescriptionForTitle = true; // Optional, makes dialog title better
                DialogResult result = dialog.ShowDialog(owner);

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    ProjectProfileTB.Text = dialog.SelectedPath;
                    UpdateExistingProjectFolder(showMismatch: true);
                }
            }
        }
        private void MissionFoldertoUsebutton_Click(object sender, EventArgs e)
        {
            using var fb = new FolderBrowserDialog
            {
                Description = "Select the mission folder (inside mpmissions)",
                UseDescriptionForTitle = true
            };
            if (fb.ShowDialog() == DialogResult.OK)
            {
                ProjectMissionFolderTB.Text = fb.SelectedPath;
                UpdateExistingProjectFolder(showMismatch: true);
            }
        }
        // Works out the server folder from the chosen profile and mission folders, whichever was picked
        // first: <server>\<profile> and <server>\mpmissions\<mission>. Only says something once both are set.
        private void UpdateExistingProjectFolder(bool showMismatch)
        {
            const string NotWorkedOut = "Will Be Auto populated....";

            string missionPath = ProjectMissionFolderTB.Text.Trim().TrimEnd('\\', '/');
            string profilePath = ProjectProfileTB.Text.Trim().TrimEnd('\\', '/');

            if (!Directory.Exists(missionPath) || !Directory.Exists(profilePath))
            {
                ProjectFolderTB.Text = NotWorkedOut;
                return;
            }

            var missionParent = Directory.GetParent(missionPath);
            var missionServer = missionParent?.Parent;
            var profileServer = Directory.GetParent(profilePath);

            if (missionParent == null || !string.Equals(missionParent.Name, "mpmissions", StringComparison.OrdinalIgnoreCase))
            {
                ProjectFolderTB.Text = NotWorkedOut;
                if (showMismatch)
                    DarkMessageBox.Show("The mission folder must be inside a folder called \"mpmissions\", e.g. ...\\mpmissions\\dayzOffline.chernarusplus.",
                        "Mission Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (missionServer != null && profileServer != null &&
                string.Equals(missionServer.FullName, profileServer.FullName, StringComparison.OrdinalIgnoreCase))
            {
                ProjectFolderTB.Text = missionServer.FullName;
                return;
            }

            ProjectFolderTB.Text = NotWorkedOut;
            if (showMismatch)
                DarkMessageBox.Show("The profile folder and the mpmissions folder don't seem to be in the same server folder. Check you have selected the correct folders.",
                    "Project Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        private void listBoxProjects_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                int index = listBoxProjects.IndexFromPoint(e.Location);
                if (index != ListBox.NoMatches)
                {
                    listBoxProjects.SelectedIndex = index; // Select the item
                    var project = listBoxProjects.Items[index] as Project;

                    // Now project is your clicked item
                    ProjectsCM.Show(Cursor.Position); // Or e.Location relative to form
                }
            }
        }
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var selected = listBoxProjects.SelectedItem as Project;
            if (selected == null)
                return;

            if (_ProjectManager.CurrentProject?.ProjectName == selected.ProjectName)
            {
                // Already active, do nothing
                DarkMessageBox.Show($"{selected.ProjectName} is already the active project.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _ProjectManager.SetCurrentProject(selected);
            UpdateEditLock(selected);
            DarkMessageBox.Show($"{selected.ProjectName} is now the active project.");

            AppServices.GetRequired<IHostShell>().SetStatusText($"Active Project:{selected.ProjectName}");
        }
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {

            var selected = listBoxProjects.SelectedItem as Project;
            if (selected != null)
            {
                string missionDir = Path.Combine(selected.ProjectRoot, "mpmissions", selected.MpMissionPath);
                string profileDir = Path.Combine(selected.ProjectRoot, selected.ProfileName);

                DialogResult result = DarkMessageBox.Show($"Yes will remove the project and delete its mission and profile folders:\n{missionDir}\n{profileDir}\n\nNo will only remove the project from the editor\nCancel will return with no changes", "Delete All Files.....", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {

                    bool filesDeleted = false;
                    if (DarkMessageBox.Show("Double checking you want to remove all files\nselecting no will still remove the project from the editor but keep all files in the project folder\nAre you sure you want to do this?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        filesDeleted = true;
                        // Only delete the folders the project owns. For a project made from existing files,
                        // ProjectRoot is the user's real server folder and must never be wiped.
                        try
                        {
                            if (Directory.Exists(missionDir))
                                Directory.Delete(missionDir, true);
                            if (Directory.Exists(profileDir))
                                Directory.Delete(profileDir, true);

                            string mpmissionsDir = Path.Combine(selected.ProjectRoot, "mpmissions");
                            if (Directory.Exists(mpmissionsDir) && !Directory.EnumerateFileSystemEntries(mpmissionsDir).Any())
                                Directory.Delete(mpmissionsDir);
                            if (Directory.Exists(selected.ProjectRoot) && !Directory.EnumerateFileSystemEntries(selected.ProjectRoot).Any())
                                Directory.Delete(selected.ProjectRoot);
                        }
                        catch (Exception ex)
                        {
                            filesDeleted = false;
                            DarkMessageBox.Show($"Some project files could not be deleted:\n\n{ex.Message}", "Delete Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    RemoveProject(selected);
                    DarkMessageBox.Show(filesDeleted ? "Project and files Removed...." : "Project Removed. Its files were kept....",
                        "Done", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (result == DialogResult.No)
                {
                    RemoveProject(selected);
                    DarkMessageBox.Show("Project Removed....", "Done", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }
        }
        private void RemoveProject(Project project)
        {
            bool wasActive = _ProjectManager.CurrentProject == project;

            AppServices.GetRequired<UploadTrackerService>().RemoveProject(project.ProjectName);
            _ProjectManager.RemoveProject(project);
            groupBox2.Visible = false;

            // Only the active project changes the status bar; removing another project leaves it alone
            if (wasActive)
                AppServices.GetRequired<IHostShell>().SetStatusText($"Active Project:None Selected");
        }
        private void listBoxProjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxProjects.SelectedItems.Count < 1) return;
            if (listBoxProjects.SelectedItem is not Project p) return;
            groupBox2.Visible = true;
            UpdateEditLock(p);

            p.ServerSettings ??= new ProjectServerSettings();
            EditProjectNameTB.Text = p.ProjectName;
            EditProjectRootTB.Text = p.ProjectRoot;
            EditProfilePathTB.Text = p.ProfileName;
            EditMissionPathTB.Text = p.MpMissionPath;
            EditMapPathTB.Text = p.MapPath;
            // A value outside the box's range (e.g. from a hand-edited projects.json) would throw
            EditMapSizeNUD.Value = Clamp(EditMapSizeNUD, p.MapSize);
            ProtocolCB.SelectedValue = p.ServerSettings.Protocol;
            HostTB.Text = p.ServerSettings.Host;
            PortNUD.Value = p.ServerSettings.Port > 0
                ? Clamp(PortNUD, p.ServerSettings.Port)
                : DefaultPort(p.ServerSettings.Protocol);
            UsernameTB.Text = p.ServerSettings.Username;
            PasswordTB.Text = Helper.DecryptPassword(p.ServerSettings.EncryptedPassword);
            ServerRootTN.Text = p.ServerSettings.RootPath;
        }
        // The active project's folders are in use, so they can't be edited until another project is active
        private void UpdateEditLock(Project p)
        {
            bool isActive = p == _ProjectManager.CurrentProject;
            EditProjectRootTB.Enabled = !isActive;
            EditProfilePathTB.Enabled = !isActive;
            EditMissionPathTB.Enabled = !isActive;
        }
        private static decimal Clamp(NumericUpDown box, decimal value) =>
            Math.Min(box.Maximum, Math.Max(box.Minimum, value));
        private static int DefaultPort(TransferProtocol protocol) =>
            protocol == TransferProtocol.Sftp ? 22 : 21;
        private void ProtocolCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Switch between the standard ports when changing protocol, but leave a custom port alone
            if (ProtocolCB.SelectedValue is not TransferProtocol protocol)
                return;

            if (PortNUD.Value == 0 || PortNUD.Value == 21 || PortNUD.Value == 22)
                PortNUD.Value = DefaultPort(protocol);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBoxProjects.SelectedItem is not Project p)
                return;

            // Read everything first: renaming re-sorts the list, which can move the selection
            string newName = EditProjectNameTB.Text.Trim();
            string projectRoot = EditProjectRootTB.Text;
            string profileName = EditProfilePathTB.Text;
            string missionPath = EditMissionPathTB.Text;
            string mapPath = EditMapPathTB.Text;
            int mapSize = (int)EditMapSizeNUD.Value;
            var protocol = ProtocolCB.SelectedValue is TransferProtocol selectedProtocol ? selectedProtocol : TransferProtocol.Ftp;
            int port = (int)PortNUD.Value;
            string host = HostTB.Text;
            string username = UsernameTB.Text;
            string password = PasswordTB.Text;
            string serverRoot = ServerRootTN.Text;

            // Renaming goes through ProjectManager so the active project and pending uploads follow the new name
            if (!_ProjectManager.RenameProject(p, newName))
            {
                DarkMessageBox.Show($"A project called {newName} already exists.", "Rename", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_ProjectManager.CurrentProject == p)
                AppServices.GetRequired<IHostShell>().SetStatusText($"Active Project:{p.ProjectName}");

            p.ProjectRoot = projectRoot;
            p.ProfileName = profileName;
            p.MpMissionPath = missionPath;
            p.MapPath = mapPath;
            p.MapSize = mapSize;
            // Update the existing settings rather than replacing them, so fields this form
            // doesn't edit (such as PassiveMode) are kept
            p.ServerSettings ??= new ProjectServerSettings();
            p.ServerSettings.Protocol = protocol;
            p.ServerSettings.Port = port;
            p.ServerSettings.Host = host;
            p.ServerSettings.Username = username;
            p.ServerSettings.EncryptedPassword = Helper.EncryptPassword(password);
            p.ServerSettings.RootPath = serverRoot;
            _ProjectManager.Save();

            // Keep the saved project selected, so the boxes and the highlighted project agree
            listBoxProjects.SelectedItem = p;
            listBoxProjects.Invalidate();
            DarkMessageBox.Show("Projects Json has now been saved.");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            MapAddonsLB.Visible = false;
            PluginLB.Visible = true;
            button1.Enabled = false;
            button3.Enabled = true;
            button4.Visible = false;
            button5.Visible = false;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            MapAddonsLB.Visible = true;
            PluginLB.Visible = false;
            button1.Enabled = true;
            button3.Enabled = false;
            button4.Visible = true;
            button5.Visible = true;
        }
        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        // Both map buttons work on the active project's map; returns null (after telling the user) if there isn't one
        private Project? GetActiveProjectForMap(string action)
        {
            var project = _ProjectManager.CurrentProject;
            if (project == null)
            {
                DarkMessageBox.Show($"Set a project as active first: {action} uses the active project's map.",
                    "No Active Project", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            if (string.IsNullOrWhiteSpace(project.MapPath))
            {
                DarkMessageBox.Show("The active project has no map file name set. Set its Map Path first.",
                    "No Map Path", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return project;
        }
        private void button4_Click(object sender, EventArgs e)
        {
            var project = GetActiveProjectForMap("creating the XYZ");
            if (project == null)
                return;

            string sourcefile = Path.Combine(project.ProjectRoot, project.ProfileName, "map_output.txt");
            if (!File.Exists(sourcefile))
            {
                DarkMessageBox.Show($"map_output.txt wasn't found for {project.ProjectName}:\n\n{sourcefile}\n\n" +
                                "Download it from the server with the DayZ File Manager first.",
                    "Create XYZ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                string outputFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MapAddons", project.MapPath + ".xyz");
                Directory.CreateDirectory(Path.GetDirectoryName(outputFile)!);
                MapData.CreateNewData(sourcefile, outputFile);

                Cursor.Current = Cursors.Default;
                DarkMessageBox.Show(
                        "XYZ Converted successfully.",
                        "Import Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                DarkMessageBox.Show($"The XYZ could not be created from map_output.txt:\n\n{ex.Message}",
                    "Create XYZ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            var project = GetActiveProjectForMap("importing a map");
            if (project == null)
                return;

            using OpenFileDialog openFile = new OpenFileDialog();

            openFile.Title = "Please select the map you wish to import";
            openFile.Filter = "PNG Images (*.png)|*.png";
            openFile.DefaultExt = "png";
            openFile.CheckFileExists = true;
            openFile.Multiselect = false;

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                string mapFile = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "MapAddons",
                    project.MapPath);

                try
                {
                    // Ensure destination directory exists
                    string? directory = Path.GetDirectoryName(mapFile);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }

                    // Copy the selected PNG to the destination
                    File.Copy(openFile.FileName, mapFile, overwrite: true);
                }
                catch (Exception ex)
                {
                    // Usually the map is open in a map view
                    DarkMessageBox.Show($"The map could not be imported:\n\n{ex.Message}\n\nClose any map views using it and try again.",
                        "Import Map", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DarkMessageBox.Show(
                    "Map imported successfully.",
                    "Import Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }


        public bool isPasswordVisible = false;
        private void button6_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            button6.Text = isPasswordVisible ? "👁": "🙈" ;
            PasswordTB.UseSystemPasswordChar = !isPasswordVisible;
        }
    }
    public sealed class EnumItem<T>
    {
        public T Value { get; init; }
        public string Text { get; init; } = string.Empty;
    }


    [PluginInfo("Project Manager", "ProjectsPlugin", "ProjectsPlugin.Projects.png")]
    public class PluginProject : IPluginForm, IDisposable
    {
        private bool disposed = false;

        public string pluginIdentifier => "ProjectsPlugin";
        public string pluginName => "Project Manager";

        public Form GetForm()
        {
            return new ProjectForm(this);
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

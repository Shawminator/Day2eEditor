using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Day2eEditor
{
    public partial class Form1 : Form, IHostShell
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr GetConsoleWindow();

        [DllImport("user32.dll")]
        static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
        const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("user32.dll")]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        const int GWL_EXSTYLE = -20;
        const int WS_EX_CLIENTEDGE = 0x200;
        const uint SWP_NOSIZE_NOMOVE_NOZORDER_FRAMECHANGED = 0x0001 | 0x0002 | 0x0004 | 0x0020;

        /// <summary>Width of the plugin strip down the left edge when the launcher is closed.</summary>
        const int RailWidth = 44;
        const string AppTitle = "Day2eEditor by Shawminator";

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ChangeToolstrip
        {
            get => toolStripStatusLabel1.Text;
            set { toolStripStatusLabel1.Text = value; }
        }

        const int SW_HIDE = 0;
        const int SW_SHOW = 5;

        private List<PluginEntry> pluginEntries = new();
        private bool hidden;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;  // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }
        public Form1(string activeProject)
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();

            // The area plugins open in is the form's MdiClient, which the designer doesn't show
            foreach (var mdiClient in Controls.OfType<MdiClient>())
                mdiClient.BackColor = Color.FromArgb(32, 32, 32);

            statusStrip1.Renderer = new NoBorderRenderer();
            // Every right-click menu in the editor and its plugins is drawn dark (menus that set their own renderer keep it)
            ToolStripManager.Renderer = DarkTheme.MenuRenderer;
            slidePanel.Width = RailWidth;
            ShowLauncher(false);
            hidden = true;
            ChangeToolstrip = activeProject;
            Version? version = Assembly.GetEntryAssembly()?.GetName().Version;
            VersionStatusL.Text = version == null ? "" : $"·  v{version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";
            VersionStatusL.Visible = version != null;
            UpdatePluginCountStatus();
            AppServices.Register<IHostShell>(this);
        }

        public void SetStatusText(string text) => ChangeToolstrip = text;

        public void SetContextText(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => SetContextText(text));
                return;
            }
            ContextStatusL.Text = "·  " + text;
            ContextStatusL.Visible = !string.IsNullOrWhiteSpace(text);
        }

        private void UpdatePluginCountStatus()
        {
            int count = pluginEntries.Count;
            PluginsStatusL.Text = $"·  {count} plugin{(count == 1 ? "" : "s")} loaded";
        }

        // Dark Windows title bar (Windows 10 2004 and later; ignored elsewhere)
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int dark = 1;
            _ = DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));

            // Drop the sunken 3D border Windows draws round the plugin area
            foreach (var mdiClient in Controls.OfType<MdiClient>())
            {
                int style = GetWindowLong(mdiClient.Handle, GWL_EXSTYLE);
                SetWindowLong(mdiClient.Handle, GWL_EXSTYLE, style & ~WS_EX_CLIENTEDGE);
                SetWindowPos(mdiClient.Handle, IntPtr.Zero, 0, 0, 0, 0, SWP_NOSIZE_NOMOVE_NOZORDER_FRAMECHANGED);
            }
        }

        /// <summary>Shows or hides the launcher's heading, close button and plugin list.</summary>
        private void ShowLauncher(bool show)
        {
            listView1.Visible = show;
            PluginsTitle.Visible = show;
            HidePBox.Visible = show;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            var settings = SettingsManager.Load();

            if (settings != null)
            {
                this.StartPosition = FormStartPosition.Manual;
                // Never start minimised, and only use the saved position if it is still on a screen
                this.WindowState = settings.FormState == FormWindowState.Minimized ? FormWindowState.Normal : settings.FormState;
                var savedBounds = new Rectangle(settings.FormLocation, settings.FormSize);
                if (settings.FormSize.Width > 0 && settings.FormSize.Height > 0 &&
                    Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(savedBounds)))
                {
                    this.Location = settings.FormLocation;
                    this.Size = settings.FormSize;
                }
                else
                {
                    // The start position has already been applied by the time Load runs
                    CenterToScreen();
                }
                ShowConsoleCB.Checked = settings.ShowConsole;
            }
            // Load the plugins now as well as when the launcher opens, so the status bar's count is right from the start
            LoadPlugins();
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            var settings = new AppSettings
            {
                FormState = this.WindowState,
                FormLocation = this.WindowState == FormWindowState.Normal ? this.Location : this.RestoreBounds.Location,
                FormSize = this.WindowState == FormWindowState.Normal ? this.Size : this.RestoreBounds.Size,
                ShowConsole = ShowConsoleCB.Checked
            };

            SettingsManager.Save(settings);
        }
        private void ShowConsoleCB_CheckedChanged(object sender, EventArgs e)
        {
            HideConsole(ShowConsoleCB.Checked);
        }
        private void HideConsole(bool Hide)
        {
            IntPtr handle = GetConsoleWindow();
            if (Hide)
                ShowWindow(handle, SW_SHOW);
            else
            {
                ShowWindow(handle, SW_HIDE);
            }
        }

        private static readonly Dictionary<string, int> PluginPriority =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { "ProjectsPlugin", 0 },
                { "DayZFileManagerPlugin", 1 },
                { "EconomyPlugin", 2 }
            };


        private void LoadPlugins()
        {
            pluginEntries.Clear();

            string pluginPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Plugins");
            if (!Directory.Exists(pluginPath))
            {
                Directory.CreateDirectory(pluginPath);
                return;
            }

            List<PluginEntry> entries = new();

            foreach (var dll in Directory.GetFiles(pluginPath, "*.dll"))
            {
                try
                {
                    var asm = Assembly.LoadFrom(dll);
                    var types = asm.GetTypes()
                        .Where(t => typeof(IPluginForm).IsAssignableFrom(t)
                                    && !t.IsInterface
                                    && !t.IsAbstract);

                    foreach (var type in types)
                    {
                        var pluginInfo = type.GetCustomAttribute<PluginInfoAttribute>();
                        if (pluginInfo == null)
                            continue;

                        entries.Add(new PluginEntry
                        {
                            Name = pluginInfo.Name,
                            Identifier = pluginInfo.Identifier,
                            PluginType = type,
                            Icon = LoadPluginIcon(type),
                        });
                    }
                }
                catch (Exception ex)
                {
                    // Console rather than Debug, so it shows in a release build
                    var error = ex is ReflectionTypeLoadException rtle && rtle.LoaderExceptions.FirstOrDefault(x => x != null) is Exception first ? first : ex;
                    Console.WriteLine($"[ERROR] Failed to load plugin {Path.GetFileName(dll)}: {error.Message}");
                }
            }

            pluginEntries = entries
                .OrderBy(p => PluginPriority.TryGetValue(p.Identifier, out var order)
                                ? order
                                : int.MaxValue)
                .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            AppServices.Register(pluginEntries);
            UpdatePluginCountStatus();
            Setlistbox();
        }

        private void Setlistbox()
        {
            List<PluginEntry> availbeentries = new List<PluginEntry>();
            availbeentries.Add(new PluginEntry { Name = "Donate", Identifier = "Donate", Icon = Loadicon("Day2eEditor.Paypal.png") });
            availbeentries.Add(new PluginEntry { Name = "Discord", Identifier = "Discord", Icon = Loadicon("Day2eEditor.Discord.png") });
            if (AppServices.GetRequired<ProjectManager>().CurrentProject != null)
            {
                availbeentries.AddRange(pluginEntries);
            }
            else
            {
                var projectsPlugin = pluginEntries.FirstOrDefault(x => x.Identifier == "ProjectsPlugin");
                if (projectsPlugin != null)
                    availbeentries.Add(projectsPlugin);
                else
                    Console.WriteLine("[ERROR] ProjectsPlugin.dll is missing or failed to load.");

            }

            listView1.Items.Clear();
            listView1.LargeImageList?.Dispose();
            var iconSize = new Size(150, 150);
            listView1.LargeImageList = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = iconSize
            };
            for (int i = 0; i < availbeentries.Count; i++)
            {

                var entry = availbeentries[i];
                // The image list may keep this bitmap until its handle exists, so don't dispose it here
                listView1.LargeImageList.Images.Add(ScaleIcon(entry.Icon ?? SystemIcons.Application.ToBitmap(), iconSize));

                var item = new ListViewItem(entry.Name, i)
                {
                    Tag = entry
                };
                item.ToolTipText = entry.Name;
                listView1.Items.Add(item);

            }

        }
        // The open launcher covers the whole window, so keep it the window's width when the window is
        // resized or maximised; otherwise icons end up off the edge or a gap is left at the side
        protected override void OnClientSizeChanged(EventArgs e)
        {
            base.OnClientSizeChanged(e);
            if (!hidden && slidePanel.Width != ClientSize.Width)
                slidePanel.Width = ClientSize.Width;
        }

        // The panel is only the strip's width while closed, narrower than the icon list, so anchoring
        // the list and the close button to its right edge squashes them. Place them from the panel's size.
        private void slidePanel_SizeChanged(object sender, EventArgs e)
        {
            int margin = LogicalToDeviceUnits(16);
            HidePBox.Left = Math.Max(PluginsTitle.Right, slidePanel.ClientSize.Width - HidePBox.Width - LogicalToDeviceUnits(12));
            listView1.Size = new Size(Math.Max(0, slidePanel.ClientSize.Width - listView1.Left - margin),
                                      Math.Max(0, slidePanel.ClientSize.Height - listView1.Top - margin));
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (hidden)
            {
                slidePanel.Width = ClientSize.Width;
                timer1.Stop();
                hidden = false;
                Refresh();
                ShowLauncher(true);
            }
            else
            {
                ShowLauncher(false);
                slidePanel.Width = RailWidth;
                timer1.Stop();
                hidden = true;
                Refresh();
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

            if (sender is Label)
            {
                Label pb = sender as Label;
                if (pb.Name == "HidePBox")
                {
                    //ToolStrip1.Visible = false;
                    if (!hidden)
                        timer1.Start();
                }
                else if (pb.Name == "Slidelabel")
                {
                    LoadPlugins();
                    timer1.Start();
                }
            }
            else if (sender is Panel)
            {
                Panel p = sender as Panel;
                if (p.Name == "slidePanel")
                {
                    LoadPlugins();
                    timer1.Start();
                }
            }
        }
        void OpenUrl(string url)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    Process.Start("xdg-open", url);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    Process.Start("open", url);
                }
            }
            catch (Exception ex)
            {
                // Optional: Log or show error
                Console.WriteLine("Could not open URL: " + ex.Message);
            }
        }
        private void listView1_MouseClick(object sender, MouseEventArgs e)
        {
            ListViewHitTestInfo info = listView1.HitTest(e.X, e.Y);
            ListViewItem clickedItem = info.Item;

            if (clickedItem != null)
            {
                var selectedEntry = clickedItem.Tag as PluginEntry;
                if (selectedEntry == null) return;

                switch (selectedEntry.Identifier)
                {
                    case "Donate":
                        OpenUrl("https://www.paypal.me/ADecadeOfdecay");
                        break;

                    case "Discord":
                        OpenUrl("https://discord.gg/5EHE49Kjsv");
                        break;

                    default:
                        var openForm = Application.OpenForms[selectedEntry.Identifier];
                        if (openForm != null)
                        {
                            openForm.WindowState = FormWindowState.Normal;
                            openForm.BringToFront();
                            openForm.Activate();
                        }
                        else
                        {
                            closeMdiChildren();

                            // A window that refused to close (unsaved changes it couldn't save) stays open,
                            // so don't open a second plugin on top of it
                            if (MdiChildren.Length > 0)
                            {
                                MdiChildren[0].Activate();
                                break;
                            }

                            // Instantiate the plugin only when needed. A plugin that throws while
                            // opening must not take the whole editor down with it.
                            try
                            {
                                if (Activator.CreateInstance(selectedEntry.PluginType) is IPluginForm plugin)
                                {
                                    var form = plugin.GetForm();
                                    form.MdiParent = this;
                                    form.Name = plugin.pluginIdentifier;
                                    // Fill the plugin area to the right of the strip
                                    var area = Controls.OfType<MdiClient>().First().ClientSize;
                                    form.Location = new Point(RailWidth, 0);
                                    form.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                                    form.Size = new Size(area.Width - RailWidth, area.Height);
                                    // The plugin's part of the status bar belongs to whichever plugin is open
                                    SetContextText("");
                                    form.FormClosed += (_, _) =>
                                    {
                                        if (MdiChildren.Length <= 1)
                                        {
                                            Text = AppTitle;
                                            SetContextText("");
                                        }
                                    };
                                    form.Show();

                                    Console.WriteLine($"[INFO] Loading {plugin.pluginName}...");
                                    Text = $"{AppTitle} - {plugin.pluginName}";
                                }
                                else
                                {
                                    MessageBoxAtCursor.Show("Warning",$"Failed to load plugin: {selectedEntry.Name}");
                                }
                            }
                            catch (Exception ex)
                            {
                                var error = ex is TargetInvocationException { InnerException: not null } ? ex.InnerException : ex;
                                Console.WriteLine($"[ERROR] Failed to open {selectedEntry.Name}: {error}");
                                DarkMessageBox.Show($"Failed to open {selectedEntry.Name}:\n\n{error.Message}", "Plugin Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        break;
                }

                timer1.Start();
            }
        }
        public static Image Loadicon(string name)
        {
            var assembly = System.Reflection.Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream(name);
            return LoadDetachedImage(stream);

        }
        public static Image LoadPluginIcon(Type pluginType)
        {
            var attr = pluginType.GetCustomAttribute<PluginInfoAttribute>();
            if (attr?.IconResourceName == null)
                return null;

            var assembly = pluginType.Assembly;
            using var stream = assembly.GetManifestResourceStream(attr.IconResourceName);
            return LoadDetachedImage(stream);
        }
        // GDI+ needs the source stream for an image's whole lifetime, so copy it into
        // a bitmap that doesn't depend on the stream before the stream is disposed
        private static Image LoadDetachedImage(Stream stream)
        {
            if (stream == null)
                return null;

            using var image = Image.FromStream(stream);
            var bitmap = new Bitmap(image.Width, image.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bitmap))
                g.DrawImage(image, 0, 0, image.Width, image.Height);
            KeyOutMagenta(bitmap);
            return bitmap;
        }
        // The launcher icons use a magenta background instead of real transparency, and the
        // curved edges have a few pixels that are only nearly magenta (254,0,254 and the like).
        // An exact transparent-colour key misses those, so they showed as a purple fringe.
        // Turn magenta and anything close to it fully transparent.
        private static void KeyOutMagenta(Bitmap bitmap)
        {
            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var data = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                int bytes = Math.Abs(data.Stride) * bitmap.Height;
                var pixels = new byte[bytes];
                Marshal.Copy(data.Scan0, pixels, 0, bytes);
                for (int i = 0; i < bytes; i += 4)
                {
                    byte b = pixels[i], g = pixels[i + 1], r = pixels[i + 2];
                    if (r >= 240 && b >= 240 && g <= 16)
                    {
                        pixels[i] = pixels[i + 1] = pixels[i + 2] = pixels[i + 3] = 0;
                    }
                }
                Marshal.Copy(pixels, 0, data.Scan0, bytes);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
        }
        // Shrink an icon to the launcher size with smooth edges, so the image list doesn't
        // have to scale it itself
        private static Image ScaleIcon(Image source, Size size)
        {
            var scaled = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(scaled);
            g.CompositingMode = CompositingMode.SourceCopy;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;
            using var attributes = new ImageAttributes();
            attributes.SetWrapMode(WrapMode.TileFlipXY);
            g.DrawImage(source, new Rectangle(Point.Empty, size), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
            return scaled;
        }
        /// <summary>Draws a tool or status strip without the light line along its edge.</summary>
        private sealed class NoBorderRenderer : ToolStripProfessionalRenderer
        {
            public NoBorderRenderer() { RoundedEdges = false; }
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { }
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using var brush = new SolidBrush(e.ToolStrip.BackColor);
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }

        private void closeMdiChildren()
        {
            foreach (var mdiChild in MdiChildren)
            {
                mdiChild.Close();  // Close the form
            }
        }
    }
}


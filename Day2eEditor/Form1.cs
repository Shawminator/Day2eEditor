using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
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

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ChangeToolstrip
        {
            get => toolStripStatusLabel1.Text;
            set { toolStripStatusLabel1.Text = value; }
        }

        const int SW_HIDE = 0;
        const int SW_SHOW = 5;

        private FormController controller;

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
            controller = new FormController(
                this,
                TitlePanel,
                ResizePanel,
                TitleLabel,
                label1,
                CloseButton,
                MinimiseButton
            );

            slidePanel.Width = 30;
            hidden = true;
            ChangeToolstrip = activeProject;
            AppServices.Register<IHostShell>(this);
        }

        public void SetStatusText(string text) => ChangeToolstrip = text;
        void listBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            ListBox lb = sender as ListBox;

            // Optional: Adjust horizontal scroll
            var CurrentItemWidth = (int)this.CreateGraphics().MeasureString(
                lb.Items[lb.Items.Count - 1].ToString(),
                lb.Font,
                TextRenderer.MeasureText(lb.Items[lb.Items.Count - 1].ToString(), new Font("Arial", 20.0F)).Width
            ).Width;
            lb.HorizontalExtent = CurrentItemWidth + 5;

            // Always draw background the same — no highlight
            e.Graphics.FillRectangle(new SolidBrush(SystemColors.ControlDarkDark), e.Bounds);

            // Always use same text color
            Brush textBrush = Brushes.White;

            // Draw centered text
            string itemText = lb.Items[e.Index].ToString();
            SizeF textSize = e.Graphics.MeasureString(itemText, e.Font);
            float x = e.Bounds.Left + (e.Bounds.Width - textSize.Width) / 2;
            float y = e.Bounds.Top + (e.Bounds.Height - textSize.Height) / 2;
            e.Graphics.DrawString(itemText, e.Font, textBrush, x, y);

            // Skip focus rectangle to avoid drawing dotted outline
            // e.DrawFocusRectangle(); // Commented out to remove any visual indication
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
                    Debug.WriteLine($"Failed to load plugin from {dll}: {ex.Message}");
                }
            }

            pluginEntries = entries
                .OrderBy(p => PluginPriority.TryGetValue(p.Identifier, out var order)
                                ? order
                                : int.MaxValue)
                .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            AppServices.Register(pluginEntries);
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
            listView1.LargeImageList = new ImageList();
            listView1.LargeImageList.ImageSize = new Size(150, 150);
            listView1.LargeImageList.TransparentColor = Color.Magenta;
            for (int i = 0; i < availbeentries.Count; i++)
            {

                var entry = availbeentries[i];
                listView1.LargeImageList.Images.Add(entry.Icon ?? SystemIcons.Application.ToBitmap());

                var item = new ListViewItem(entry.Name, i)
                {
                    Tag = entry
                };
                item.ToolTipText = entry.Name;
                listView1.Items.Add(item);

            }

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (hidden)
            {
                //slidePanel.Width = slidePanel.Width + 100;
                slidePanel.Width = Width;
                if (slidePanel.Width >= Width)
                {
                    timer1.Stop();
                    hidden = false;
                    Refresh();
                    listView1.Visible = true;
                }
            }
            else
            {
                listView1.Visible = false;
                //slidePanel.Width = slidePanel.Width - 100;
                slidePanel.Width = 30;
                if (slidePanel.Width <= 30)
                {
                    timer1.Stop();
                    slidePanel.Width = 30;
                    hidden = true;
                    Refresh();
                    
                }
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



                            // Instantiate the plugin only when needed. A plugin that throws while
                            // opening must not take the whole editor down with it.
                            try
                            {
                                if (Activator.CreateInstance(selectedEntry.PluginType) is IPluginForm plugin)
                                {
                                    var form = plugin.GetForm();
                                    form.MdiParent = this;
                                    form.Name = plugin.pluginIdentifier;
                                    form.Location = new Point(30, 0);
                                    form.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                                    form.Size = this.Size - new Size(40, 65);
                                    form.Show();

                                    Console.WriteLine($"[INFO] Loading {plugin.pluginName}...");
                                    label1.Text = plugin.pluginName;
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
                                MessageBox.Show($"Failed to open {selectedEntry.Name}:\n\n{error.Message}", "Plugin Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            return new Bitmap(image);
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


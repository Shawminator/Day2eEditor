using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Day2eEditor
{
    /// <summary>Colours shared by the tidied-up dark screens.</summary>
    public static class DarkTheme
    {
        public static readonly Color Background = Color.FromArgb(32, 32, 32);
        public static readonly Color Card = Color.FromArgb(43, 43, 43);
        public static readonly Color Input = Color.FromArgb(56, 56, 56);
        public static readonly Color InputHover = Color.FromArgb(68, 68, 68);
        public static readonly Color Border = Color.FromArgb(120, 120, 120);
        public static readonly Color Text = Color.FromArgb(230, 230, 230);
        public static readonly Color DimText = Color.FromArgb(160, 160, 160);
        public static readonly Color Accent = Color.FromArgb(76, 194, 255);
        public static readonly Color AccentText = Color.FromArgb(20, 20, 20);
        public static readonly Color MenuHover = Color.FromArgb(65, 65, 65);
        public static readonly Color Selection = Color.FromArgb(0, 95, 184);

        /// <summary>Fill for the selected row in lists that draw their own rows.</summary>
        public static readonly Brush SelectionBrush = new SolidBrush(Selection);

        /// <summary>Draws menus and right-click menus dark, with a dark highlight instead of the light blue one.</summary>
        public static readonly ToolStripRenderer MenuRenderer = new DarkMenuRenderer();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        private const int LVM_GETHEADER = 0x101F;

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string? appName, string? idList);

        /// <summary>
        /// Gives a tree, list or text box Windows' dark scroll bars and expand arrows. Does nothing on Windows
        /// versions without the dark theme.
        /// </summary>
        public static void UseDarkScrollBars(Control control)
        {
            void Apply()
            {
                try
                {
                    SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
                    // A list's column headers are a window of their own
                    if (control is ListView)
                    {
                        IntPtr header = SendMessage(control.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
                        if (header != IntPtr.Zero) SetWindowTheme(header, "DarkMode_ItemsView", null);
                    }
                }
                catch (DllNotFoundException) { } catch (EntryPointNotFoundException) { }
            }
            if (control.IsHandleCreated) Apply();
            control.HandleCreated += (_, _) => Apply();
        }

        /// <summary>
        /// Gives every list, tree, grid and multi-line text box in a screen (and the screen itself, if it
        /// scrolls) Windows' dark scroll bars.
        /// </summary>
        public static void UseDarkScrollBarsIn(Control root)
        {
            if (root is ScrollableControl { AutoScroll: true } || root is ListBox || root is TreeView || root is ListView ||
                root is DataGridView || root is TextBoxBase { Multiline: true })
                UseDarkScrollBars(root);
            foreach (Control child in root.Controls)
                UseDarkScrollBarsIn(child);
        }

        /// <summary>Sets the dark menu renderer on every right-click menu in a form's components.</summary>
        public static void UseDarkMenus(System.ComponentModel.IContainer? components)
        {
            if (components == null) return;
            foreach (var menu in components.Components.OfType<ToolStrip>())
                menu.Renderer = MenuRenderer;
        }

        private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkMenuColours()) { RoundedEdges = false; }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = e.Item.Enabled ? Text : DimText;
                base.OnRenderItemText(e);
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = Text;
                base.OnRenderArrow(e);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var rect = new Rectangle(2, 0, e.Item.Width - 4, e.Item.Height);
                // An item that sets no colour of its own reports its drop-down's default, a light system colour,
                // which painted every drop-down item white; only a colour actually chosen for the item is kept
                Color back = e.Item.BackColor;
                if (back.IsEmpty || back.IsSystemColor)
                    back = Card;
                using var brush = new SolidBrush(e.Item.Selected && e.Item.Enabled ? MenuHover : back);
                e.Graphics.FillRectangle(brush, e.Item.Selected && e.Item.Enabled ? rect : new Rectangle(Point.Empty, e.Item.Size));
            }
        }

        private sealed class DarkMenuColours : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Card;
            public override Color MenuStripGradientBegin => Background;
            public override Color MenuStripGradientEnd => Background;
            public override Color MenuItemPressedGradientBegin => Card;
            public override Color MenuItemPressedGradientEnd => Card;
            public override Color MenuItemSelectedGradientBegin => MenuHover;
            public override Color MenuItemSelectedGradientEnd => MenuHover;
            public override Color ToolStripBorder => Background;
            public override Color MenuBorder => Color.FromArgb(70, 70, 70);
            public override Color MenuItemBorder => MenuHover;
            public override Color MenuItemSelected => MenuHover;
            public override Color ImageMarginGradientBegin => Card;
            public override Color ImageMarginGradientMiddle => Card;
            public override Color ImageMarginGradientEnd => Card;
            public override Color SeparatorDark => Color.FromArgb(70, 70, 70);
            public override Color SeparatorLight => Card;
            public override Color CheckBackground => Color.FromArgb(0, 95, 184);
            public override Color CheckSelectedBackground => Color.FromArgb(0, 95, 184);
            public override Color CheckPressedBackground => Color.FromArgb(0, 95, 184);
        }
    }

    /// <summary>A check box whose box is drawn dark, without the light square Windows draws.</summary>
    [ToolboxItem(true)]
    public class DarkCheckBox : CheckBox
    {
        private bool _hover;

        public DarkCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        private int BoxSize => (int)Math.Round(14 * DeviceDpi / 96f);
        private int Gap => (int)Math.Round(6 * DeviceDpi / 96f);

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (string.IsNullOrEmpty(Text))
                return new Size(BoxSize + 1, BoxSize + 1);
            Size text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPrefix);
            return new Size(BoxSize + Gap + text.Width, Math.Max(BoxSize, text.Height) + 2);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(BackColor))
                g.FillRectangle(back, ClientRectangle);

            int size = BoxSize;
            // Box on the right when the tick box is set up that way (CheckAlign right, or right-to-left)
            bool boxRight = RightToLeft == RightToLeft.Yes ||
                CheckAlign is ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight;
            var box = new Rectangle(boxRight ? Width - size : 0, (Height - size) / 2, size - 1, size - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (CheckState != CheckState.Unchecked)
            {
                using var fill = new SolidBrush(Enabled ? DarkTheme.Accent : DarkTheme.Border);
                using var path = RoundedRect(box, 3);
                g.FillPath(fill, path);
                using var pen = new Pen(DarkTheme.AccentText, Math.Max(1.6f, size / 7f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                if (CheckState == CheckState.Checked)
                    g.DrawLines(pen, new[]
                    {
                        new PointF(box.Left + size * 0.24f, box.Top + size * 0.52f),
                        new PointF(box.Left + size * 0.42f, box.Top + size * 0.70f),
                        new PointF(box.Left + size * 0.76f, box.Top + size * 0.32f)
                    });
                else
                    g.DrawLine(pen, box.Left + size * 0.28f, box.Top + size * 0.5f, box.Left + size * 0.72f, box.Top + size * 0.5f);
            }
            else
            {
                using var fill = new SolidBrush(_hover && Enabled ? DarkTheme.InputHover : DarkTheme.Input);
                using var path = RoundedRect(box, 3);
                g.FillPath(fill, path);
                using var pen = new Pen(_hover && Enabled ? DarkTheme.Text : DarkTheme.Border);
                g.DrawPath(pen, path);
            }
            g.SmoothingMode = SmoothingMode.Default;

            if (!string.IsNullOrEmpty(Text))
            {
                var textRect = boxRight ? new Rectangle(0, 0, Width - size - Gap, Height)
                                        : new Rectangle(size + Gap, 0, Width - size - Gap, Height);
                var align = boxRight ? TextFormatFlags.Right : TextFormatFlags.Left;
                if (boxRight && RightToLeft != RightToLeft.Yes &&
                    !(TextAlign is ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight))
                    align = TextFormatFlags.Left;
                TextRenderer.DrawText(g, Text, Font, textRect, Enabled ? ForeColor : DarkTheme.DimText,
                    align | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            }

            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g, new Rectangle(0, 0, Width, Height), ForeColor, BackColor);
        }

        internal static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>A number box whose up and down buttons are drawn dark.</summary>
    [ToolboxItem(true)]
    public class DarkNumericUpDown : NumericUpDown
    {
        private Point _mouse = new Point(-1, -1);
        private bool _pressed;

        public DarkNumericUpDown()
        {
            Control buttons = Controls[0];
            buttons.Paint += PaintButtons;
            buttons.MouseMove += (_, e) => { _mouse = e.Location; buttons.Invalidate(); };
            buttons.MouseLeave += (_, _) => { _mouse = new Point(-1, -1); buttons.Invalidate(); };
            buttons.MouseDown += (_, _) => { _pressed = true; buttons.Invalidate(); };
            buttons.MouseUp += (_, _) => { _pressed = false; buttons.Invalidate(); };
        }

        private void PaintButtons(object? sender, PaintEventArgs e)
        {
            var c = (Control)sender!;
            Graphics g = e.Graphics;
            var up = new Rectangle(0, 0, c.Width, c.Height / 2);
            var down = new Rectangle(0, c.Height / 2, c.Width, c.Height - c.Height / 2);

            foreach (var (rect, isUp) in new[] { (up, true), (down, false) })
            {
                bool over = rect.Contains(_mouse);
                Color fill = over ? (_pressed ? DarkTheme.Border : DarkTheme.InputHover) : BackColor;
                using (var b = new SolidBrush(fill))
                    g.FillRectangle(b, rect);

                float cx = rect.Left + rect.Width / 2f, cy = rect.Top + rect.Height / 2f;
                float w = Math.Max(3f, rect.Width / 5f), h = w / 2f;
                var arrow = isUp
                    ? new[] { new PointF(cx - w, cy + h), new PointF(cx + w, cy + h), new PointF(cx, cy - h) }
                    : new[] { new PointF(cx - w, cy - h), new PointF(cx + w, cy - h), new PointF(cx, cy + h) };
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var b = new SolidBrush(Enabled ? (over ? DarkTheme.Text : DarkTheme.DimText) : DarkTheme.Border))
                    g.FillPolygon(b, arrow);
                g.SmoothingMode = SmoothingMode.Default;
            }
        }
    }

    /// <summary>A drop-down list drawn dark: the closed box is drawn here, the list that drops down is the normal one.</summary>
    [ToolboxItem(true)]
    public class DarkComboBox : ComboBox
    {
        private bool _hover;

        public DarkComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        // Only a drop-down list (no typing box) can be drawn this way
        protected override void OnDropDownStyleChanged(EventArgs e)
        {
            base.OnDropDownStyleChanged(e);
            SetStyle(ControlStyles.UserPaint, DropDownStyle == ComboBoxStyle.DropDownList);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; base.OnMouseLeave(e); Invalidate(); }
        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnDropDownClosed(EventArgs e) { base.OnDropDownClosed(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(_hover && Enabled ? DarkTheme.InputHover : BackColor))
                g.FillRectangle(back, ClientRectangle);

            int arrowWidth = SystemInformation.HorizontalScrollBarArrowWidth + 4;
            int pad = (int)Math.Round(6 * DeviceDpi / 96f);
            var textRect = new Rectangle(pad, 0, Width - arrowWidth - pad, Height);
            string text = SelectedIndex >= 0 ? GetItemText(SelectedItem) : Text;
            TextRenderer.DrawText(g, text, Font, textRect, Enabled ? ForeColor : DarkTheme.DimText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            // Keyboard focus: a thin accent line along the bottom
            if (Focused)
                using (var focus = new SolidBrush(DarkTheme.Accent))
                    g.FillRectangle(focus, 0, Height - 2, Width, 2);

            float cx = Width - arrowWidth / 2f, cy = Height / 2f;
            float w = Math.Max(3.5f, (arrowWidth - 4) / 4.5f), h = w;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Enabled ? DarkTheme.Text : DarkTheme.Border, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLines(pen, new[] { new PointF(cx - w, cy - h / 2), new PointF(cx, cy + h / 2), new PointF(cx + w, cy - h / 2) });
        }

        // A drop-down you can type into keeps Windows' own drawing (it has a text box inside), but its flat
        // arrow button and frame are drawn light. Draw over those once Windows has painted.
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg != 0x000F /* WM_PAINT */ || DropDownStyle != ComboBoxStyle.DropDown || !IsHandleCreated)
                return;
            using Graphics g = Graphics.FromHwnd(Handle);
            int arrowWidth = SystemInformation.HorizontalScrollBarArrowWidth + 2;
            using (var frame = new Pen(BackColor, 2))
                g.DrawRectangle(frame, 1, 1, Width - 2, Height - 2);
            using (var back = new SolidBrush(_hover && Enabled ? DarkTheme.InputHover : BackColor))
                g.FillRectangle(back, Width - arrowWidth - 2, 0, arrowWidth + 2, Height);
            if (Focused)
                using (var focus = new SolidBrush(DarkTheme.Accent))
                    g.FillRectangle(focus, 0, Height - 2, Width, 2);
            float cx = Width - arrowWidth / 2f - 1, cy = Height / 2f;
            float w = Math.Max(3.5f, (arrowWidth - 4) / 4.5f), h = w;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Enabled ? DarkTheme.Text : DarkTheme.Border, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLines(pen, new[] { new PointF(cx - w, cy - h / 2), new PointF(cx, cy + h / 2), new PointF(cx + w, cy - h / 2) });
        }
    }

    /// <summary>
    /// A group box drawn as a borderless dark card with a bold title, in place of the light outlined box.
    /// Children keep the positions they had in a normal group box.
    /// </summary>
    [ToolboxItem(true)]
    public class DarkGroupBox : GroupBox
    {
        public static readonly Color NestedCard = Color.FromArgb(50, 50, 50);
        private Font? _titleFont;

        public DarkGroupBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = DarkTheme.Card;
            ForeColor = DarkTheme.Text;
        }

        /// <summary>
        /// A group box that holds other group boxes is only a heading on the background; the group boxes inside
        /// it are the cards. So a screen reads as separate cards, never boxes inside a box.
        /// </summary>
        private bool IsWrapper => Controls.OfType<DarkGroupBox>().Any();

        private void UpdateColour()
        {
            if (IsWrapper && (BackColor == DarkTheme.Card || BackColor == NestedCard))
                BackColor = Color.Empty; // the colour of what it sits on
            Invalidate();
        }

        protected override void OnControlAdded(ControlEventArgs e) { base.OnControlAdded(e); if (e.Control is DarkGroupBox) UpdateColour(); }
        protected override void OnControlRemoved(ControlEventArgs e) { base.OnControlRemoved(e); if (e.Control is DarkGroupBox) UpdateColour(); }
        protected override void OnParentChanged(EventArgs e) { base.OnParentChanged(e); UpdateColour(); }
        // Contents that move (docked ones shift below the title) must not leave stale drawing behind
        protected override void OnLayout(LayoutEventArgs e) { base.OnLayout(e); Invalidate(); }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _titleFont?.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>How much lower than a normal group box the contents start, to make room for the larger title.</summary>
        public const int TitleSpace = 12;

        // Docked contents start below the larger title too
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = base.DisplayRectangle;
                int extra = LogicalToDeviceUnits(TitleSpace);
                return new Rectangle(r.X, r.Y + extra, r.Width, Math.Max(0, r.Height - extra));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var outside = new SolidBrush(Parent?.BackColor ?? DarkTheme.Background))
                g.FillRectangle(outside, ClientRectangle);

            if (!IsWrapper)
            {
                int radius = (int)Math.Round(6 * DeviceDpi / 96f);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var card = new SolidBrush(BackColor))
                using (var path = DarkCheckBox.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), radius))
                    g.FillPath(card, path);
                g.SmoothingMode = SmoothingMode.Default;
            }
            else
            {
                using var back = new SolidBrush(BackColor);
                g.FillRectangle(back, ClientRectangle);
            }

            if (!string.IsNullOrEmpty(Text))
            {
                _titleFont ??= new Font("Segoe UI Semibold", 10.5f);
                TextRenderer.DrawText(g, Text, _titleFont, new Point(LogicalToDeviceUnits(8), LogicalToDeviceUnits(7)),
                    Enabled ? ForeColor : DarkTheme.DimText, TextFormatFlags.NoPrefix);
            }
        }
    }

    /// <summary>Tabs drawn dark, with no light frame round the pages.</summary>
    [ToolboxItem(true)]
    public class DarkTabControl : TabControl
    {
        public DarkTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var outside = new SolidBrush(Parent?.BackColor ?? DarkTheme.Background))
                g.FillRectangle(outside, ClientRectangle);

            Rectangle page = DisplayRectangle;
            page.Inflate(4, 4);
            using (var pageBrush = new SolidBrush(SelectedTab?.BackColor ?? DarkTheme.Card))
                g.FillRectangle(pageBrush, page);

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                bool selected = i == SelectedIndex;
                Color fill = selected ? (SelectedTab?.BackColor ?? DarkTheme.Card) : DarkTheme.Input;
                using (var b = new SolidBrush(fill))
                    g.FillRectangle(b, r.X, r.Y, r.Width - 2, r.Height + (selected ? 2 : 0));
                if (selected)
                    using (var accent = new SolidBrush(DarkTheme.Accent))
                        g.FillRectangle(accent, r.X, r.Y, r.Width - 2, LogicalToDeviceUnits(2));
                TextRenderer.DrawText(g, TabPages[i].Text, Font, new Rectangle(r.X, r.Y, r.Width - 2, r.Height),
                    selected ? DarkTheme.Text : DarkTheme.DimText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }
    }

    /// <summary>
    /// A slider drawn dark: a thin track, the part up to the value in the accent colour, and a round handle.
    /// Works like TrackBar (Minimum, Maximum, Value, SmallChange, LargeChange, TickFrequency, TickStyle, Scroll
    /// and ValueChanged), horizontal only.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent(nameof(Scroll))]
    public class DarkTrackBar : Control, ISupportInitialize
    {
        private int _min, _max = 10, _value, _small = 1, _large = 5, _tickFrequency = 1;
        private TickStyle _tickStyle = TickStyle.BottomRight;
        private bool _dragging, _hover;

        public event EventHandler? Scroll;
        public event EventHandler? ValueChanged;

        public DarkTrackBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            ForeColor = DarkTheme.Text;
            TabStop = true;
        }

        protected override Size DefaultSize => new Size(104, 45);

        [DefaultValue(0)]
        public int Minimum { get => _min; set { _min = value; if (_max < _min) _max = _min; Value = _value; Invalidate(); } }
        [DefaultValue(10)]
        public int Maximum { get => _max; set { _max = value; if (_min > _max) _min = _max; Value = _value; Invalidate(); } }
        [DefaultValue(1)]
        public int SmallChange { get => _small; set => _small = Math.Max(0, value); }
        [DefaultValue(5)]
        public int LargeChange { get => _large; set => _large = Math.Max(0, value); }
        [DefaultValue(1)]
        public int TickFrequency { get => _tickFrequency; set { _tickFrequency = value; Invalidate(); } }
        [DefaultValue(TickStyle.BottomRight)]
        public TickStyle TickStyle { get => _tickStyle; set { _tickStyle = value; Invalidate(); } }

        [DefaultValue(0)]
        public int Value
        {
            get => _value;
            set
            {
                int v = Math.Clamp(value, _min, _max);
                if (v == _value) return;
                _value = v;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void BeginInit() { }
        public void EndInit() { }

        private int Pad => LogicalToDeviceUnits(9);
        private int TrackY => _tickStyle == TickStyle.None ? Height / 2 : Math.Min(Height / 2, LogicalToDeviceUnits(12));

        private float XFor(int value)
        {
            float span = Math.Max(1, _max - _min);
            return Pad + (Width - 2 * Pad) * ((value - _min) / span);
        }

        private int ValueAt(int x)
        {
            float t = (x - Pad) / (float)Math.Max(1, Width - 2 * Pad);
            return Math.Clamp((int)Math.Round(_min + t * (_max - _min)), _min, _max);
        }

        private void UserSet(int value)
        {
            int before = _value;
            Value = value;
            if (_value != before) Scroll?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = TrackY, h = LogicalToDeviceUnits(4);
            float x = XFor(_value);
            using (var track = new SolidBrush(Enabled ? DarkTheme.InputHover : DarkTheme.Input))
                g.FillRectangle(track, Pad, y - h / 2f, Width - 2 * Pad, h);
            using (var filled = new SolidBrush(Enabled ? DarkTheme.Accent : DarkTheme.Border))
                g.FillRectangle(filled, Pad, y - h / 2f, x - Pad, h);

            if (_tickStyle != TickStyle.None && _tickFrequency > 0 && _max > _min)
            {
                int count = (_max - _min) / _tickFrequency;
                if (count <= (Width - 2 * Pad) / 3)
                    using (var tick = new Pen(DarkTheme.Border))
                        for (int v = _min; v <= _max; v += _tickFrequency)
                        {
                            float tx = XFor(v);
                            g.DrawLine(tick, tx, y + LogicalToDeviceUnits(10), tx, y + LogicalToDeviceUnits(14));
                        }
            }

            float r = LogicalToDeviceUnits(_dragging || _hover ? 8 : 7);
            using (var thumb = new SolidBrush(Enabled ? DarkTheme.Accent : DarkTheme.Border))
                g.FillEllipse(thumb, x - r, y - r, 2 * r, 2 * r);
            if (Focused)
                using (var ring = new Pen(DarkTheme.Text, 1.5f))
                    g.DrawEllipse(ring, x - r, y - r, 2 * r, 2 * r);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Focus();
            _dragging = true;
            Capture = true;
            UserSet(ValueAt(e.X));
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging) UserSet(ValueAt(e.X));
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _dragging = false;
            Capture = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            UserSet(_value + Math.Sign(e.Delta) * Math.Max(1, _small));
        }

        protected override bool IsInputKey(Keys keyData) =>
            (keyData & Keys.KeyCode) is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Left: case Keys.Down: UserSet(_value - _small); break;
                case Keys.Right: case Keys.Up: UserSet(_value + _small); break;
                case Keys.PageDown: UserSet(_value - _large); break;
                case Keys.PageUp: UserSet(_value + _large); break;
                case Keys.Home: UserSet(_min); break;
                case Keys.End: UserSet(_max); break;
                default: return;
            }
            e.Handled = true;
        }
    }

    /// <summary>
    /// A time box drawn dark, in place of DateTimePicker with ShowUpDown. Click a part (hours, minutes, seconds)
    /// and change it with the arrows on the right, the arrow keys, the mouse wheel or by typing; left and right move
    /// between parts. Works like DateTimePicker for Value, Format (Time or Custom), CustomFormat and ValueChanged.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent(nameof(ValueChanged))]
    public class DarkTimePicker : Control
    {
        private DateTime _value = DateTime.Now;
        private DateTimePickerFormat _format = DateTimePickerFormat.Time;
        private string? _customFormat;
        private int _part;          // index into the editable parts
        private string _typed = ""; // digits typed into the current part so far
        private bool _hover;
        private readonly List<(string text, char kind, Rectangle rect)> _layout = new();

        public event EventHandler? ValueChanged;

        public DarkTimePicker()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = DarkTheme.Input;
            ForeColor = DarkTheme.Text;
            TabStop = true;
        }

        protected override Size DefaultSize => new Size(100, 23);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Value
        {
            get => _value;
            set { if (value == _value) return; _value = value; Invalidate(); ValueChanged?.Invoke(this, EventArgs.Empty); }
        }

        [DefaultValue(DateTimePickerFormat.Time)]
        public DateTimePickerFormat Format { get => _format; set { _format = value; _part = 0; Invalidate(); } }

        [DefaultValue(null)]
        public string? CustomFormat { get => _customFormat; set { _customFormat = value; _part = 0; Invalidate(); } }

        /// <summary>Kept so screens made for DateTimePicker still build; this box always has its own arrows.</summary>
        [Browsable(false), DefaultValue(true)]
        public bool ShowUpDown { get; set; } = true;

        private string Pattern => _format == DateTimePickerFormat.Custom && !string.IsNullOrEmpty(_customFormat)
            ? _customFormat! : "HH:mm:ss";

        /// <summary>The pattern split into parts: 'H' hours, 'm' minutes, 's' seconds, ' ' fixed text.</summary>
        private List<(string text, char kind)> Parts()
        {
            var parts = new List<(string, char)>();
            string p = Pattern;
            for (int i = 0; i < p.Length;)
            {
                char c = p[i];
                int j = i;
                while (j < p.Length && p[j] == c) j++;
                string token = p.Substring(i, j - i);
                switch (c)
                {
                    case 'H': case 'h': parts.Add((_value.Hour.ToString("00"), 'H')); break;
                    case 'm': parts.Add((_value.Minute.ToString("00"), 'm')); break;
                    case 's': parts.Add((_value.Second.ToString("00"), 's')); break;
                    default: parts.Add((token, ' ')); break;
                }
                i = j;
            }
            return parts;
        }

        private int EditableCount => Parts().Count(p => p.kind != ' ');
        private int ArrowWidth => LogicalToDeviceUnits(18);

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (var back = new SolidBrush(_hover && Enabled ? DarkTheme.InputHover : BackColor))
                g.FillRectangle(back, ClientRectangle);

            _layout.Clear();
            int x = LogicalToDeviceUnits(6), edit = 0;
            var flags = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            foreach (var (text, kind) in Parts())
            {
                Size size = TextRenderer.MeasureText(g, text, Font, new Size(int.MaxValue, Height), flags);
                var rect = new Rectangle(x, (Height - size.Height) / 2, size.Width, size.Height);
                bool selected = kind != ' ' && edit == _part && Focused;
                if (selected)
                    using (var sel = new SolidBrush(DarkTheme.Selection))
                        g.FillRectangle(sel, Rectangle.Inflate(rect, 1, 1));
                TextRenderer.DrawText(g, text, Font, rect, Enabled ? ForeColor : DarkTheme.DimText, flags);
                _layout.Add((text, kind, rect));
                if (kind != ' ') edit++;
                x += size.Width;
            }

            if (Focused)
                using (var focus = new SolidBrush(DarkTheme.Accent))
                    g.FillRectangle(focus, 0, Height - 2, Width, 2);

            // up and down arrows on the right
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float cx = Width - ArrowWidth / 2f, w = LogicalToDeviceUnits(3);
            using var pen = new Pen(Enabled ? DarkTheme.Text : DarkTheme.Border, 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            float up = Height * 0.30f, down = Height * 0.70f;
            g.DrawLines(pen, new[] { new PointF(cx - w, up + w / 2), new PointF(cx, up - w / 2), new PointF(cx + w, up + w / 2) });
            g.DrawLines(pen, new[] { new PointF(cx - w, down - w / 2), new PointF(cx, down + w / 2), new PointF(cx + w, down - w / 2) });
        }

        private void Step(int by)
        {
            char kind = Parts().Where(p => p.kind != ' ').Select(p => p.kind).ElementAtOrDefault(_part);
            DateTime v = _value;
            v = kind switch
            {
                'H' => v.Date + new TimeSpan(((v.Hour + by) % 24 + 24) % 24, v.Minute, v.Second),
                'm' => v.Date + new TimeSpan(v.Hour, ((v.Minute + by) % 60 + 60) % 60, v.Second),
                's' => v.Date + new TimeSpan(v.Hour, v.Minute, ((v.Second + by) % 60 + 60) % 60),
                _ => v,
            };
            Value = v;
        }

        private void SetPart(int number)
        {
            char kind = Parts().Where(p => p.kind != ' ').Select(p => p.kind).ElementAtOrDefault(_part);
            DateTime v = _value;
            int limit = kind == 'H' ? 23 : 59;
            number = Math.Min(number, limit);
            v = kind switch
            {
                'H' => v.Date + new TimeSpan(number, v.Minute, v.Second),
                'm' => v.Date + new TimeSpan(v.Hour, number, v.Second),
                's' => v.Date + new TimeSpan(v.Hour, v.Minute, number),
                _ => v,
            };
            Value = v;
        }

        private void MovePart(int by)
        {
            _typed = "";
            _part = Math.Clamp(_part + by, 0, Math.Max(0, EditableCount - 1));
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            _typed = "";
            if (e.X >= Width - ArrowWidth)
            {
                Step(e.Y < Height / 2 ? 1 : -1);
                return;
            }
            int edit = 0;
            foreach (var (text, kind, rect) in _layout)
            {
                if (kind == ' ') continue;
                if (e.X < rect.Right + LogicalToDeviceUnits(3)) break;
                edit++;
            }
            _part = Math.Min(edit, Math.Max(0, EditableCount - 1));
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); _typed = ""; Step(Math.Sign(e.Delta)); }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); _typed = ""; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override bool IsInputKey(Keys keyData) =>
            (keyData & Keys.KeyCode) is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(keyData);

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            switch (e.KeyCode)
            {
                case Keys.Up: _typed = ""; Step(1); break;
                case Keys.Down: _typed = ""; Step(-1); break;
                case Keys.Left: MovePart(-1); break;
                case Keys.Right: MovePart(1); break;
                default: return;
            }
            e.Handled = true;
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (!char.IsDigit(e.KeyChar)) return;
            _typed += e.KeyChar;
            SetPart(int.Parse(_typed));
            if (_typed.Length >= 2) MovePart(1);
            e.Handled = true;
        }
    }

    /// <summary>
    /// A tick list drawn dark, with the same tick boxes as DarkCheckBox. It is a CheckedListBox and only draws
    /// differently, so ticking and unticking, CheckOnClick, ItemCheck, SetItemChecked and Items.Add(item, checked)
    /// all behave exactly as before.
    /// </summary>
    [ToolboxItem(true)]
    public class DarkCheckedListBox : CheckedListBox
    {
        public DarkCheckedListBox()
        {
            BackColor = DarkTheme.Input;
            ForeColor = DarkTheme.Text;
            BorderStyle = BorderStyle.None;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle row = e.Bounds;
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            using (var back = new SolidBrush(selected ? DarkTheme.InputHover : BackColor))
                g.FillRectangle(back, row);
            if (e.Index < 0 || e.Index >= Items.Count)
                return;

            int size = Math.Min(LogicalToDeviceUnits(14), row.Height - 2);
            var box = new Rectangle(row.Left + LogicalToDeviceUnits(2), row.Top + (row.Height - size) / 2, size - 1, size - 1);
            CheckState state = GetItemCheckState(e.Index);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = DarkCheckBox.RoundedRect(box, 3))
            {
                if (state != CheckState.Unchecked)
                {
                    using var fill = new SolidBrush(Enabled ? DarkTheme.Accent : DarkTheme.Border);
                    g.FillPath(fill, path);
                    using var pen = new Pen(DarkTheme.AccentText, Math.Max(1.6f, size / 7f)) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                    if (state == CheckState.Checked)
                        g.DrawLines(pen, new[]
                        {
                            new PointF(box.Left + size * 0.24f, box.Top + size * 0.52f),
                            new PointF(box.Left + size * 0.42f, box.Top + size * 0.70f),
                            new PointF(box.Left + size * 0.76f, box.Top + size * 0.32f)
                        });
                    else
                        g.DrawLine(pen, box.Left + size * 0.28f, box.Top + size * 0.5f, box.Left + size * 0.72f, box.Top + size * 0.5f);
                }
                else
                {
                    using var fill = new SolidBrush(DarkTheme.Card);
                    g.FillPath(fill, path);
                    using var pen = new Pen(DarkTheme.Border);
                    g.DrawPath(pen, path);
                }
            }
            g.SmoothingMode = SmoothingMode.Default;

            var textRect = new Rectangle(box.Right + LogicalToDeviceUnits(6), row.Top, row.Right - box.Right - LogicalToDeviceUnits(6), row.Height);
            TextRenderer.DrawText(g, GetItemText(Items[e.Index]), Font, textRect, Enabled ? ForeColor : DarkTheme.DimText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>
    /// A text box with no border, like the types screen's boxes, that keeps the height a bordered one has in the
    /// designer, so screens laid out for bordered boxes don't move.
    /// </summary>
    [ToolboxItem(true)]
    public class DarkTextBox : TextBox
    {
        public DarkTextBox()
        {
            BackColor = DarkTheme.Input;
            ForeColor = DarkTheme.Text;
        }

        // No border at all, like the types screen's boxes; the text gets a little room on each side instead
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            int pad = LogicalToDeviceUnits(4);
            SendMessage(Handle, 0x00D3 /* EM_SETMARGINS */, (IntPtr)3, (IntPtr)((pad << 16) | pad));
            RecalcFrame();
        }

        // A single-line edit always draws its text at the top of its client area, and without the border the
        // box keeps a bordered box's height, so the text sat high. Shrink the client area from above and below
        // so the text line is centred, and paint the strips left over in the box's colour.
        private const int WM_NCCALCSIZE = 0x0083, WM_NCPAINT = 0x0085, WM_NCHITTEST = 0x0084, HTCLIENT = 1;

        protected override void WndProc(ref Message m)
        {
            if (Multiline)
            {
                base.WndProc(ref m);
                return;
            }
            switch (m.Msg)
            {
                case WM_NCCALCSIZE:
                    base.WndProc(ref m);
                    // lParam starts with the proposed client rectangle in both forms of the message
                    var rc = Marshal.PtrToStructure<RECT>(m.LParam);
                    int spare = (rc.Bottom - rc.Top) - TextLineHeight();
                    if (spare > 1)
                    {
                        rc.Top += spare / 2;
                        rc.Bottom -= spare - spare / 2;
                        Marshal.StructureToPtr(rc, m.LParam, false);
                    }
                    return;
                case WM_NCPAINT:
                    PaintStrips();
                    m.Result = IntPtr.Zero;
                    return;
                case WM_NCHITTEST:
                    // Clicks on the strips above and below the text still go to the box
                    m.Result = (IntPtr)HTCLIENT;
                    return;
            }
            base.WndProc(ref m);
        }

        private int TextLineHeight() => TextRenderer.MeasureText("Wg", Font, Size.Empty, TextFormatFlags.NoPadding).Height;

        private void PaintStrips()
        {
            if (!IsHandleCreated || !GetWindowRect(Handle, out RECT window) || !GetClientRect(Handle, out RECT client))
                return;
            var topLeft = new Point(0, 0);
            ClientToScreen(Handle, ref topLeft);
            int clientTop = topLeft.Y - window.Top, clientLeft = topLeft.X - window.Left;
            int width = window.Right - window.Left, height = window.Bottom - window.Top;

            IntPtr dc = GetWindowDC(Handle);
            if (dc == IntPtr.Zero)
                return;
            try
            {
                using var g = Graphics.FromHdc(dc);
                using var brush = new SolidBrush(BackColor);
                g.FillRectangle(brush, 0, 0, width, clientTop);
                g.FillRectangle(brush, 0, clientTop + client.Bottom, width, height - clientTop - client.Bottom);
                g.FillRectangle(brush, 0, clientTop, clientLeft, client.Bottom);
                g.FillRectangle(brush, clientLeft + client.Right, clientTop, width - clientLeft - client.Right, client.Bottom);
            }
            finally
            {
                ReleaseDC(Handle, dc);
            }
        }

        // Work the client area out again when the height or font changes
        private void RecalcFrame()
        {
            if (IsHandleCreated && !Multiline)
                SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0004 | 0x0010 | 0x0020 /* NOSIZE|NOMOVE|NOZORDER|NOACTIVATE|FRAMECHANGED */);
        }

        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); RecalcFrame(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); RecalcFrame(); }
        protected override void OnBackColorChanged(EventArgs e) { base.OnBackColorChanged(e); PaintStrips(); }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll")] private static extern IntPtr GetWindowDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hWnd, ref Point point);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style &= ~0x00800000;     // WS_BORDER
                cp.ExStyle &= ~0x00000200;   // WS_EX_CLIENTEDGE
                return cp;
            }
        }

        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }

    /// <summary>A details list whose column headers are drawn dark with light text; rows draw as normal.</summary>
    [ToolboxItem(true)]
    public class DarkListView : ListView
    {
        public DarkListView()
        {
            OwnerDraw = true;
            BackColor = DarkTheme.Input;
            ForeColor = DarkTheme.Text;
        }

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            using (var back = new SolidBrush(DarkTheme.Card))
                e.Graphics.FillRectangle(back, e.Bounds);
            using (var line = new Pen(Color.FromArgb(75, 75, 75)))
                e.Graphics.DrawLine(line, e.Bounds.Right - 1, e.Bounds.Top + 4, e.Bounds.Right - 1, e.Bounds.Bottom - 5);
            var text = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, e.Header?.Text, Font, text, DarkTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            base.OnDrawColumnHeader(e);
        }

        protected override void OnDrawItem(DrawListViewItemEventArgs e) { e.DrawDefault = true; base.OnDrawItem(e); }
        protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e) { e.DrawDefault = true; base.OnDrawSubItem(e); }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DarkTheme.UseDarkScrollBars(this);
        }
    }

    /// <summary>A grid with dark cells, headers and background.</summary>
    [ToolboxItem(true)]
    public class DarkDataGridView : DataGridView
    {
        public DarkDataGridView()
        {
            BackgroundColor = DarkTheme.Input;
            GridColor = Color.FromArgb(75, 75, 75);
            BorderStyle = BorderStyle.None;
            EnableHeadersVisualStyles = false;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            var header = new DataGridViewCellStyle
            {
                BackColor = DarkTheme.Card, ForeColor = DarkTheme.Text,
                SelectionBackColor = DarkTheme.Card, SelectionForeColor = DarkTheme.Text
            };
            ColumnHeadersDefaultCellStyle = header;
            RowHeadersDefaultCellStyle = header.Clone();
            DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = DarkTheme.Input, ForeColor = DarkTheme.Text,
                SelectionBackColor = DarkTheme.Selection, SelectionForeColor = Color.White
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            DarkTheme.UseDarkScrollBars(this);
        }
    }

    /// <summary>
    /// Base for pop-up windows: the normal Windows title bar and border, drawn dark like the main window's.
    /// </summary>
    public class DarkDialog : Form
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        public DarkDialog()
        {
            BackColor = DarkTheme.Background;
            ForeColor = DarkTheme.Text;
        }

        /// <summary>Gives any window Windows' dark title bar (Windows 10 2004 and later; ignored elsewhere).</summary>
        public static void UseDarkTitleBar(Form form)
        {
            int dark = 1;
            _ = DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UseDarkTitleBar(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            DarkTheme.UseDarkScrollBarsIn(this);
            base.OnLoad(e);
        }
    }
}

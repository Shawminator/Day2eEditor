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

        /// <summary>Draws menus and right-click menus dark, with a dark highlight instead of the light blue one.</summary>
        public static readonly ToolStripRenderer MenuRenderer = new DarkMenuRenderer();

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string? appName, string? idList);

        /// <summary>
        /// Gives a tree, list or text box Windows' dark scroll bars and expand arrows. Does nothing on Windows
        /// versions without the dark theme.
        /// </summary>
        public static void UseDarkScrollBars(Control control)
        {
            void Apply() { try { SetWindowTheme(control.Handle, "DarkMode_Explorer", null); } catch (DllNotFoundException) { } catch (EntryPointNotFoundException) { } }
            if (control.IsHandleCreated) Apply();
            control.HandleCreated += (_, _) => Apply();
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
                using var brush = new SolidBrush(e.Item.Selected && e.Item.Enabled ? MenuHover : (e.Item.BackColor.IsEmpty ? Card : e.Item.BackColor));
                e.Graphics.FillRectangle(brush, e.Item.Selected && e.Item.Enabled ? rect : new Rectangle(Point.Empty, e.Item.Size));
            }
        }

        private sealed class DarkMenuColours : ProfessionalColorTable
        {
            public override Color ToolStripDropDownBackground => Card;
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
            var box = new Rectangle(0, (Height - size) / 2, size - 1, size - 1);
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
                var textRect = new Rectangle(size + Gap, 0, Width - size - Gap, Height);
                TextRenderer.DrawText(g, Text, Font, textRect, Enabled ? ForeColor : DarkTheme.DimText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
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
    }
}

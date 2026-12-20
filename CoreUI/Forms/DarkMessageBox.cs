using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace Day2eEditor
{
    /// <summary>
    /// The editor's message box: takes the same arguments and gives the same results as
    /// MessageBox.Show, but is drawn dark like the rest of the editor (Windows draws its own box light).
    /// </summary>
    public partial class DarkMessageBox : DarkDialog
    {
        private MessageBoxButtons _buttons;
        private string _text = "";
        // Read before the box is shown, when every control's Visible still reads false
        private bool _hasIcon;

        public DarkMessageBox()
        {
            InitializeComponent();
        }

        #region Show
        public static DialogResult Show(string text) =>
            Show(text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(string text, string caption) =>
            Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons) =>
            Show(text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) =>
            Show(text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) =>
            ShowCore(null, null, text, caption, buttons, icon, defaultButton);

        public static DialogResult Show(IWin32Window owner, string text) =>
            ShowCore(owner, null, text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(IWin32Window owner, string text, string caption) =>
            ShowCore(owner, null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons) =>
            ShowCore(owner, null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) =>
            ShowCore(owner, null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) =>
            ShowCore(owner, null, text, caption, buttons, icon, defaultButton);

        /// <summary>Shows the box with its top-left corner at a screen point (kept on screen), such as the mouse.</summary>
        public static DialogResult ShowAt(Point location, string text, string caption,
            MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.None) =>
            ShowCore(null, location, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);

        private static DialogResult ShowCore(IWin32Window? owner, Point? location, string text, string caption,
            MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            Form? ownerForm = owner as Form ?? Control.FromHandle(owner?.Handle ?? IntPtr.Zero)?.FindForm() ?? FindOwner();

            // Like MessageBox.Show, this can be called from any thread: the box is shown on the owner's
            if (ownerForm != null && ownerForm.InvokeRequired)
                return (DialogResult)ownerForm.Invoke(() => ShowCore(ownerForm, location, text, caption, buttons, icon, defaultButton));

            using var box = new DarkMessageBox();
            box.Setup(text ?? "", caption ?? "", buttons, icon, defaultButton);
            box.Place(ownerForm, location);
            PlaySound(icon);
            DialogResult result = ownerForm != null ? box.ShowDialog(ownerForm) : box.ShowDialog();
            return box.MapResult(result);
        }

        // The window the user is working in: the active one, or failing that the top visible one
        private static Form? FindOwner()
        {
            Form? active = Form.ActiveForm;
            if (active != null && !active.IsDisposed)
                return active.IsMdiChild ? active.MdiParent : active;
            return Application.OpenForms.Cast<Form>().LastOrDefault(f => f.Visible && !f.IsDisposed && !f.IsMdiChild && f is not DarkMessageBox);
        }
        #endregion

        #region Setup
        private void Setup(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            _buttons = buttons;
            _text = text;
            Text = caption;
            MessageL.Text = text;

            Image? image = IconFor(icon);
            IconPB.Image = image;
            _hasIcon = image != null;
            IconPB.Visible = _hasIcon;

            // Button1 is on the left, as in Windows' box
            var choices = ChoicesFor(buttons);
            Button[] slots = { Button1, Button2, Button3 };
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i].Visible = i < choices.Length;
                if (i < choices.Length)
                {
                    slots[i].Text = choices[i].Text;
                    slots[i].Tag = choices[i].Result;
                }
            }

            // Esc closes as Cancel when there is one, as OK on a box with only OK; a Yes/No box has no way out
            // but its buttons, so it gets no close box, the same as Windows'
            Button? cancel = slots.Take(choices.Length).FirstOrDefault(b => (DialogResult)b.Tag! == DialogResult.Cancel)
                ?? (buttons == MessageBoxButtons.OK ? Button1 : null);
            CancelButton = cancel;
            ControlBox = cancel != null;

            int defaultIndex = defaultButton switch
            {
                MessageBoxDefaultButton.Button2 => 1,
                MessageBoxDefaultButton.Button3 => 2,
                _ => 0
            };
            if (defaultIndex >= choices.Length)
                defaultIndex = 0;
            Button accept = slots[defaultIndex];
            AcceptButton = accept;
            accept.BackColor = DarkTheme.Accent;
            accept.ForeColor = DarkTheme.AccentText;
            accept.FlatAppearance.MouseOverBackColor = Color.FromArgb(110, 207, 255);
            ActiveControl = accept;

            LayoutBox();
        }

        private static (string Text, DialogResult Result)[] ChoicesFor(MessageBoxButtons buttons) => buttons switch
        {
            MessageBoxButtons.OKCancel => new[] { ("OK", DialogResult.OK), ("Cancel", DialogResult.Cancel) },
            MessageBoxButtons.YesNo => new[] { ("Yes", DialogResult.Yes), ("No", DialogResult.No) },
            MessageBoxButtons.YesNoCancel => new[] { ("Yes", DialogResult.Yes), ("No", DialogResult.No), ("Cancel", DialogResult.Cancel) },
            MessageBoxButtons.RetryCancel => new[] { ("Retry", DialogResult.Retry), ("Cancel", DialogResult.Cancel) },
            MessageBoxButtons.AbortRetryIgnore => new[] { ("Abort", DialogResult.Abort), ("Retry", DialogResult.Retry), ("Ignore", DialogResult.Ignore) },
            MessageBoxButtons.CancelTryContinue => new[] { ("Cancel", DialogResult.Cancel), ("Try Again", DialogResult.TryAgain), ("Continue", DialogResult.Continue) },
            _ => new[] { ("OK", DialogResult.OK) }
        };

        // MessageBoxIcon has several names for each picture (Error = Hand = Stop and so on), so go by value
        private static Image? IconFor(MessageBoxIcon icon) => (int)icon switch
        {
            0x10 => SystemIcons.Error.ToBitmap(),
            0x20 => SystemIcons.Question.ToBitmap(),
            0x30 => SystemIcons.Warning.ToBitmap(),
            0x40 => SystemIcons.Information.ToBitmap(),
            _ => null
        };

        private static void PlaySound(MessageBoxIcon icon)
        {
            switch ((int)icon)
            {
                case 0x10: SystemSounds.Hand.Play(); break;
                case 0x20: SystemSounds.Question.Play(); break;
                case 0x30: SystemSounds.Exclamation.Play(); break;
                case 0x40: SystemSounds.Asterisk.Play(); break;
                default: SystemSounds.Beep.Play(); break;
            }
        }
        #endregion

        #region Layout
        // Sizes the box to its text: wide text wraps, and very long text scrolls instead of running off the screen
        private void LayoutBox()
        {
            int margin = LogicalToDeviceUnits(20);
            int gap = LogicalToDeviceUnits(16);
            Rectangle screen = Screen.FromPoint(Cursor.Position).WorkingArea;

            int maxTextWidth = Math.Min(LogicalToDeviceUnits(520), screen.Width - LogicalToDeviceUnits(160));
            MessageL.MaximumSize = new Size(maxTextWidth, 0);
            Size textSize = MessageL.GetPreferredSize(new Size(maxTextWidth, 0));

            int textLeft = _hasIcon ? IconPB.Right + gap : margin;
            int maxTextHeight = screen.Height * 6 / 10;
            bool scrolls = textSize.Height > maxTextHeight;
            int panelWidth = textSize.Width + (scrolls ? SystemInformation.VerticalScrollBarWidth : 0);
            int panelHeight = Math.Min(textSize.Height, maxTextHeight);

            // One short line sits level with the middle of the icon
            int contentHeight = Math.Max(panelHeight, _hasIcon ? IconPB.Height : 0);
            int panelTop = margin + (contentHeight - panelHeight) / 2;
            TextPanel.Bounds = new Rectangle(textLeft, panelTop, panelWidth, panelHeight);
            IconPB.Top = margin + (contentHeight - IconPB.Height) / 2;

            Size buttonsSize = ButtonPanel.GetPreferredSize(Size.Empty);
            int width = Math.Max(textLeft + panelWidth + margin, buttonsSize.Width);
            width = Math.Max(width, LogicalToDeviceUnits(260));
            ClientSize = new Size(width, margin + contentHeight + margin + buttonsSize.Height);
        }

        private void Place(Form? owner, Point? location)
        {
            Rectangle screen;
            Point topLeft;
            if (location is Point at)
            {
                screen = Screen.FromPoint(at).WorkingArea;
                topLeft = at;
            }
            else if (owner != null && owner.Visible && owner.WindowState != FormWindowState.Minimized)
            {
                Rectangle area = owner.Bounds;
                screen = Screen.FromRectangle(area).WorkingArea;
                topLeft = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
            }
            else
            {
                screen = Screen.FromPoint(Cursor.Position).WorkingArea;
                topLeft = new Point(screen.Left + (screen.Width - Width) / 2, screen.Top + (screen.Height - Height) / 2);
            }
            // Keep the whole box on the screen
            topLeft.X = Math.Max(screen.Left, Math.Min(topLeft.X, screen.Right - Width));
            topLeft.Y = Math.Max(screen.Top, Math.Min(topLeft.Y, screen.Bottom - Height));
            Location = topLeft;
        }
        #endregion

        #region Events
        private void ResultButton_Click(object sender, EventArgs e)
        {
            if (sender is Button { Tag: DialogResult result })
            {
                DialogResult = result;
                Close();
            }
        }

        // Ctrl+C copies the caption and message, as it does in Windows' box
        private void DarkMessageBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                try
                {
                    Clipboard.SetText($"{Text}{Environment.NewLine}{Environment.NewLine}{_text}");
                }
                catch (System.Runtime.InteropServices.ExternalException)
                {
                    // The clipboard is held by another program; nothing to copy into
                }
                e.Handled = true;
            }
        }

        // A box with no Cancel (Yes/No) can only be closed with its buttons; Alt+F4 doesn't close it either
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && CancelButton == null && DialogResult is DialogResult.None or DialogResult.Cancel)
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        // The close box and Esc give Cancel; on a box with only OK that means OK, as in Windows' box
        private DialogResult MapResult(DialogResult result)
        {
            if (result == DialogResult.Cancel && _buttons == MessageBoxButtons.OK)
                return DialogResult.OK;
            return result;
        }
        #endregion
    }
}

using Day2eEditor;
using System.Runtime.InteropServices;
using System.Text;

namespace DayZFileManagerPlugin
{
    public enum ConflictChoice
    {
        KeepLocal,
        UseServer,
        Skip,
        CancelAll
    }

    // Shows the local and server copies of a file side by side, with the differing lines
    // highlighted, and lets the user pick which copy is kept. Layout is in the designer file.
    public partial class FileConflictForm : Form
    {
        // Colours used inside the comparison text (the controls' own colours are set in the designer)
        private static readonly Color TextLight = SystemColors.Control;
        private static readonly Color ChangedBack = Color.FromArgb(95, 78, 20);
        private static readonly Color LocalOnlyBack = Color.FromArgb(28, 82, 45);
        private static readonly Color ServerOnlyBack = Color.FromArgb(30, 62, 105);
        private static readonly Color FillerBack = Color.FromArgb(45, 45, 48);

        // Above this many cells the line-by-line comparison would be too slow, so the
        // differing middle part is shown as one changed block instead
        private const long MaxDiffCells = 4_000_000;

        private readonly FormController _controller;
        private readonly List<int> _diffStarts = new();
        private int _currentDiff = -1;
        private bool _syncingScroll;
        private string _summaryText = string.Empty;

        public ConflictChoice Choice { get; private set; } = ConflictChoice.Skip;

        // Used by the Visual Studio designer
        public FileConflictForm()
        {
            InitializeComponent();

            // Title bar drag, double-click maximise, close button and resize grip, as on the other forms.
            // Closing with X leaves Choice as Skip.
            _controller = new FormController(
                this,
                TitlePanel,
                ResizePanel,
                TitleLabel,
                null,
                CloseButton,
                null
            );
            Disposed += (s, e) => _controller.Dispose();
        }

        public FileConflictForm(
            string displayName,
            string reason,
            string localPath,
            string serverCopyPath,
            DateTime serverModifiedUtc)
            : this()
        {
            var localInfo = new FileInfo(localPath);
            var serverInfo = new FileInfo(serverCopyPath);

            Text = $"File conflict - {displayName}";
            TitleLabel.Text = $"File Conflict - {displayName}";
            reasonLabel.Text = reason;
            localHeaderLabel.Text =
                $"Your copy (waiting to upload)  -  saved {localInfo.LastWriteTime:yyyy-MM-dd HH:mm:ss}  -  {FormatSize(localInfo.Length)}";
            serverHeaderLabel.Text =
                $"Server copy  -  changed {serverModifiedUtc.ToLocalTime():yyyy-MM-dd HH:mm:ss}  -  {FormatSize(serverInfo.Length)}";

            // Not listed in the designer's events, so hooked up here
            localRichTextBox.MouseWheel += localRichTextBox_VScroll;
            serverRichTextBox.MouseWheel += serverRichTextBox_VScroll;

            LoadComparison(localPath, serverCopyPath);
        }

        // -----------------------------
        // Event handlers
        // -----------------------------

        private void keepLocalButton_Click(object? sender, EventArgs e) => Finish(ConflictChoice.KeepLocal);
        private void useServerButton_Click(object? sender, EventArgs e) => Finish(ConflictChoice.UseServer);
        private void skipButton_Click(object? sender, EventArgs e) => Finish(ConflictChoice.Skip);
        private void stopButton_Click(object? sender, EventArgs e) => Finish(ConflictChoice.CancelAll);
        private void nextDiffButton_Click(object? sender, EventArgs e) => GoToNextDifference();
        private void FileConflictForm_Shown(object? sender, EventArgs e) => GoToNextDifference();
        private void localRichTextBox_VScroll(object? sender, EventArgs e) => SyncScroll(localRichTextBox, serverRichTextBox);
        private void serverRichTextBox_VScroll(object? sender, EventArgs e) => SyncScroll(serverRichTextBox, localRichTextBox);

        private void FileConflictForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3)
            {
                GoToNextDifference();
                e.Handled = true;
            }
        }

        private void Finish(ConflictChoice choice)
        {
            Choice = choice;
            DialogResult = DialogResult.OK;
            Close();
        }

        // -----------------------------
        // Comparison
        // -----------------------------

        private enum RowKind { Same, Changed, LocalOnly, ServerOnly }

        private readonly record struct DiffRow(string? Local, string? Server, RowKind Kind);

        private void LoadComparison(string localPath, string serverCopyPath)
        {
            byte[] localBytes = File.ReadAllBytes(localPath);
            byte[] serverBytes = File.ReadAllBytes(serverCopyPath);

            if (LooksBinary(localBytes) || LooksBinary(serverBytes))
            {
                localRichTextBox.Text = "This file isn't text, so its contents can't be shown.";
                serverRichTextBox.Text = localRichTextBox.Text;
                SetSummary("Binary file: compare the dates and sizes above");
                nextDiffButton.Enabled = false;
                return;
            }

            string[] localLines = SplitLines(Encoding.UTF8.GetString(localBytes));
            string[] serverLines = SplitLines(Encoding.UTF8.GetString(serverBytes));

            var rows = BuildRows(localLines, serverLines);

            int changedLines = 0;
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i].Kind == RowKind.Same)
                    continue;

                changedLines++;
                if (i == 0 || rows[i - 1].Kind == RowKind.Same)
                    _diffStarts.Add(i);
            }

            localRichTextBox.Rtf = BuildRtf(rows, local: true);
            serverRichTextBox.Rtf = BuildRtf(rows, local: false);

            if (_diffStarts.Count == 0)
            {
                SetSummary("The text is the same (only spacing or line endings differ)");
                nextDiffButton.Enabled = false;
            }
            else
            {
                SetSummary($"{changedLines} line(s) differ in {_diffStarts.Count} place(s)");
            }
        }

        private void SetSummary(string text)
        {
            _summaryText = text;
            summaryLabel.Text = text;
        }

        private static List<DiffRow> BuildRows(string[] a, string[] b)
        {
            var rows = new List<DiffRow>();

            // Matching lines at the start and end are common and cheap to skip
            int prefix = 0;
            while (prefix < a.Length && prefix < b.Length && a[prefix] == b[prefix])
                prefix++;

            int suffix = 0;
            while (suffix < a.Length - prefix && suffix < b.Length - prefix &&
                   a[a.Length - 1 - suffix] == b[b.Length - 1 - suffix])
                suffix++;

            for (int i = 0; i < prefix; i++)
                rows.Add(new DiffRow(a[i], b[i], RowKind.Same));

            int aMid = a.Length - prefix - suffix;
            int bMid = b.Length - prefix - suffix;

            if ((long)aMid * bMid <= MaxDiffCells)
            {
                AddMiddleRows(rows, a, prefix, aMid, b, prefix, bMid);
            }
            else
            {
                AddChangedBlock(rows,
                    a.Skip(prefix).Take(aMid).ToList(),
                    b.Skip(prefix).Take(bMid).ToList());
            }

            for (int i = 0; i < suffix; i++)
                rows.Add(new DiffRow(a[a.Length - suffix + i], b[b.Length - suffix + i], RowKind.Same));

            return rows;
        }

        // Longest-common-subsequence over the lines that differ, then pairs up the removed
        // and added lines between matches so they show side by side
        private static void AddMiddleRows(List<DiffRow> rows, string[] a, int aStart, int aLen, string[] b, int bStart, int bLen)
        {
            var lcs = new int[aLen + 1, bLen + 1];
            for (int i = aLen - 1; i >= 0; i--)
            {
                for (int j = bLen - 1; j >= 0; j--)
                {
                    lcs[i, j] = a[aStart + i] == b[bStart + j]
                        ? lcs[i + 1, j + 1] + 1
                        : Math.Max(lcs[i + 1, j], lcs[i, j + 1]);
                }
            }

            var pendingLocal = new List<string>();
            var pendingServer = new List<string>();
            int x = 0, y = 0;

            while (x < aLen || y < bLen)
            {
                if (x < aLen && y < bLen && a[aStart + x] == b[bStart + y])
                {
                    AddChangedBlock(rows, pendingLocal, pendingServer);
                    pendingLocal.Clear();
                    pendingServer.Clear();
                    rows.Add(new DiffRow(a[aStart + x], b[bStart + y], RowKind.Same));
                    x++;
                    y++;
                }
                else if (y >= bLen || (x < aLen && lcs[x + 1, y] >= lcs[x, y + 1]))
                {
                    pendingLocal.Add(a[aStart + x]);
                    x++;
                }
                else
                {
                    pendingServer.Add(b[bStart + y]);
                    y++;
                }
            }

            AddChangedBlock(rows, pendingLocal, pendingServer);
        }

        private static void AddChangedBlock(List<DiffRow> rows, List<string> local, List<string> server)
        {
            int paired = Math.Min(local.Count, server.Count);
            for (int i = 0; i < paired; i++)
                rows.Add(new DiffRow(local[i], server[i], RowKind.Changed));
            for (int i = paired; i < local.Count; i++)
                rows.Add(new DiffRow(local[i], null, RowKind.LocalOnly));
            for (int i = paired; i < server.Count; i++)
                rows.Add(new DiffRow(null, server[i], RowKind.ServerOnly));
        }

        // Both boxes get one line per row (blank filler where a side has no line), so the
        // same line number is the same row on both sides and scrolling can stay in step
        private static string BuildRtf(List<DiffRow> rows, bool local)
        {
            var sb = new StringBuilder(rows.Count * 40);
            sb.Append(@"{\rtf1\ansi\deff0{\fonttbl{\f0\fmodern Consolas;}}");
            sb.Append(@"{\colortbl;");
            AppendColor(sb, TextLight);      // 1
            AppendColor(sb, ChangedBack);    // 2
            AppendColor(sb, LocalOnlyBack);  // 3
            AppendColor(sb, ServerOnlyBack); // 4
            AppendColor(sb, FillerBack);     // 5
            AppendColor(sb, Color.Gray);     // 6
            sb.Append('}');
            sb.Append(@"\f0\fs18\cf1 ");

            int lineNumber = 0;
            foreach (var row in rows)
            {
                string? text = local ? row.Local : row.Server;

                int highlight = row.Kind switch
                {
                    RowKind.Same => 0,
                    RowKind.Changed => 2,
                    RowKind.LocalOnly => local ? 3 : 5,
                    RowKind.ServerOnly => local ? 5 : 4,
                    _ => 0
                };

                string number = text == null ? new string(' ', 6) : (++lineNumber).ToString().PadLeft(5) + " ";
                sb.Append(@"\cf6 ").Append(number).Append(@"\cf1 ");
                sb.Append(@"\highlight").Append(highlight).Append(' ');
                AppendEscaped(sb, text ?? string.Empty);
                sb.Append(@"\highlight0\par").AppendLine();
            }

            sb.Append('}');
            return sb.ToString();
        }

        private static void AppendColor(StringBuilder sb, Color c)
        {
            sb.Append(@"\red").Append(c.R).Append(@"\green").Append(c.G).Append(@"\blue").Append(c.B).Append(';');
        }

        private static void AppendEscaped(StringBuilder sb, string text)
        {
            foreach (char ch in text)
            {
                switch (ch)
                {
                    case '\\': sb.Append(@"\\"); break;
                    case '{': sb.Append(@"\{"); break;
                    case '}': sb.Append(@"\}"); break;
                    case '\t': sb.Append("    "); break;
                    default:
                        if (ch < 0x20)
                            continue;
                        if (ch > 0x7e)
                            sb.Append(@"\u").Append((short)ch).Append('?');
                        else
                            sb.Append(ch);
                        break;
                }
            }
        }

        private static string[] SplitLines(string text)
        {
            if (text.Length > 0 && text[0] == '﻿')
                text = text.Substring(1);

            return text.Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd('\n').Split('\n');
        }

        private static bool LooksBinary(byte[] bytes)
        {
            int check = Math.Min(bytes.Length, 8000);
            for (int i = 0; i < check; i++)
            {
                if (bytes[i] == 0)
                    return true;
            }
            return false;
        }

        private static string FormatSize(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} bytes";
            if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:0.0} KB";
            return $"{bytes / (1024.0 * 1024.0):0.0} MB";
        }

        // -----------------------------
        // Navigation and scrolling
        // -----------------------------

        private void GoToNextDifference()
        {
            if (_diffStarts.Count == 0)
                return;

            _currentDiff = (_currentDiff + 1) % _diffStarts.Count;
            int line = Math.Max(0, _diffStarts[_currentDiff] - 3);

            ScrollToLine(localRichTextBox, line);
            ScrollToLine(serverRichTextBox, line);
            summaryLabel.Text = $"{_summaryText}  (showing {_currentDiff + 1} of {_diffStarts.Count})";
        }

        private static void ScrollToLine(RichTextBox box, int line)
        {
            int current = SendMessage(box.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero).ToInt32();
            SendMessage(box.Handle, EM_LINESCROLL, IntPtr.Zero, new IntPtr(line - current));
        }

        private void SyncScroll(RichTextBox source, RichTextBox target)
        {
            if (_syncingScroll)
                return;

            _syncingScroll = true;
            try
            {
                int sourceLine = SendMessage(source.Handle, EM_GETFIRSTVISIBLELINE, IntPtr.Zero, IntPtr.Zero).ToInt32();
                ScrollToLine(target, sourceLine);
            }
            finally
            {
                _syncingScroll = false;
            }
        }

        private const int EM_GETFIRSTVISIBLELINE = 0x00CE;
        private const int EM_LINESCROLL = 0x00B6;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
    }
}

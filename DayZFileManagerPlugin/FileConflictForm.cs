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
    // highlighted, and lets the user pick which copy is kept
    public sealed class FileConflictForm : Form
    {
        private static readonly Color BackDark = Color.FromArgb(30, 30, 30);
        private static readonly Color PanelDark = Color.FromArgb(40, 40, 40);
        private static readonly Color TextLight = Color.Gainsboro;
        private static readonly Color ChangedBack = Color.FromArgb(95, 78, 20);
        private static readonly Color LocalOnlyBack = Color.FromArgb(28, 82, 45);
        private static readonly Color ServerOnlyBack = Color.FromArgb(30, 62, 105);
        private static readonly Color FillerBack = Color.FromArgb(48, 48, 48);

        // Above this many cells the line-by-line comparison would be too slow, so the
        // differing middle part is shown as one changed block instead
        private const long MaxDiffCells = 4_000_000;

        private readonly RichTextBox _localBox;
        private readonly RichTextBox _serverBox;
        private readonly Label _summaryLabel;
        private readonly Button _nextDiffButton;
        private readonly List<int> _diffStarts = new();
        private int _currentDiff = -1;
        private bool _syncingScroll;

        public ConflictChoice Choice { get; private set; } = ConflictChoice.Skip;

        public FileConflictForm(
            string displayName,
            string reason,
            string localPath,
            string serverCopyPath,
            DateTime serverModifiedUtc)
        {
            Text = $"File conflict - {displayName}";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1300, 800);
            MinimumSize = new Size(800, 450);
            BackColor = BackDark;
            ForeColor = TextLight;
            ShowInTaskbar = false;
            KeyPreview = true;

            var reasonLabel = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 48,
                Padding = new Padding(8, 8, 8, 0),
                Text = reason,
                ForeColor = TextLight
            };

            var localInfo = new FileInfo(localPath);
            var serverInfo = new FileInfo(serverCopyPath);

            _localBox = CreateTextBox();
            _serverBox = CreateTextBox();

            var columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(6, 0, 6, 0)
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            columns.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            columns.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            columns.Controls.Add(CreateHeader(
                $"Your copy (waiting to upload)  -  saved {localInfo.LastWriteTime:yyyy-MM-dd HH:mm:ss}  -  {FormatSize(localInfo.Length)}",
                LocalOnlyBack), 0, 0);
            columns.Controls.Add(CreateHeader(
                $"Server copy  -  changed {serverModifiedUtc.ToLocalTime():yyyy-MM-dd HH:mm:ss}  -  {FormatSize(serverInfo.Length)}",
                ServerOnlyBack), 1, 0);
            columns.Controls.Add(_localBox, 0, 1);
            columns.Controls.Add(_serverBox, 1, 1);

            _summaryLabel = new Label
            {
                AutoSize = true,
                Margin = new Padding(10, 9, 10, 0),
                ForeColor = TextLight
            };

            _nextDiffButton = CreateButton("Next difference (F3)", (_, _) => GoToNextDifference());

            var keepLocalButton = CreateButton("Keep my copy (upload it)", (_, _) => Finish(ConflictChoice.KeepLocal));
            var useServerButton = CreateButton("Use the server copy (download it)", (_, _) => Finish(ConflictChoice.UseServer));
            var skipButton = CreateButton("Skip this file", (_, _) => Finish(ConflictChoice.Skip));
            var stopButton = CreateButton("Stop", (_, _) => Finish(ConflictChoice.CancelAll));

            var leftButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            leftButtons.Controls.Add(_nextDiffButton);
            leftButtons.Controls.Add(_summaryLabel);

            var rightButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };
            rightButtons.Controls.Add(keepLocalButton);
            rightButtons.Controls.Add(useServerButton);
            rightButtons.Controls.Add(skipButton);
            rightButtons.Controls.Add(stopButton);

            var buttonBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                Padding = new Padding(6),
                BackColor = PanelDark
            };
            buttonBar.Controls.Add(leftButtons);
            buttonBar.Controls.Add(rightButtons);

            var legend = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 22,
                Padding = new Padding(8, 3, 8, 0),
                Text = "Yellow: line differs    Green: only in your copy    Blue: only in the server copy    Grey: no matching line",
                ForeColor = Color.DarkGray
            };

            Controls.Add(columns);
            Controls.Add(legend);
            Controls.Add(buttonBar);
            Controls.Add(reasonLabel);

            CancelButton = skipButton;

            _localBox.VScroll += (_, _) => SyncScroll(_localBox, _serverBox);
            _serverBox.VScroll += (_, _) => SyncScroll(_serverBox, _localBox);
            _localBox.MouseWheel += (_, _) => SyncScroll(_localBox, _serverBox);
            _serverBox.MouseWheel += (_, _) => SyncScroll(_serverBox, _localBox);
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.F3)
                {
                    GoToNextDifference();
                    e.Handled = true;
                }
            };

            LoadComparison(localPath, serverCopyPath);
            Shown += (_, _) => GoToNextDifference();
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
                _localBox.Text = "This file isn't text, so its contents can't be shown.";
                _serverBox.Text = _localBox.Text;
                _summaryLabel.Text = "Binary file: compare the dates and sizes above";
                _nextDiffButton.Enabled = false;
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

            _localBox.Rtf = BuildRtf(rows, local: true);
            _serverBox.Rtf = BuildRtf(rows, local: false);

            if (_diffStarts.Count == 0)
            {
                _summaryLabel.Text = "The text is the same (only spacing or line endings differ)";
                _nextDiffButton.Enabled = false;
            }
            else
            {
                _summaryLabel.Text = $"{changedLines} line(s) differ in {_diffStarts.Count} place(s)";
            }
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

            ScrollToLine(_localBox, line);
            ScrollToLine(_serverBox, line);
            _summaryLabel.Text = _summaryLabel.Text.Split("  (")[0] + $"  (showing {_currentDiff + 1} of {_diffStarts.Count})";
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

        // -----------------------------
        // Control helpers
        // -----------------------------

        private static RichTextBox CreateTextBox()
        {
            return new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = false,
                DetectUrls = false,
                BorderStyle = BorderStyle.None,
                BackColor = BackDark,
                ForeColor = TextLight,
                Font = new Font("Consolas", 9f),
                ScrollBars = RichTextBoxScrollBars.ForcedBoth,
                Margin = new Padding(3)
            };
        }

        private static Label CreateHeader(string text, Color accent)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = accent,
                ForeColor = Color.White,
                Padding = new Padding(6, 0, 0, 0),
                Margin = new Padding(3, 3, 3, 0)
            };
        }

        private static Button CreateButton(string text, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 63, 65),
                ForeColor = TextLight,
                Margin = new Padding(4, 2, 4, 2),
                Height = 30
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
            button.Click += onClick;
            return button;
        }
    }
}

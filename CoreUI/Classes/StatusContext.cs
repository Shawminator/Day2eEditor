using System;
using System.IO;
using System.Windows.Forms;

namespace Day2eEditor
{
    /// <summary>
    /// Puts what a plugin is showing into the main window's status bar, next to the project name
    /// </summary>
    public static class StatusContext
    {
        /// <summary>Shows text in the status bar; an empty string hides that part.</summary>
        public static void Set(string text)
        {
            try
            {
                AppServices.GetRequired<IHostShell>()?.SetContextText(text ?? "");
            }
            catch (InvalidOperationException)
            {
                // No host window registered (a test harness): nothing to show it in
            }
        }

        /// <summary>
        /// Shows the file the selected node belongs to: the nearest node up the tree named like a file
        /// (every plugin names its file nodes after the file). <paramref name="detail"/> can add something
        /// about that file node, such as how many entries it holds.
        /// </summary>
        public static void ShowFileOf(TreeNode? node, Func<TreeNode, string?>? detail = null)
        {
            for (TreeNode? n = node; n != null; n = n.Parent)
            {
                if (!LooksLikeFile(n.Text))
                    continue;
                string? extra = detail?.Invoke(n);
                Set(string.IsNullOrEmpty(extra) ? n.Text : $"{n.Text}  ·  {extra}");
                return;
            }
            Set("");
        }

        private static bool LooksLikeFile(string? text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;
            string ext = Path.GetExtension(text);
            return ext.Equals(".xml", StringComparison.OrdinalIgnoreCase)
                || ext.Equals(".json", StringComparison.OrdinalIgnoreCase)
                || ext.Equals(".txt", StringComparison.OrdinalIgnoreCase)
                || ext.Equals(".csv", StringComparison.OrdinalIgnoreCase);
        }
    }
}

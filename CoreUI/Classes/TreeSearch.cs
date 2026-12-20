namespace Day2eEditor
{
    /// <summary>What happened when moving to the next search match.</summary>
    public enum TreeSearchStep
    {
        /// <summary>A match was selected.</summary>
        Moved,
        /// <summary>Nothing matches the search text.</summary>
        NoMatches,
        /// <summary>The last match is already selected and wrapping is off.</summary>
        AtEnd
    }

    /// <summary>
    /// Find and Find next for a tree view: finds every node whose text contains the search text and steps
    /// through them. Each step only closes the folders the previous match opened, so jumping between matches
    /// stays quick on large trees and leaves folders the user opened alone.
    /// </summary>
    public sealed class TreeSearch
    {
        private readonly TreeView _tree;
        private readonly List<TreeNode> _matches = new();
        private List<TreeNode> _openedForMatch = new();
        private int _index = -1;
        private string _text = "";

        public TreeSearch(TreeView tree)
        {
            _tree = tree;
        }

        /// <summary>Number of matches from the last search.</summary>
        public int Count => _matches.Count;

        /// <summary>Searches the whole tree and selects the first match. Returns false when nothing matches.</summary>
        public bool Find(string text)
        {
            _text = (text ?? "").Trim();
            _matches.Clear();
            _index = -1;
            if (_text.Length == 0)
                return false;

            Collect(_tree.Nodes);
            if (_matches.Count == 0)
                return false;

            _index = 0;
            Select(_matches[0]);
            return true;
        }

        /// <summary>
        /// Selects the next match. Starts a new search if the text has changed since the last one.
        /// With wrap on, the match after the last one is the first again.
        /// </summary>
        public TreeSearchStep Next(string text, bool wrap)
        {
            // Matching ignores case, so only a real change of text starts a new search
            if (!string.Equals((text ?? "").Trim(), _text, StringComparison.OrdinalIgnoreCase) || _index < 0)
                return Find(text) ? TreeSearchStep.Moved : TreeSearchStep.NoMatches;

            // Drop matches deleted from the tree since the search, keeping our place
            TreeNode? current = _index < _matches.Count ? _matches[_index] : null;
            _matches.RemoveAll(n => n.TreeView != _tree);
            _index = current != null ? _matches.IndexOf(current) : -1;
            if (_matches.Count == 0)
                return TreeSearchStep.NoMatches;

            if (_index + 1 >= _matches.Count)
            {
                if (!wrap)
                    return TreeSearchStep.AtEnd;
                _index = -1;
            }
            _index++;
            Select(_matches[_index]);
            return TreeSearchStep.Moved;
        }

        private void Collect(TreeNodeCollection nodes)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Text.IndexOf(_text, StringComparison.OrdinalIgnoreCase) >= 0)
                    _matches.Add(node);
                if (node.Nodes.Count > 0)
                    Collect(node.Nodes);
            }
        }

        private void Select(TreeNode node)
        {
            // Folders that have to open to show this match, deepest first. A folder the previous match
            // opened stays on the list, so it is closed again when the search moves away from it.
            var opened = new List<TreeNode>();
            for (TreeNode? parent = node.Parent; parent != null; parent = parent.Parent)
                if (!parent.IsExpanded || _openedForMatch.Contains(parent))
                    opened.Add(parent);

            _tree.BeginUpdate();
            try
            {
                // Select first, so closing the previous match's folders doesn't move the selection
                _tree.SelectedNode = node;
                node.EnsureVisible();
                foreach (TreeNode old in _openedForMatch)
                    if (old.TreeView == _tree && !opened.Contains(old))
                        old.Collapse(true);
            }
            finally
            {
                _tree.EndUpdate();
            }
            _openedForMatch = opened;
            node.EnsureVisible();

            // Give the tree focus so the match shows in the blue selection colour, not the faint grey
            // Windows uses for a tree without focus
            _tree.Focus();
        }
    }
}

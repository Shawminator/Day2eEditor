using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ExpansionPlugin
{
    /// <summary>
    /// Template for a UI Control implementing IUIHandler
    /// TODO: Replace 'ClassType' with your actual data type
    /// </summary>
    public partial class ExpansionQuestNPCDataEmotesControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private ExpansionQuestNPCData _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public ExpansionQuestNPCDataEmotesControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Returns the UserControl instance
        /// </summary>
        public Control GetControl() => this;

        /// <summary>
        /// Loads data into the control and stores the selected tree nodes
        /// </summary>
        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _data = data as ExpansionQuestNPCData ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            // The file stores Core's EmoteConstants values, so list those (including None)
            List<EmoteConstants> emoteList = Enum.GetValues(typeof(EmoteConstants))
                .Cast<EmoteConstants>()
                .ToList();

            NPCEmoteIDCB.DataSource = new List<EmoteConstants>(emoteList);
            NPCInteractionEmoteIDCB.DataSource = new List<EmoteConstants>(emoteList);
            NPCQuestCancelEmoteIDCB.DataSource = new List<EmoteConstants>(emoteList);
            NPCQuestStartEmoteIDCB.DataSource = new List<EmoteConstants>(emoteList);
            NPCQuestCompleteEmoteIDCB.DataSource = new List<EmoteConstants>(emoteList);

            NPCEmoteIDCB.SelectedItem = _data.NPCEmoteID ?? EmoteConstants.None;
            NPCEmoteIsStaticCB.Checked = _data.NPCEmoteIsStatic == 1;
            NPCInteractionEmoteIDCB.SelectedItem = _data.NPCInteractionEmoteID ?? EmoteConstants.None;
            NPCQuestCancelEmoteIDCB.SelectedItem = _data.NPCQuestCancelEmoteID ?? EmoteConstants.None;
            NPCQuestStartEmoteIDCB.SelectedItem = _data.NPCQuestStartEmoteID ?? EmoteConstants.None;
            NPCQuestCompleteEmoteIDCB.SelectedItem = _data.NPCQuestCompleteEmoteID ?? EmoteConstants.None;

            _suppressEvents = false;
        }

        #region Helper Methods
        /// <summary>
        /// Updates the TreeNode text based on current data
        /// </summary>
        private void UpdateTreeNodeText()
        {
            if (_nodes?.Any() == true)
            {
                // TODO: Update _nodes.Last().Text based on _data
            }
        }

        #endregion

        private void NPCEmoteIDCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || NPCEmoteIDCB.SelectedItem is not EmoteConstants emote) return;
            _data.NPCEmoteID = emote;
        }

        private void NPCEmoteIsStaticCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.NPCEmoteIsStatic = NPCEmoteIsStaticCB.Checked ? 1 : 0;
        }

        private void NPCInteractionEmoteIDCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || NPCInteractionEmoteIDCB.SelectedItem is not EmoteConstants emote) return;
            _data.NPCInteractionEmoteID = emote;
        }

        private void NPCQuestCancelEmoteIDCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || NPCQuestCancelEmoteIDCB.SelectedItem is not EmoteConstants emote) return;
            _data.NPCQuestCancelEmoteID = emote;
        }

        private void NPCQuestStartEmoteIDCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || NPCQuestStartEmoteIDCB.SelectedItem is not EmoteConstants emote) return;
            _data.NPCQuestStartEmoteID = emote;
        }

        private void NPCQuestCompleteEmoteIDCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents || NPCQuestCompleteEmoteIDCB.SelectedItem is not EmoteConstants emote) return;
            _data.NPCQuestCompleteEmoteID = emote;
        }
    }
}
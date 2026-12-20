using Day2eEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace ExpansionPlugin
{
    /// <summary>
    /// Template for a UI Control implementing IUIHandler
    /// TODO: Replace 'ClassType' with your actual data type
    /// </summary>
    public partial class ExpansionQuestQuestTextDialogueControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private ExpansionQuestQuest _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public ExpansionQuestQuestTextDialogueControl()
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
            _data = data as ExpansionQuestQuest ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;
            QuestTitleTB.Text = _data.Title;
            QuestTextTB.Text = _data.ObjectiveText;

            // Expansion expects exactly three description lines; pad a short list so the boxes
            // always have a line to write to (the padded list is saved with the file)
            _data.Descriptions ??= new BindingList<string>();
            if (_data.Descriptions.Count != 3)
            {
                Console.WriteLine($"Quest {_data.ID} has {_data.Descriptions.Count} description lines instead of 3. Save to fix the file.");
                if (_data.Descriptions.Count < 3)
                    DarkMessageBox.Show("Incorrect number of lines for description. Please save to fix the file.");
                else
                    DarkMessageBox.Show("This quest has more than 3 description lines. Only the first 3 are shown and edited.");
                while (_data.Descriptions.Count < 3)
                    _data.Descriptions.Add("");
            }
            QuestDescription1TB.Text = _data.Descriptions[0];
            QuestDescription2TB.Text = _data.Descriptions[1];
            QuestDescription3TB.Text = _data.Descriptions[2];

            _suppressEvents = false;
        }

        #region Helper Methods
        /// <summary>
        /// Updates the quest's tree node, which shows its title
        /// </summary>
        private void UpdateTreeNodeText()
        {
            TreeNode questNode = _nodes?.LastOrDefault()?.Parent;
            if (questNode != null)
                questNode.Text = $"ID {_data.ID} : {_data.Title}";
        }
        private void SetDescription(int index, string text)
        {
            if (_suppressEvents) return;
            _data.Descriptions[index] = text;
        }
        #endregion

        private void QuestTitleTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.Title = QuestTitleTB.Text;
            UpdateTreeNodeText();
        }
        private void QuestTextTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.ObjectiveText = QuestTextTB.Text;
        }
        private void QuestDescription1TB_TextChanged(object sender, EventArgs e) => SetDescription(0, QuestDescription1TB.Text);
        private void QuestDescription2TB_TextChanged(object sender, EventArgs e) => SetDescription(1, QuestDescription2TB.Text);
        private void QuestDescription3TB_TextChanged(object sender, EventArgs e) => SetDescription(2, QuestDescription3TB.Text);
    }
}
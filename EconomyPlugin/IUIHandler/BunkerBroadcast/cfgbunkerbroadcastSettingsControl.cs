using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace EconomyPlugin
{
    /// <summary>
    /// cfgbunkerbroadcast.json - bunkerSettings
    /// </summary>
    public partial class cfgbunkerbroadcastSettingsControl : UserControl, IUIHandler
    {
        private Type _parentType;
        private BunkerBroadcastSettings _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public cfgbunkerbroadcastSettingsControl()
        {
            InitializeComponent();
            // Index matches the game's lockCodeMode value
            lockCodeModeCB.Items.AddRange(new object[] { "Digits only (0-9)", "Digits and letters (0-9, a-z)" });
        }

        public Control GetControl() => this;

        public void LoadFromData(Type parentType, object data, List<TreeNode> selectedNodes)
        {
            _parentType = parentType;
            _data = data as BunkerBroadcastSettings ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            numberOfActiveNUD.Value = _data.numberOfActive ?? 2;
            lockCodeLengthNUD.Value = _data.lockCodeLength ?? 4;
            lockCodeModeCB.SelectedIndex = _data.lockCodeMode == 1 ? 1 : 0;

            _suppressEvents = false;
        }
        private void numberOfActiveNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.numberOfActive = (int)numberOfActiveNUD.Value;
        }
        private void lockCodeLengthNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.lockCodeLength = (int)lockCodeLengthNUD.Value;
        }
        private void lockCodeModeCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.lockCodeMode = lockCodeModeCB.SelectedIndex;
        }
    }
}

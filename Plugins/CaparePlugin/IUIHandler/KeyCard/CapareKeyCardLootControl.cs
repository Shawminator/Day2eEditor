using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// KeyCard door location - Loot section
    /// </summary>
    public partial class CapareKeyCardLootControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private KeyCardLocations _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareKeyCardLootControl()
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
            _data = data as KeyCardLocations ?? throw new InvalidCastException();
            _nodes = selectedNodes;

            _suppressEvents = true;

            SpawnLootOnInitCB.Checked = _data.SpawnLootOnInit;
            SetNUD(NumberOfLootPointsNUD, (decimal)_data.NumberOfLootPoints);
            SpawnSpecificLootCB.Checked = _data.SpawnSpecificLoot;

            _suppressEvents = false;
        }

        #region Helper Methods
        private void Changed()
        {
            DataChanged?.Invoke();
        }
        private static void SetNUD(NumericUpDown nud, decimal value)
        {
            nud.Value = Math.Clamp(value, nud.Minimum, nud.Maximum);
        }

        #endregion

        private void SpawnLootOnInitCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnLootOnInit = SpawnLootOnInitCB.Checked;
            Changed();
        }
        private void NumberOfLootPointsNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.NumberOfLootPoints = (int)NumberOfLootPointsNUD.Value;
            Changed();
        }
        private void SpawnSpecificLootCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SpawnSpecificLoot = SpawnSpecificLootCB.Checked;
            Changed();
        }
    }
}

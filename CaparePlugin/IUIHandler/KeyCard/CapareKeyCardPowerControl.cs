using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// KeyCard door location - Power / Inside Exit section
    /// </summary>
    public partial class CapareKeyCardPowerControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private KeyCardLocations _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareKeyCardPowerControl()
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

            RequiresPowerCB.Checked = _data.RequiresPower;
            HasInsidePointCB.Checked = _data.HasInsidePoint;
            SetNUD(inside_xNUD, (decimal)_data.inside_x);
            SetNUD(inside_yNUD, (decimal)_data.inside_y);
            SetNUD(inside_zNUD, (decimal)_data.inside_z);

            UpdateInsidePointEnabled();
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

        private void RequiresPowerCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.RequiresPower = RequiresPowerCB.Checked;
            Changed();
        }
        private void UpdateInsidePointEnabled()
        {
            inside_xNUD.Enabled = inside_yNUD.Enabled = inside_zNUD.Enabled = HasInsidePointCB.Checked;
        }
        private void HasInsidePointCB_CheckedChanged(object sender, EventArgs e)
        {
            UpdateInsidePointEnabled();
            if (_suppressEvents) return;
            _data.HasInsidePoint = HasInsidePointCB.Checked;
            Changed();
        }
        private void inside_xNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.inside_x = (float)inside_xNUD.Value;
            Changed();
        }
        private void inside_yNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.inside_y = (float)inside_yNUD.Value;
            Changed();
        }
        private void inside_zNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.inside_z = (float)inside_zNUD.Value;
            Changed();
        }
    }
}

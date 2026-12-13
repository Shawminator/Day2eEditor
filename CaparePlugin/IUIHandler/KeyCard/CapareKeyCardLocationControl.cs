using Day2eEditor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CaparePlugin
{
    /// <summary>
    /// KeyCard door location - Door section
    /// </summary>
    public partial class CapareKeyCardLocationControl : UserControl, IUIHandler
    {
        public event Action DataChanged;
        private Type _parentType;
        private KeyCardLocations _data;
        private List<TreeNode> _nodes;
        private bool _suppressEvents;

        public CapareKeyCardLocationControl()
        {
            InitializeComponent();
            KeycardClassNameComboBox.Items.AddRange(AppServices.GetRequired<CapareManager>().CapareKeyCardConfig.Data.KeycardClassNames.ToArray());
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

            SetNUD(building_xNUD, (decimal)_data.building_x);
            SetNUD(building_yNUD, (decimal)_data.building_y);
            SetNUD(building_zNUD, (decimal)_data.building_z);
            BuildingClassNameTB.Text = _data.BuildingClassName ?? "";
            SetNUD(door_indexNUD, (decimal)_data.door_index);
            KeycardClassNameComboBox.Text = _data.KeycardClassName ?? "";
            SingleUseCB.Checked = _data.SingleUse;
            SetNUD(AutomaticCloseTimerNUD, (decimal)_data.AutomaticCloseTimer);
            CloseWarningCB.Checked = _data.CloseWarning;

            _suppressEvents = false;
        }

        #region Helper Methods
        private void Changed()
        {
            if (_nodes?.Any() == true)
                _nodes.Last().Text = _data.ToString();
            DataChanged?.Invoke();
        }
        private static void SetNUD(NumericUpDown nud, decimal value)
        {
            nud.Value = Math.Clamp(value, nud.Minimum, nud.Maximum);
        }

        #endregion

        private void building_xNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.building_x = (float)building_xNUD.Value;
            Changed();
        }
        private void building_yNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.building_y = (float)building_yNUD.Value;
            Changed();
        }
        private void building_zNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.building_z = (float)building_zNUD.Value;
            Changed();
        }
        private void BuildingClassNameTB_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.BuildingClassName = BuildingClassNameTB.Text;
            Changed();
        }
        private void door_indexNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.door_index = (int)door_indexNUD.Value;
            Changed();
        }
        private void KeycardClassNameComboBox_TextChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.KeycardClassName = KeycardClassNameComboBox.Text;
            Changed();
        }
        private void SingleUseCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.SingleUse = SingleUseCB.Checked;
            Changed();
        }
        private void AutomaticCloseTimerNUD_ValueChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.AutomaticCloseTimer = (int)AutomaticCloseTimerNUD.Value;
            Changed();
        }
        private void CloseWarningCB_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressEvents) return;
            _data.CloseWarning = CloseWarningCB.Checked;
            Changed();
        }
    }
}
